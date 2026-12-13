namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public enum ElementalIdentity { Earth = 0, Water = 1, Air = 2, Fire = 3, Spirit = 4, Soul = 5 }
public static class ElementalIdentityRules
{
    public static bool IsAlignmentEmblem(ElementalIdentity identity) => identity is ElementalIdentity.Spirit or ElementalIdentity.Soul;
    public static bool IsCommonElement(ElementalIdentity identity) => identity is ElementalIdentity.Earth or ElementalIdentity.Water or ElementalIdentity.Air or ElementalIdentity.Fire;
}
