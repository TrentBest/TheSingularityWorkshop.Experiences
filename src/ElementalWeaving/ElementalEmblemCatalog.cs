using System.Collections.ObjectModel;
namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public static class ElementalEmblemCatalog
{
    private static readonly IReadOnlyDictionary<ElementalIdentity, ElementalEmblemDefinition> Definitions;
    private static readonly IReadOnlyList<ElementalEmblemDefinition> AllDefinitions;
    static ElementalEmblemCatalog()
    {
        var definitions = new[]
        {
            new ElementalEmblemDefinition(ElementalIdentity.Earth, "element.earth", "glyph.element.earth", "material.element.earth.stone", "particles.element.earth.grit", "audio.element.earth"),
            new ElementalEmblemDefinition(ElementalIdentity.Water, "element.water", "glyph.element.water", "material.element.water.liquid", "particles.element.water.flow", "audio.element.water"),
            new ElementalEmblemDefinition(ElementalIdentity.Air, "element.air", "glyph.element.air", "material.element.air.pressure", "particles.element.air.mist", "audio.element.air"),
            new ElementalEmblemDefinition(ElementalIdentity.Fire, "element.fire", "glyph.element.fire", "material.element.fire.flame", "particles.element.fire.ember", "audio.element.fire"),
            new ElementalEmblemDefinition(ElementalIdentity.Spirit, "alignment.spirit", "glyph.alignment.spirit", "material.alignment.spirit.lumen", "particles.alignment.spirit.lumen", "audio.alignment.spirit"),
            new ElementalEmblemDefinition(ElementalIdentity.Soul, "alignment.soul", "glyph.alignment.soul", "material.alignment.soul.umbra", "particles.alignment.soul.umbra", "audio.alignment.soul")
        };
        Definitions = new ReadOnlyDictionary<ElementalIdentity, ElementalEmblemDefinition>(definitions.ToDictionary(item => item.Identity));
        AllDefinitions = Array.AsReadOnly(definitions);
    }
    public static IReadOnlyList<ElementalEmblemDefinition> All => AllDefinitions;
    public static ElementalEmblemDefinition Get(ElementalIdentity identity)
    {
        if (!Definitions.TryGetValue(identity, out var definition))
            throw new ArgumentOutOfRangeException(nameof(identity), identity, "Unknown elemental identity.");
        return definition;
    }
}
