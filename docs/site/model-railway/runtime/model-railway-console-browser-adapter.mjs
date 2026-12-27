/**
 * Resolve browser-pointer selections into host-local semantic envelopes and
 * deterministic commands. This is not a .NET FSM_UserIO implementation.
 */
const CONTROL_BINDINGS = Object.freeze({
  "transport-toggle": { intentName: "railway.transport.toggle", action: "transport-toggle" },
  "throttle-decrease": { intentName: "railway.throttle.set", action: "throttle-decrease" },
  "throttle-increase": { intentName: "railway.throttle.set", action: "throttle-increase" },
  "direction-reverse": { intentName: "railway.direction.reverse", action: "direction-reverse" }
});

export function createMountedConsoleInteraction({
  control,
  sessionId,
  correlationId,
  running,
  direction,
  throttlePercent,
  participantId = "local-browser-operator"
}) {
  if (!control || typeof sessionId !== "string" || !sessionId
    || typeof correlationId !== "string" || !correlationId
    || typeof running !== "boolean" || !Number.isFinite(direction)
    || !Number.isFinite(throttlePercent)) return null;

  const binding = CONTROL_BINDINGS[control.controlId];
  if (!binding || control.intentName !== binding.intentName) return null;

  const currentThrottle = Math.max(0, Math.min(100, throttlePercent));
  let command;
  const payload = {
    controlId: control.controlId,
    sourceAdapter: "canvas-pointer",
    action: binding.action
  };

  switch (control.controlId) {
    case "transport-toggle":
      payload.running = !running;
      command = payload.running
        ? { type: "start", throttle: currentThrottle / 100 }
        : { type: "stop" };
      break;
    case "throttle-decrease":
    case "throttle-increase": {
      const delta = control.controlId === "throttle-increase" ? 5 : -5;
      payload.value = Math.max(0, Math.min(100, currentThrottle + delta)) / 100;
      command = { type: "set-throttle", value: payload.value };
      break;
    }
    case "direction-reverse":
      payload.direction = direction > 0 ? -1 : 1;
      command = { type: "set-direction", direction: payload.direction };
      break;
    default:
      return null;
  }

  return {
    interaction: {
      schema: "singularity.model-railway.browser-semantic-interaction.v1",
      semanticIntent: { name: binding.intentName },
      interactionContext: { correlationId, sessionId, participantId },
      semanticPayload: payload
    },
    command
  };
}
