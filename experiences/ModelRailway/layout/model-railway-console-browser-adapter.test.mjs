import test from "node:test";
import assert from "node:assert/strict";
import { createMountedConsoleInteraction } from "../../../docs/site/model-railway/runtime/model-railway-console-browser-adapter.mjs";

const base = {
  sessionId: "train-session-1",
  correlationId: "pointer-1",
  running: false,
  direction: 1,
  throttlePercent: 45
};

test("transport toggle resolves to a start command with the current throttle", () => {
  const resolved = createMountedConsoleInteraction({
    ...base,
    control: { controlId: "transport-toggle", intentName: "railway.transport.toggle" }
  });
  assert.equal(resolved.interaction.semanticIntent.name, "railway.transport.toggle");
  assert.equal(resolved.interaction.semanticPayload.running, true);
  assert.deepEqual(resolved.command, { type: "start", throttle: 0.45 });
});

test("transport toggle resolves to a braking stop command when already running", () => {
  const resolved = createMountedConsoleInteraction({
    ...base,
    running: true,
    control: { controlId: "transport-toggle", intentName: "railway.transport.toggle" }
  });
  assert.deepEqual(resolved.command, { type: "stop" });
});

test("throttle controls resolve bounded five-point adjustments", () => {
  const increase = createMountedConsoleInteraction({
    ...base,
    throttlePercent: 98,
    control: { controlId: "throttle-increase", intentName: "railway.throttle.set" }
  });
  const decrease = createMountedConsoleInteraction({
    ...base,
    throttlePercent: 2,
    control: { controlId: "throttle-decrease", intentName: "railway.throttle.set" }
  });
  assert.equal(increase.command.value, 1);
  assert.equal(decrease.command.value, 0);
  assert.equal(increase.interaction.semanticPayload.value, 1);
});

test("reverse resolves the opposite direction and mismatched semantics are rejected", () => {
  const resolved = createMountedConsoleInteraction({
    ...base,
    control: { controlId: "direction-reverse", intentName: "railway.direction.reverse" }
  });
  assert.deepEqual(resolved.command, { type: "set-direction", direction: -1 });
  assert.equal(createMountedConsoleInteraction({
    ...base,
    control: { controlId: "direction-reverse", intentName: "railway.throttle.set" }
  }), null);
});

test("unknown controls and incomplete interaction context are rejected", () => {
  assert.equal(createMountedConsoleInteraction({
    ...base,
    control: { controlId: "untrusted-control", intentName: "railway.transport.toggle" }
  }), null);
  assert.equal(createMountedConsoleInteraction({
    ...base,
    sessionId: "",
    control: { controlId: "transport-toggle", intentName: "railway.transport.toggle" }
  }), null);
});
