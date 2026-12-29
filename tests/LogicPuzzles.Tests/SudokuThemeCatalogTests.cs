using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuThemeCatalogTests
{
    [Fact]
    public void DefaultCatalogueLoadsAllAuthoredThemesAndCategories()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();

        Assert.Equal("logic-puzzle-theme-catalog/2", catalog.SchemaVersion);
        Assert.Equal("nearest-upcoming-holiday", catalog.DefaultSelection);
        Assert.Equal(9, catalog.Categories.Count);
        Assert.True(catalog.Themes.Count >= 80);
        Assert.All(catalog.Themes.Values, theme =>
        {
            Assert.Equal(9, theme.Symbols.Count);
            Assert.Equal(9, theme.Symbols.Distinct(StringComparer.Ordinal).Count());
        });
        Assert.Contains(catalog.Categories, category => category.Id == "rail");
        Assert.Contains(catalog.Themes.Values, theme => theme.Id == "yule");
    }

    [Fact]
    public void CatalogueRejectsThemeWithWrongSymbolCount()
    {
        const string invalid = """
        {
          "schemaVersion": "logic-puzzle-theme-catalog/2",
          "defaultSelection": "evergreen",
          "categories": [{ "id": "all", "name": "All", "ids": ["broken"] }],
          "skins": [{ "id": "broken", "name": "Broken", "symbols": ["one", "two"] }]
        }
        """;

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalid));
        Assert.Throws<InvalidDataException>(() => SudokuThemeCatalog.Load(stream));
    }

    [Fact]
    public void CatalogueRejectsCategoryReferencesToMissingThemes()
    {
        const string invalid = """
        {
          "schemaVersion": "logic-puzzle-theme-catalog/2",
          "defaultSelection": "evergreen",
          "categories": [{ "id": "all", "name": "All", "ids": ["missing"] }],
          "skins": [{ "id": "evergreen", "name": "Evergreen",
            "symbols": ["1", "2", "3", "4", "5", "6", "7", "8", "9"] }]
        }
        """;

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalid));
        Assert.Throws<InvalidDataException>(() => SudokuThemeCatalog.Load(stream));
    }
}
