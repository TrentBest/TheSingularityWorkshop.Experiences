namespace TheSingularityWorkshop.Experiences.VisualArts;

/// <summary>Creates platform-neutral pointer sessions that author the same semantic painting strokes.</summary>
/// <remarks>
/// The host is responsible for mapping its pointer into canvas-local pixel coordinates. This adapter
/// owns only bounds validation, normalized-coordinate conversion, pressure fallback and stroke lifecycle.
/// </remarks>
public sealed class PaintingPointerAdapter
{
    /// <summary>Begins a pointer-driven stroke against the supplied editable document.</summary>
    /// <param name="document">The document that receives the completed stroke.</param>
    /// <param name="strokeId">The stable identity for the new stroke.</param>
    /// <param name="brush">The immutable brush parameter snapshot for this stroke.</param>
    /// <returns>A session that accepts canvas-local pointer samples until completed or cancelled.</returns>
    public PaintingPointerSession BeginStroke(PaintingDocument document, string strokeId, PaintingBrush brush)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(brush);
        return new PaintingPointerSession(document, strokeId, brush);
    }
}

/// <summary>Captures mouse, pen or touch points and commits them as one semantic painting stroke.</summary>
/// <remarks>Coordinates are canvas-local pixels with an upper-left origin; the host owns screen/world mapping.</remarks>
public sealed class PaintingPointerSession
{
    private readonly PaintingDocument _document;
    private readonly PaintingCanvas _canvas;
    private readonly PaintingStrokeBuilder _capture;
    private bool _finished;

    internal PaintingPointerSession(PaintingDocument document, string strokeId, PaintingBrush brush)
    {
        _document = document;
        _canvas = document.Canvas;
        _capture = new PaintingStrokeBuilder(strokeId, _canvas.CanvasId, brush);
    }

    /// <summary>Adds a pointer point in canvas-local pixel coordinates.</summary>
    /// <param name="canvasX">Horizontal coordinate in the inclusive range [0, canvas width - 1].</param>
    /// <param name="canvasY">Vertical coordinate in the inclusive range [0, canvas height - 1].</param>
    /// <param name="observedPressure">Optional host pressure; omitted values use the brush's declared fallback.</param>
    public void AddPoint(double canvasX, double canvasY, double? observedPressure = null)
    {
        EnsureActive();
        if (!double.IsFinite(canvasX) || canvasX < 0 || canvasX > _canvas.Width - 1)
            throw new ArgumentOutOfRangeException(nameof(canvasX));
        if (!double.IsFinite(canvasY) || canvasY < 0 || canvasY > _canvas.Height - 1)
            throw new ArgumentOutOfRangeException(nameof(canvasY));

        var normalizedX = _canvas.Width == 1 ? 0 : canvasX / (_canvas.Width - 1);
        var normalizedY = _canvas.Height == 1 ? 0 : canvasY / (_canvas.Height - 1);
        _capture.AddSample(normalizedX, normalizedY, observedPressure);
    }

    /// <summary>Completes the pointer session and appends its semantic stroke to the document.</summary>
    /// <returns>The immutable stroke added to the document.</returns>
    public PaintingStroke Complete()
    {
        EnsureActive();
        _finished = true;
        var stroke = _capture.Complete();
        _document.AddStroke(stroke);
        return stroke;
    }

    /// <summary>Cancels the pointer session without changing the authored document.</summary>
    public void Cancel()
    {
        EnsureActive();
        _finished = true;
        _capture.Cancel();
    }

    private void EnsureActive()
    {
        if (_finished)
            throw new InvalidOperationException("The pointer session has already completed or been cancelled.");
    }
}
