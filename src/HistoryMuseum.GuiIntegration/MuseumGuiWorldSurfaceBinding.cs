using TheSingularityWorkshop.Workshop.Gui;

namespace TheSingularityWorkshop.Experiences.HistoryMuseum.GuiIntegration;

/// <summary>Explains why a museum podium surface could not bind to its manifested GUI tree.</summary>
public enum MuseumGuiWorldSurfaceBindingRejection
{
    /// <summary>The binding succeeded.</summary>
    None,
    /// <summary>The GUI root identity does not match the host-declared content root.</summary>
    ContentRootMismatch,
    /// <summary>The museum podium target is absent from the manifested GUI tree.</summary>
    TargetNotFound,
    /// <summary>The museum podium target occurs more than once in the manifested GUI tree.</summary>
    AmbiguousTargetIdentity
}

/// <summary>
/// Binds one Experience-owned podium surface identity to a host-placed GUI surface and a target
/// proven to belong to the exact immutable GUI tree snapshot.
/// </summary>
/// <remarks>
/// Experiences supplies the stable surface and target identities. The host supplies the semantic
/// content-root identity and actual placement, dimensions, coordinate space, and orientation.
/// This adapter does not derive a 3D transform from the museum's 2D room coordinates, perform
/// hit testing, attach scene objects, authorize actions, or execute museum capabilities.
/// </remarks>
public sealed record MuseumGuiWorldSurfaceBinding
{
    private MuseumGuiWorldSurfaceBinding(
        string podiumSurfaceKey,
        GuiWorldSurface surface,
        GuiWorldSurfaceTargetBinding targetBinding)
    {
        PodiumSurfaceKey = podiumSurfaceKey;
        Surface = surface;
        TargetBinding = targetBinding;
    }

    /// <summary>Gets the stable surface identity authored by the History Museum Experience.</summary>
    public string PodiumSurfaceKey { get; }

    /// <summary>Gets the GUI-owned world-surface descriptor using host-supplied placement.</summary>
    public GuiWorldSurface Surface { get; }

    /// <summary>Gets the GUI proof that the museum target is unique in this surface's tree.</summary>
    public GuiWorldSurfaceTargetBinding TargetBinding { get; }

    /// <summary>
    /// Attempts to bind a museum surface to its exact GUI tree and host-provided world placement.
    /// </summary>
    public static bool TryCreate(
        MuseumGuiSurfaceDefinition museumSurface,
        string contentRootId,
        GuiSpatialPoint position,
        GuiOrientation orientation,
        double width,
        double height,
        GuiNode contentRoot,
        out MuseumGuiWorldSurfaceBinding? binding,
        out MuseumGuiWorldSurfaceBindingRejection rejection)
    {
        ArgumentNullException.ThrowIfNull(museumSurface);
        ArgumentNullException.ThrowIfNull(contentRoot);
        museumSurface.Validate();

        binding = null;
        var surface = new GuiWorldSurface(
            museumSurface.SurfaceKey,
            contentRootId,
            position,
            orientation,
            width,
            height);

        if (!GuiWorldSurfaceTargetBinding.TryCreate(
                surface,
                contentRoot,
                museumSurface.TargetKey,
                out var targetBinding,
                out var guiRejection))
        {
            rejection = guiRejection switch
            {
                GuiWorldSurfaceTargetBindingRejection.ContentRootMismatch =>
                    MuseumGuiWorldSurfaceBindingRejection.ContentRootMismatch,
                GuiWorldSurfaceTargetBindingRejection.TargetNotFound =>
                    MuseumGuiWorldSurfaceBindingRejection.TargetNotFound,
                GuiWorldSurfaceTargetBindingRejection.AmbiguousTargetIdentity =>
                    MuseumGuiWorldSurfaceBindingRejection.AmbiguousTargetIdentity,
                _ => throw new InvalidOperationException(
                    $"Unexpected GUI world-surface binding rejection '{guiRejection}'.")
            };
            return false;
        }

        binding = new MuseumGuiWorldSurfaceBinding(
            museumSurface.SurfaceKey,
            surface,
            targetBinding!);
        rejection = MuseumGuiWorldSurfaceBindingRejection.None;
        return true;
    }

    /// <summary>
    /// Creates a semantic intent using the target and surface identities proven by this binding.
    /// The host must still validate its current tree revision, hit test, and authorize the action.
    /// </summary>
    public GuiInteractionIntent CreateIntent(
        string interactionId,
        GuiInteractionKind kind,
        GuiInteractionPhase phase,
        long sequence,
        GuiSpatialPoint? position = null) =>
        TargetBinding.CreateIntent(interactionId, kind, phase, sequence, position);
}