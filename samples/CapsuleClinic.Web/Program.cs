using System.Numerics;
using Microsoft.AspNetCore.StaticFiles;
using TheSingularityWorkshop.Experiences.CapsuleClinic;
using TheSingularityWorkshop.Experiences.CapsuleClinic.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);

var app = builder.Build();
using var session = new CapsuleClinicLocalSession(
    "capsule-clinic-browser",
    "player",
    localSeed: 4101,
    opponentPlayerId: "practice-bot",
    opponentSeed: 9202);
var sessionGate = new object();

app.UseDefaultFiles();
var staticContentTypes = new FileExtensionContentTypeProvider();
staticContentTypes.Mappings[".mjs"] = "text/javascript";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = staticContentTypes });

app.MapGet("/api/state", () =>
{
    lock (sessionGate)
    {
        var presentation = session.CapturePresentationSnapshot();
        var snapshot = presentation.Snapshot;
        var local = snapshot.Panes.Single(pane => pane.Pane == ArenaPane.LocalUpperLeft).Player;
        var active = local?.Active;
        return Results.Ok(new
        {
            presentation.SourceRevision,
            snapshot.LocalPlayerId,
            snapshot.BoardWidth,
            snapshot.BoardHeight,
            gameOver = local?.GameOver ?? false,
            lastAcceptedSequence = local?.LastAcceptedSequence ?? 0,
            active = active is null ? null : new
            {
                active.Value.PivotX,
                active.Value.PivotY,
                orientation = active.Value.Orientation.ToString()
            }
        });
    }
});

app.MapGet("/api/arena.svg", async (CancellationToken cancellationToken) =>
{
    CapsuleClinicPresentationSnapshot presentation;
    lock (sessionGate)
        presentation = session.CapturePresentationSnapshot();

    // The browser currently exposes one fixed four-pane arena viewport. Revision 1 identifies
    // that view contract; a future resizable/movable observer must advance this revision.
    const long observerRevision = 1;
    var startedAt = DateTimeOffset.UtcNow;
    var handoff = new CapsuleClinicRepresentationHandoff(
        presentation, observerRevision, startedAt);

    // Prepare outside the session lock. Before promotion, reacquire the lock and compare against
    // the live authoritative revision so an intervening accepted command cannot publish stale detail.
    handoff.CompleteDetailedPreparation(
        DateTimeOffset.UtcNow,
        coversObserverView: handoff.FixedArenaViewportCoverageEstablished);
    lock (sessionGate)
        handoff.TryCommit(session.CapturePresentationSnapshot().SourceRevision, observerRevision);

    var svg = await CapsuleClinicPipelineSvgRenderer.RenderHandoffAsync(handoff, cancellationToken);
    return Results.Text(svg, "image/svg+xml");
});

app.MapGet("/api/browser-submission", () =>
{
    CapsuleClinicPresentationSnapshot presentation;
    lock (sessionGate)
        presentation = session.CapturePresentationSnapshot();

    // This fixed sample observer is deliberately versioned. A host that changes camera or
    // viewport state must advance the observer revision and evaluate a fresh Renderer frame.
    const long observerRevision = 1;
    var view = new RenderView(Vector3.Zero, Matrix4x4.Identity, Matrix4x4.Identity);
    var envelope = CapsuleClinicRenderSceneSnapshotFactory.Export(
        presentation,
        view,
        "capsule-clinic/main",
        observerRevision);
    return Results.Text(envelope, "application/json");
});

app.MapPost("/api/key", (KeyRequest request) =>
{
    if (!CapsuleClinicKeyboardBindings.TryMapKey(request.Key, out var intentId))
        return Results.BadRequest(new { error = "Unsupported key. Use the arrow keys or Space." });

    return Submit(intentId);
});

app.MapPost("/api/intent", (IntentRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.IntentId))
        return Results.BadRequest(new { error = "An intent identifier is required." });

    return Submit(request.IntentId);
});

app.Run();

IResult Submit(string intentId)
{
    lock (sessionGate)
    {
        var result = session.SubmitIntent(intentId);
        var local = result.Snapshot.Panes.Single(pane => pane.Pane == ArenaPane.LocalUpperLeft).Player;
        return Results.Ok(new
        {
            intentId,
            result.IntentRecognized,
            accepted = result.Decision.Accepted,
            rejection = result.Decision.Rejection.ToString(),
            sequence = result.Decision.Sequence,
            result.SourceRevision,
            lastAcceptedSequence = local?.LastAcceptedSequence ?? 0,
            gameOver = local?.GameOver ?? false
        });
    }
}

internal sealed record KeyRequest(string? Key);
internal sealed record IntentRequest(string? IntentId);
