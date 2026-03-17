namespace Tetris.Models;

public class Board
{
    public const int Rows = 20;
    public const int Cols = 10;

    private readonly ConsoleColor?[,] _cells = new ConsoleColor?[Rows, Cols];

    public ConsoleColor? this[int row, int col] => _cells[row, col];

    public bool IsValidPosition(IEnumerable<(int row, int col)> cells)
    {
        foreach (var (row, col) in cells)
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Cols)
                return false;
            if (_cells[row, col] is not null)
                return false;
        }
        return true;
    }

    public void PlacePiece(Tetromino piece)
    {
        foreach (var (row, col) in piece.GetCells())
        {
            if (row >= 0 && row < Rows && col >= 0 && col < Cols)
                _cells[row, col] = piece.Color;
        }
    }

    public int[] FindFullLines()
    {
        var full = new List<int>();
        for (int row = 0; row < Rows; row++)
            if (IsRowFull(row)) full.Add(row);
        return full.ToArray();
    }

    public void ClearSpecificLines(int[] rows)
    {
        foreach (var row in rows.OrderDescending())
            RemoveRow(row);
    }

    // Mantido para compatibilidade com testes existentes
    public int ClearLines()
    {
        var full = FindFullLines();
        ClearSpecificLines(full);
        return full.Length;
    }

    public bool IsTopBlocked()
    {
        for (int col = 0; col < Cols; col++)
            if (_cells[0, col] is not null) return true;
        return false;
    }

    private bool IsRowFull(int row)
    {
        for (int col = 0; col < Cols; col++)
            if (_cells[row, col] is null) return false;
        return true;
    }

    private void RemoveRow(int row)
    {
        for (int r = row; r > 0; r--)
            for (int col = 0; col < Cols; col++)
                _cells[r, col] = _cells[r - 1, col];
        for (int col = 0; col < Cols; col++)
            _cells[0, col] = null;
    }
}
