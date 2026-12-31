using System.Globalization;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>
/// Resolves the next dated holiday theme from the canonical catalogue. The caller
/// supplies the visitor's local calendar date; the active player session remains pinned
/// to its chosen theme and is not changed by this recommendation.
/// </summary>
public static class SudokuThemeCalendar
{
    private static readonly (double A, double B, double C, double D, double E)[] SeasonCoefficients =
    [
        (2451623.80984, 365242.37404, 0.05169, -0.00411, -0.00057),
        (2451716.56767, 365241.62603, 0.00325, 0.00888, -0.00030),
        (2451810.21715, 365242.01767, -0.11575, 0.00337, 0.00078),
        (2451900.05952, 365242.74049, -0.06223, -0.00823, 0.00032)
    ];

    /// <summary>Resolves the catalogue's configured default theme policy.</summary>
    public static SudokuThemeRecommendation RecommendDefaultSelection(
        SudokuThemeCatalog catalog,
        DateOnly localDate)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        if (string.Equals(
            catalog.DefaultSelection,
            "nearest-upcoming-holiday",
            StringComparison.Ordinal))
            return RecommendNextHoliday(catalog, localDate);

        if (!catalog.Themes.TryGetValue(catalog.DefaultSelection, out var theme))
            throw new InvalidDataException(
                $"The default Sudoku theme selection '{catalog.DefaultSelection}' is not available.");

        DateOnly? holidayDate = theme.Holiday is not null && theme.Date is not null
            ? (DateOnly?)NextOccurrence(theme.Date, localDate)
            : null;
        return new SudokuThemeRecommendation(theme, holidayDate);
    }

    /// <summary>Finds the next upcoming holiday, including an event occurring today.</summary>
    public static SudokuThemeRecommendation RecommendNextHoliday(
        SudokuThemeCatalog catalog,
        DateOnly localDate)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var candidates = catalog.Themes.Values
            .Where(theme => theme.Holiday is not null && theme.Date is not null)
            .Select(theme => new
            {
                Theme = theme,
                Date = NextOccurrence(theme.Date!, localDate)
            })
            .OrderBy(candidate => candidate.Date)
            .ThenBy(candidate => candidate.Theme.Id, StringComparer.Ordinal)
            .ToArray();

        if (candidates.Length == 0)
        {
            if (!catalog.Themes.TryGetValue("evergreen", out var evergreen))
                throw new InvalidDataException(
                    "The theme catalogue has no dated holidays or evergreen fallback.");
            return new SudokuThemeRecommendation(evergreen, null);
        }

        return new SudokuThemeRecommendation(candidates[0].Theme, candidates[0].Date);
    }

    /// <summary>Returns the next occurrence of a theme's date rule on or after today.</summary>
    public static DateOnly NextOccurrence(SudokuThemeDate rule, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(rule);
        var candidate = DateForYear(rule, today.Year);
        return candidate < today ? DateForYear(rule, checked(today.Year + 1)) : candidate;
    }

    private static DateOnly DateForYear(SudokuThemeDate rule, int year) =>
        rule.Kind switch
        {
            SudokuThemeDateKind.Fixed => FixedDate(rule, year),
            SudokuThemeDateKind.SpringEquinox => AstronomicalDate(0, year),
            SudokuThemeDateKind.SummerSolstice => AstronomicalDate(1, year),
            SudokuThemeDateKind.AutumnEquinox => AstronomicalDate(2, year),
            SudokuThemeDateKind.WinterSolstice => AstronomicalDate(3, year),
            SudokuThemeDateKind.UsThanksgiving => Thanksgiving(year),
            _ => throw new ArgumentOutOfRangeException(nameof(rule))
        };

    private static DateOnly FixedDate(SudokuThemeDate rule, int year)
    {
        if (rule.Month == 2 && rule.Day == 29)
        {
            while (!DateTime.IsLeapYear(year))
                year = checked(year + 1);
        }

        return new DateOnly(year, rule.Month, rule.Day);
    }

    private static DateOnly Thanksgiving(int year)
    {
        var first = new DateOnly(year, 11, 1);
        var daysUntilThursday = ((int)DayOfWeek.Thursday - (int)first.DayOfWeek + 7) % 7;
        return first.AddDays(daysUntilThursday + 21);
    }

    private static DateOnly AstronomicalDate(int seasonIndex, int year)
    {
        var (a, b, c, d, e) = SeasonCoefficients[seasonIndex];
        var y = (year - 2000) / 1000d;
        var julianDay = a + b * y + c * y * y + d * y * y * y + e * y * y * y * y;
        var milliseconds = (julianDay - 2440587.5) * TimeSpan.FromDays(1).TotalMilliseconds;
        var utc = DateTime.UnixEpoch.AddMilliseconds(Math.Truncate(milliseconds));
        return DateOnly.FromDateTime(utc);
    }
}

/// <summary>The recommended seasonal theme and its next calendar occurrence.</summary>
public sealed record SudokuThemeRecommendation(
    SudokuThemeDefinition Theme,
    DateOnly? HolidayDate)
{
    /// <summary>Formats the event date using the visitor's requested locale.</summary>
    public string? FormatDate(CultureInfo? culture = null) =>
        HolidayDate?.ToString("D", culture ?? CultureInfo.CurrentCulture);
}
