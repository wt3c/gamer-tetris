namespace Tetris.Models;

public class Tetromino
{
    public TetrominoType Type { get; }
    public int Row { get; set; }
    public int Col { get; set; }

    private int _rotation;

    // Todas as rotações de cada peça: [rotação][célula] = (row, col)
    private static readonly Dictionary<TetrominoType, (int row, int col)[][]> Rotations = new()
    {
        [TetrominoType.I] = new[]
        {
            new[] { (0, 0), (0, 1), (0, 2), (0, 3) },
            new[] { (0, 0), (1, 0), (2, 0), (3, 0) },
        },
        [TetrominoType.O] = new[]
        {
            new[] { (0, 0), (0, 1), (1, 0), (1, 1) },
        },
        [TetrominoType.T] = new[]
        {
            new[] { (0, 1), (1, 0), (1, 1), (1, 2) },
            new[] { (0, 0), (1, 0), (1, 1), (2, 0) },
            new[] { (0, 0), (0, 1), (0, 2), (1, 1) },
            new[] { (0, 1), (1, 0), (1, 1), (2, 1) },
        },
        [TetrominoType.S] = new[]
        {
            new[] { (0, 1), (0, 2), (1, 0), (1, 1) },
            new[] { (0, 0), (1, 0), (1, 1), (2, 1) },
        },
        [TetrominoType.Z] = new[]
        {
            new[] { (0, 0), (0, 1), (1, 1), (1, 2) },
            new[] { (0, 1), (1, 0), (1, 1), (2, 0) },
        },
        [TetrominoType.J] = new[]
        {
            new[] { (0, 0), (1, 0), (1, 1), (1, 2) },
            new[] { (0, 0), (0, 1), (1, 0), (2, 0) },
            new[] { (0, 0), (0, 1), (0, 2), (1, 2) },
            new[] { (0, 1), (1, 1), (2, 0), (2, 1) },
        },
        [TetrominoType.L] = new[]
        {
            new[] { (0, 2), (1, 0), (1, 1), (1, 2) },
            new[] { (0, 0), (1, 0), (2, 0), (2, 1) },
            new[] { (0, 0), (0, 1), (0, 2), (1, 0) },
            new[] { (0, 0), (0, 1), (1, 1), (2, 1) },
        },
    };

    public static readonly Dictionary<TetrominoType, ConsoleColor> Colors = new()
    {
        [TetrominoType.I] = ConsoleColor.Cyan,
        [TetrominoType.O] = ConsoleColor.Yellow,
        [TetrominoType.T] = ConsoleColor.Magenta,
        [TetrominoType.S] = ConsoleColor.Green,
        [TetrominoType.Z] = ConsoleColor.Red,
        [TetrominoType.J] = ConsoleColor.Blue,
        [TetrominoType.L] = ConsoleColor.DarkYellow,
    };

    public Tetromino(TetrominoType type, int startRow = 0, int startCol = 3)
    {
        Type = type;
        Row = startRow;
        Col = startCol;
        _rotation = 0;
    }

    public ConsoleColor Color => Colors[Type];

    public (int row, int col)[] GetCells()
    {
        var rotations = Rotations[Type];
        return rotations[_rotation % rotations.Length]
            .Select(c => (c.row + Row, c.col + Col))
            .ToArray();
    }

    public void RotateClockwise() =>
        _rotation = (_rotation + 1) % Rotations[Type].Length;

    public void RotateCounterClockwise() =>
        _rotation = (_rotation + Rotations[Type].Length - 1) % Rotations[Type].Length;

    public Tetromino Clone()
    {
        var clone = new Tetromino(Type, Row, Col);
        clone._rotation = _rotation;
        return clone;
    }
}
