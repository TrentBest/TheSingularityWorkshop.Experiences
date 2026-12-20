using System.Numerics;
using System.Text;
using TheSingularityWorkshop.Experiences.ElementalWeaving;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Visualize;

namespace TheSingularityWorkshop.Experiences.ElementalWeaving.VisualizeIntegration;

/// <summary>
/// Maps one immutable Academy presentation snapshot into an observer-provenanced Renderer frame
/// and a Visualize resource catalog. This is presentation mapping only; spell truth remains in Experiences.
/// </summary>
public static class AcademyRenderFrameFactory
{
    private static readonly RenderResourceId PlaneGeometryId = new(1);
    private static readonly RenderResourceId PlaneMaterialId = new(2);
    private static readonly RenderResourceId RuneGeometryId = new(3);
    private static readonly RenderResourceId ThreadGeometryId = new(4);
    private static readonly RenderResourceId SphereGeometryId = new(5);
    private static readonly RenderResourceId RuneMaterialBaseId = new(10);
    private static readonly RenderResourceId ThreadMaterialBaseId = new(20);
    private static readonly RenderResourceId SphereMaterialId = new(30);

    /// <summary>
    /// Creates a Renderer frame using the host-supplied observer view. The host owns camera pose
    /// and projection; this adapter never fabricates an observer position or tracked hand pose.
    /// </summary>
    public static AcademyRenderFrame Create(AcademyPresentationSnapshot snapshot, RenderView view)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (!view.IsValid)
            throw new ArgumentException("A valid host-supplied observer view is required.", nameof(view));

        var catalog = new VisualizerResourceCatalog();
        RegisterResources(catalog);
        var commands = new List<RenderDrawCommand>();

        commands.Add(Command(
            PlaneGeometryId, PlaneMaterialId,
            Matrix4x4.CreateScale(2f, 2f, 1f) * Matrix4x4.CreateTranslation(0f, 0f, -0.04f),
            6, "academy:casting-plane", "surface"));

        foreach (var rune in snapshot.Runes.OrderBy(value => value.VertexIndex))
        {
            if (!rune.Visible)
                continue;
            var material = RuneMaterial(rune.Aspect);
            var position = ToVector3(rune.Position);
            var transform = Matrix4x4.CreateScale(0.11f)
                * Matrix4x4.CreateTranslation(position.X, position.Y, position.Z + 0.03f);
            commands.Add(Command(RuneGeometryId, material, transform, RuneIndexCount, rune.SemanticId, "rune-anchor"));
        }

        foreach (var thread in snapshot.Threads.OrderBy(value => value.SemanticId, StringComparer.Ordinal))
        {
            if (!thread.Visible)
                continue;

            var rune = snapshot.Runes.FirstOrDefault(value => value.Visible && value.Aspect == thread.Aspect);
            if (rune is null)
                continue;

            var start = ToVector3(rune.Position);
            var center = Vector3.Zero;
            var handToElbow = UnitProgress(thread.HandToElbowProgress, nameof(thread.HandToElbowProgress));
            var elbowToSphere = UnitProgress(thread.ElbowToSphereProgress, nameof(thread.ElbowToSphereProgress));
            var thicknessFactor = UnitProgress(thread.Thickness, nameof(thread.Thickness));
            var ribbonWidth = 0.002f + (0.006f * thicknessFactor);
            var elbow = Vector3.Lerp(start, center, handToElbow);
            var sphereEndpoint = Vector3.Lerp(elbow, center, elbowToSphere);
            var material = ThreadMaterial(thread.Aspect);

            // Separate left/right semantic contributions into adjacent visual lanes. These offsets
            // are presentation styling, not inferred device or hand positions.
            var planarLength = MathF.Sqrt((center.X - start.X) * (center.X - start.X) +
                (center.Y - start.Y) * (center.Y - start.Y));
            if (planarLength > 0.00001f)
            {
                var lane = thread.Hand == WeaveHand.Left ? -1f : 1f;
                var offset = new Vector3(
                    -(center.Y - start.Y) / planarLength,
                    (center.X - start.X) / planarLength,
                    0f) * (lane * 0.006f);
                start += offset;
                elbow += offset;
                sphereEndpoint += offset;
            }

            AddRibbon(commands, start, elbow, ribbonWidth, material, thread.SemanticId, "hand-to-elbow");
            AddRibbon(commands, elbow, sphereEndpoint, ribbonWidth, material, thread.SemanticId, "elbow-to-sphere");
        }

        if (snapshot.SphereVisible)
        {
            var progress = UnitProgress(snapshot.SphereProgress, nameof(snapshot.SphereProgress));
            var radius = 0.025f + (0.12f * progress);
            commands.Add(Command(
                SphereGeometryId, SphereMaterialId,
                Matrix4x4.CreateScale(radius) * Matrix4x4.CreateTranslation(0f, 0f, 0.05f),
                SphereIndexCount, "academy:manifestation-sphere", "sphere-body"));
        }

        var sourceId = "academy:elemental-weaving:" + snapshot.CastId;
        var frame = new RenderFrame(
            view,
            commands,
            sourceId,
            snapshot.SourceRevision,
            Array.Empty<RenderImageComposition>(),
            snapshot.ObserverId,
            snapshot.ObserverRevision,
            snapshot.CoordinateFrameId,
            "meters",
            snapshot.SourceRevisionId);

        return new AcademyRenderFrame(frame, catalog, commands.Count,
            snapshot.Runes.Count(value => value.Visible),
            snapshot.Threads.Count(value => value.Visible),
            snapshot.SphereVisible);
    }

    private static void RegisterResources(VisualizerResourceCatalog catalog)
    {
        catalog.SetGeometry(new VisualizerResourceId(PlaneGeometryId.Value),
            new VisualizerGeometry(1,
                [
                    Vertex(new(-0.5f, -0.5f, 0), Vector3.UnitZ, new(0, 0)),
                    Vertex(new(0.5f, -0.5f, 0), Vector3.UnitZ, new(1, 0)),
                    Vertex(new(0.5f, 0.5f, 0), Vector3.UnitZ, new(1, 1)),
                    Vertex(new(-0.5f, 0.5f, 0), Vector3.UnitZ, new(0, 1))
                ],
                [0, 1, 2, 0, 2, 3]));

        catalog.SetGeometry(new VisualizerResourceId(RuneGeometryId.Value), CreateDisc(RuneSides));
        catalog.SetGeometry(new VisualizerResourceId(ThreadGeometryId.Value),
            new VisualizerGeometry(1,
                [
                    Vertex(new(0, -0.5f, 0), Vector3.UnitZ, new(0, 0)),
                    Vertex(new(1, -0.5f, 0), Vector3.UnitZ, new(1, 0)),
                    Vertex(new(1, 0.5f, 0), Vector3.UnitZ, new(1, 1)),
                    Vertex(new(0, 0.5f, 0), Vector3.UnitZ, new(0, 1))
                ],
                [0, 1, 2, 0, 2, 3]));
        catalog.SetGeometry(new VisualizerResourceId(SphereGeometryId.Value), CreateSphere(12, 8));

        catalog.SetMaterial(new VisualizerResourceId(PlaneMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(0.10f, 0.13f, 0.17f, 1f), true));
        foreach (var aspect in Enum.GetValues<ElementalAspect>())
        {
            var color = AspectColor(aspect);
            catalog.SetMaterial(new VisualizerResourceId(RuneMaterial(aspect).Value),
                new VisualizerMaterial(1, color, true));
            catalog.SetMaterial(new VisualizerResourceId(ThreadMaterial(aspect).Value),
                new VisualizerMaterial(1, color, true));
        }
        catalog.SetMaterial(new VisualizerResourceId(SphereMaterialId.Value),
            new VisualizerMaterial(1, new Vector4(0.92f, 0.78f, 0.42f, 1f), true));
    }

    private static void AddRibbon(
        ICollection<RenderDrawCommand> commands,
        Vector3 start,
        Vector3 end,
        double thickness,
        RenderResourceId material,
        string semanticEntityId,
        string semanticPartId)
    {
        var delta = end - start;
        var length = delta.Length();
        if (!float.IsFinite(length) || length <= 0.00001f)
            return;

        var angle = MathF.Atan2(delta.Y, delta.X);
        var transform = Matrix4x4.CreateScale(length, (float)thickness, 1f)
            * Matrix4x4.CreateRotationZ(angle)
            * Matrix4x4.CreateTranslation(start.X, start.Y, start.Z + 0.02f);
        commands.Add(Command(ThreadGeometryId, material, transform, 6, semanticEntityId, semanticPartId));
    }

    private static RenderDrawCommand Command(
        RenderResourceId geometry,
        RenderResourceId material,
        Matrix4x4 transform,
        int indexCount,
        string semanticEntityId,
        string semanticPartId) =>
        new(geometry, material, transform, indexCount, 0, 0,
            RendererRepresentation.Interactive,
            entity: new RenderEntityId(StableId(semanticEntityId)),
            partId: new RenderEntityPartId(StableId($"{semanticEntityId}:part:{semanticPartId}")));

    private static RenderResourceId RuneMaterial(ElementalAspect aspect) =>
        new(RuneMaterialBaseId.Value + (ulong)aspect + 1);

    private static RenderResourceId ThreadMaterial(ElementalAspect aspect) =>
        new(ThreadMaterialBaseId.Value + (ulong)aspect + 1);

    private static Vector4 AspectColor(ElementalAspect aspect) => aspect switch
    {
        ElementalAspect.Earth => new Vector4(0.36f, 0.66f, 0.38f, 1f),
        ElementalAspect.Water => new Vector4(0.22f, 0.58f, 0.92f, 1f),
        ElementalAspect.Air => new Vector4(0.72f, 0.86f, 0.94f, 1f),
        ElementalAspect.Fire => new Vector4(0.96f, 0.34f, 0.18f, 1f),
        ElementalAspect.Spirit => new Vector4(0.34f, 0.82f, 0.78f, 1f),
        ElementalAspect.Soul => new Vector4(0.72f, 0.46f, 0.88f, 1f),
        _ => throw new ArgumentOutOfRangeException(nameof(aspect))
    };

    private static VisualizerGeometry CreateDisc(int sides)
    {
        var vertices = new List<VisualizerVertex>
        {
            Vertex(Vector3.Zero, Vector3.UnitZ, new(0.5f, 0.5f))
        };
        for (var index = 0; index < sides; index++)
        {
            var angle = (2f * MathF.PI * index) / sides;
            var x = MathF.Cos(angle) * 0.5f;
            var y = MathF.Sin(angle) * 0.5f;
            vertices.Add(Vertex(new Vector3(x, y, 0), Vector3.UnitZ, new(x + 0.5f, y + 0.5f)));
        }
        var indices = new List<uint>(sides * 3);
        for (var index = 0; index < sides; index++)
        {
            indices.Add(0);
            indices.Add((uint)(index + 1));
            indices.Add((uint)((index + 1) % sides + 1));
        }
        return new VisualizerGeometry(1, vertices, indices);
    }

    private static VisualizerGeometry CreateSphere(int longitudeSegments, int latitudeSegments)
    {
        var vertices = new List<VisualizerVertex>();
        var indices = new List<uint>();
        for (var latitude = 0; latitude <= latitudeSegments; latitude++)
        {
            var v = (float)latitude / latitudeSegments;
            var phi = MathF.PI * v;
            for (var longitude = 0; longitude <= longitudeSegments; longitude++)
            {
                var u = (float)longitude / longitudeSegments;
                var theta = 2f * MathF.PI * u;
                var normal = new Vector3(
                    MathF.Sin(phi) * MathF.Cos(theta),
                    MathF.Cos(phi),
                    MathF.Sin(phi) * MathF.Sin(theta));
                vertices.Add(Vertex(normal, normal, new(u, v)));
            }
        }
        for (var latitude = 0; latitude < latitudeSegments; latitude++)
        for (var longitude = 0; longitude < longitudeSegments; longitude++)
        {
            var first = (uint)(latitude * (longitudeSegments + 1) + longitude);
            var second = first + (uint)longitudeSegments + 1;
            indices.Add(first);
            indices.Add(second);
            indices.Add(first + 1);
            indices.Add(second);
            indices.Add(second + 1);
            indices.Add(first + 1);
        }
        return new VisualizerGeometry(1, vertices, indices);
    }

    private static VisualizerVertex Vertex(Vector3 position, Vector3 normal, Vector2 uv) =>
        new(position, normal, uv, Vector4.One);

    private static Vector3 ToVector3(RunePositionMeters position)
    {
        if (!double.IsFinite(position.X) || !double.IsFinite(position.Y) || !double.IsFinite(position.Z) ||
            Math.Abs(position.X) > float.MaxValue || Math.Abs(position.Y) > float.MaxValue || Math.Abs(position.Z) > float.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(position), "Rune positions must be finite and representable as single-precision metres.");
        return new Vector3((float)position.X, (float)position.Y, (float)position.Z);
    }

    private static float UnitProgress(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0d || value > 1d)
            throw new ArgumentOutOfRangeException(name, "Presentation progress must be finite and within [0, 1].");
        return (float)value;
    }

    private static ulong StableId(string value)
    {
        const ulong offset = 14695981039346656037UL;
        const ulong prime = 1099511628211UL;
        var hash = offset;
        foreach (var item in Encoding.UTF8.GetBytes(value))
        {
            hash ^= item;
            hash *= prime;
        }
        return hash == 0 ? 1UL : hash;
    }

    private const int RuneSides = 24;
    private const int RuneIndexCount = RuneSides * 3;
    private const int SphereIndexCount = 12 * 8 * 6;
}

/// <summary>The Renderer frame and its Visualize resources, projected from one exact Academy snapshot.</summary>
public sealed record AcademyRenderFrame(
    RenderFrame Frame,
    VisualizerResourceCatalog ResourceCatalog,
    int CommandCount,
    int VisibleRuneCount,
    int VisibleThreadCount,
    bool SphereVisible);
