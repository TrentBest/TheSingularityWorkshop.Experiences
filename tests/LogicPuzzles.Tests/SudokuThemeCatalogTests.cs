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
        Assert.Equal(10, catalog.Categories.Count);
        Assert.True(catalog.Themes.Count >= 80);
        Assert.All(catalog.Themes.Values, theme =>
        {
            Assert.Equal(9, theme.Symbols.Count);
            Assert.Equal(9, theme.Symbols.Distinct(StringComparer.Ordinal).Count());
        });
        Assert.Contains(catalog.Categories, category => category.Id == "rail");
        Assert.Contains(catalog.Themes.Values, theme => theme.Id == "yule");
        Assert.Equal(new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9" },
            catalog.Themes["numeric"].Symbols);
        Assert.Equal(new[] { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" },
            catalog.Themes["roman-numerals"].Symbols);
        Assert.Contains(catalog.Categories, category => category.Id == "number-systems");
        Assert.Equal(new[] { "١", "٢", "٣", "٤", "٥", "٦", "٧", "٨", "٩" },
            catalog.Themes["arabic-indic"].Symbols);
        Assert.Equal(new[] { "१", "२", "३", "४", "५", "६", "७", "८", "९" },
            catalog.Themes["devanagari"].Symbols);
        Assert.Equal(new[] { "๑", "๒", "๓", "๔", "๕", "๖", "๗", "๘", "๙" },
            catalog.Themes["thai"].Symbols);
        Assert.Equal(new[] { "一", "二", "三", "四", "五", "六", "七", "八", "九" },
            catalog.Themes["chinese"].Symbols);
        Assert.Equal(new[] { "壱", "弐", "参", "肆", "伍", "陸", "漆", "捌", "玖" },
            catalog.Themes["japanese-formal"].Symbols);
        Assert.Equal(new[] { "א", "ב", "ג", "ד", "ה", "ו", "ז", "ח", "ט" },
            catalog.Themes["hebrew"].Symbols);
        Assert.Equal(new[] { "α", "β", "γ", "δ", "ε", "ϛ", "ζ", "η", "θ" },
            catalog.Themes["greek"].Symbols);
        Assert.All(catalog.Themes.Values.Where(theme => theme.Holiday is not null),
            theme => Assert.NotNull(theme.Date));
    }

    [Fact]
    public void DefaultSelectionPolicyRecommendsNearestUpcomingHoliday()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();

        var recommendation = SudokuThemeCalendar.RecommendDefaultSelection(
            catalog, new DateOnly(2026, 12, 30));

        Assert.Equal("new-year", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2027, 1, 1), recommendation.HolidayDate);
    }

    [Fact]
    public void ExplicitDefaultThemeIsHonouredInsteadOfHolidayRecommendation()
    {
        var catalog = LoadCatalogue(
            """{"schemaVersion":"logic-puzzle-theme-catalog/2","defaultSelection":"chosen","categories":[{"id":"all","name":"All","ids":["evergreen","chosen","new-year"]}],"skins":[{"id":"evergreen","name":"Evergreen","symbols":["1","2","3","4","5","6","7","8","9"]},{"id":"chosen","name":"Chosen","holiday":"chosen-day","date":[0,1],"symbols":["a","b","c","d","e","f","g","h","i"]},{"id":"new-year","name":"New Year","holiday":"new-year","date":[0,1],"symbols":["A","B","C","D","E","F","G","H","I"]}]}""");

        var recommendation = SudokuThemeCalendar.RecommendDefaultSelection(
            catalog, new DateOnly(2026, 12, 30));

        Assert.Equal("chosen", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2027, 1, 1), recommendation.HolidayDate);
    }

    [Fact]
    public void CatalogueRejectsUnknownDefaultThemeSelection()
    {
        const string invalid = """
        {
          "schemaVersion": "logic-puzzle-theme-catalog/2",
          "defaultSelection": "missing",
          "categories": [{ "id": "all", "name": "All", "ids": ["evergreen"] }],
          "skins": [{ "id": "evergreen", "name": "Evergreen",
            "symbols": ["1", "2", "3", "4", "5", "6", "7", "8", "9"] }]
        }
        """;

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalid));
        Assert.Throws<InvalidDataException>(() => SudokuThemeCatalog.Load(stream));
    }

    [Fact]
    public void RecommendsNewYearWhenTheCalendarIsNearYearEnd()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();

        var recommendation = SudokuThemeCalendar.RecommendNextHoliday(
            catalog, new DateOnly(2026, 12, 30));

        Assert.Equal("new-year", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2027, 1, 1), recommendation.HolidayDate);
    }

    [Fact]
    public void IncludesAHolidayThatOccursToday()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();

        var recommendation = SudokuThemeCalendar.RecommendNextHoliday(
            catalog, new DateOnly(2027, 2, 1));

        Assert.Equal("imbolc", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2027, 2, 1), recommendation.HolidayDate);
    }

    [Fact]
    public void CalculatesUsThanksgivingAsTheFourthThursdayOfNovember()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();

        var recommendation = SudokuThemeCalendar.RecommendNextHoliday(
            catalog, new DateOnly(2026, 11, 1));

        Assert.Equal("thanksgiving", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2026, 11, 26), recommendation.HolidayDate);
    }

    [Fact]
    public void SeasonalFixedDateForHalloweenIsValidOctoberThirtyFirst()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();

        var recommendation = SudokuThemeCalendar.RecommendNextHoliday(
            catalog, new DateOnly(2026, 10, 30));

        Assert.Equal("halloween", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2026, 10, 31), recommendation.HolidayDate);
    }

    [Fact]
    public void LeapDayHolidaySkipsNonLeapYears()
    {
        var catalog = LoadCatalogue(
            """{"schemaVersion":"logic-puzzle-theme-catalog/2","defaultSelection":"nearest-upcoming-holiday","categories":[{"id":"all","name":"All","ids":["evergreen","leap-day"]}],"skins":[{"id":"evergreen","name":"Evergreen","symbols":["1","2","3","4","5","6","7","8","9"]},{"id":"leap-day","name":"Leap Day","holiday":"leap-day","date":[1,29],"symbols":["a","b","c","d","e","f","g","h","i"]}]}""");

        var recommendation = SudokuThemeCalendar.RecommendNextHoliday(
            catalog, new DateOnly(2027, 2, 28));

        Assert.Equal("leap-day", recommendation.Theme.Id);
        Assert.Equal(new DateOnly(2028, 2, 29), recommendation.HolidayDate);
    }

    [Fact]
    public void CatalogueRejectsImpossibleFixedCalendarDates()
    {
        const string invalid = """
        {
          "schemaVersion": "logic-puzzle-theme-catalog/2",
          "defaultSelection": "evergreen",
          "categories": [{ "id": "all", "name": "All", "ids": ["broken"] }],
          "skins": [{ "id": "broken", "name": "Broken",
            "symbols": ["1", "2", "3", "4", "5", "6", "7", "8", "9"],
            "holiday": "broken", "date": [1, 30] }]
        }
        """;

        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalid));
        Assert.Throws<InvalidDataException>(() => SudokuThemeCatalog.Load(stream));
    }

    [Fact]
    public void RecommendationDoesNotMutateTheCatalogueOrThemeIdentity()
    {
        var catalog = SudokuThemeCatalog.LoadDefault();
        var original = catalog.Themes["evergreen"];

        _ = SudokuThemeCalendar.RecommendNextHoliday(catalog, new DateOnly(2026, 12, 30));

        Assert.Same(original, catalog.Themes["evergreen"]);
        Assert.Equal("evergreen", original.Id);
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

    private static SudokuThemeCatalog LoadCatalogue(string json)
    {
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
        return SudokuThemeCatalog.Load(stream);
    }
}
