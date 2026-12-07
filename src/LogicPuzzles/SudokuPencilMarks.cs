namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>
/// Stores player-authored pencil marks independently from mathematically derived legal candidates.
/// Marks are annotations: changing the board does not silently rewrite the player's notes.
/// </summary>
public sealed class SudokuPencilMarks
{
    private readonly HashSet<SudokuSymbolId>[] _marks =
        Enumerable.Range(0, 81).Select(_ => new HashSet<SudokuSymbolId>()).ToArray();

    /// <summary>Returns a stable, ascending snapshot of the marks attached to a cell.</summary>
    public IReadOnlyList<SudokuSymbolId> At(SudokuCellId cell)
    {
        var index = ValidateCell(cell);
        return _marks[index].OrderBy(mark => mark.Value).ToArray();
    }

    /// <summary>Adds a player annotation. Returns false when the mark was already present.</summary>
    public bool Add(SudokuCellId cell, SudokuSymbolId symbol)
    {
        ValidateSymbol(symbol);
        return _marks[ValidateCell(cell)].Add(symbol);
    }

    /// <summary>Removes a player annotation. Returns false when the mark was absent.</summary>
    public bool Remove(SudokuCellId cell, SudokuSymbolId symbol)
    {
        ValidateSymbol(symbol);
        return _marks[ValidateCell(cell)].Remove(symbol);
    }

    /// <summary>Removes all marks from one cell and returns the number removed.</summary>
    public int ClearAt(SudokuCellId cell)
    {
        var marks = _marks[ValidateCell(cell)];
        var count = marks.Count;
        marks.Clear();
        return count;
    }

    /// <summary>Removes every player annotation from the session.</summary>
    public void Clear()
    {
        foreach (var marks in _marks) marks.Clear();
    }

    private static int ValidateCell(SudokuCellId cell)
    {
        if (!cell.IsInside) throw new ArgumentOutOfRangeException(nameof(cell));
        return cell.Row * 9 + cell.Column;
    }

    private static void ValidateSymbol(SudokuSymbolId symbol)
    {
        if (symbol.Value is < 1 or > 9) throw new ArgumentOutOfRangeException(nameof(symbol));
    }
}
