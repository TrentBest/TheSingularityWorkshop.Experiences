using TheSingularityWorkshop.Experiences.LogicPuzzles;
using Xunit;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles.Tests;

public sealed class SudokuLocaleCatalogTests
{
    [Fact]
    public void DefaultCatalogueLoadsFiveIndependentInterfaceLanguages()
    {
        var catalog = SudokuLocaleCatalog.LoadDefault();

        Assert.Equal("en", catalog.DefaultLocaleId);
        Assert.Equal(new[] { "en", "es", "fr", "ja", "zh-Hans" },
            catalog.Locales.Select(locale => locale.Id));
        Assert.Equal("Español", catalog.Locales.Single(locale => locale.Id == "es").NativeName);
        Assert.Equal("日本語", catalog.Locales.Single(locale => locale.Id == "ja").NativeName);
    }

    [Theory]
    [InlineData("en", "load", "Load")]
    [InlineData("es", "load", "Cargar")]
    [InlineData("fr", "load", "Charger")]
    [InlineData("ja", "load", "読み込む")]
    [InlineData("zh-Hans", "load", "加载")]
    public void TranslateReturnsTheSelectedLanguage(string localeId, string key, string expected)
    {
        var catalog = SudokuLocaleCatalog.LoadDefault();

        Assert.Equal(expected, catalog.Translate(localeId, key));
    }

    [Fact]
    public void TranslationFallsBackToEnglishAndThenToTheKey()
    {
        var catalog = SudokuLocaleCatalog.LoadDefault();

        Assert.Equal("Settings", catalog.Translate("es", "settings"));
        Assert.Equal("unknown-key", catalog.Translate("es", "unknown-key"));
        Assert.Equal("Load", catalog.Translate("unknown-locale", "load"));
    }

    [Fact]
    public void InterfaceLanguageDoesNotChangeTheNumeralAlphabet()
    {
        var locales = SudokuLocaleCatalog.LoadDefault();
        var themes = SudokuThemeCatalog.LoadDefault();

        Assert.Equal("Cargar", locales.Translate("es", "load"));
        Assert.Equal(new[] { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" },
            themes.Themes["roman-numerals"].Symbols);
    }
}
