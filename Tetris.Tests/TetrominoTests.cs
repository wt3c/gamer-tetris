using Tetris.Models;
using Xunit;

namespace Tetris.Tests;

public class TetrominoTests
{
    [Fact]
    public void GetCells_PecaI_QuatroCelulasHorizontais()
    {
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        var cells = peca.GetCells();
        Assert.Equal(4, cells.Length);
        Assert.All(cells, c => Assert.Equal(0, c.row));
    }

    [Fact]
    public void GetCells_OffsetAplicado()
    {
        var peca = new Tetromino(TetrominoType.I, startRow: 5, startCol: 3);
        var cells = peca.GetCells();
        Assert.All(cells, c => Assert.Equal(5, c.row));
        Assert.Equal(3, cells.Min(c => c.col));
    }

    [Fact]
    public void RotateClockwise_PecaI_MudaParaVertical()
    {
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        peca.RotateClockwise();
        var cells = peca.GetCells();
        Assert.Equal(4, cells.Length);
        Assert.All(cells, c => Assert.Equal(0, c.col));
    }

    [Fact]
    public void RotateClockwise_DuasVezes_VoltaOrigem()
    {
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        var original = peca.GetCells();
        peca.RotateClockwise();
        peca.RotateClockwise();
        var depois = peca.GetCells();
        Assert.Equal(original, depois);
    }

    [Fact]
    public void RotateCounterClockwise_PecaI_MudaParaVertical()
    {
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        peca.RotateCounterClockwise();
        var cells = peca.GetCells();
        Assert.All(cells, c => Assert.Equal(0, c.col));
    }

    [Fact]
    public void RotateClockwiseThenCounterClockwise_VoltaOrigem()
    {
        var peca = new Tetromino(TetrominoType.T, startRow: 0, startCol: 0);
        var original = peca.GetCells();
        peca.RotateClockwise();
        peca.RotateCounterClockwise();
        Assert.Equal(original, peca.GetCells());
    }

    [Fact]
    public void PecaO_Rotar_NaoMuda()
    {
        var peca = new Tetromino(TetrominoType.O, startRow: 0, startCol: 0);
        var original = peca.GetCells();
        peca.RotateClockwise();
        Assert.Equal(original, peca.GetCells());
    }

    [Fact]
    public void Clone_CriaCopiaIndependente()
    {
        var peca = new Tetromino(TetrominoType.T, startRow: 2, startCol: 4);
        peca.RotateClockwise();
        var clone = peca.Clone();

        Assert.Equal(peca.GetCells(), clone.GetCells());

        // Alterar o clone não afeta o original
        clone.Row = 10;
        Assert.NotEqual(peca.Row, clone.Row);
    }

    [Theory]
    [InlineData(TetrominoType.I,  ConsoleColor.Cyan)]
    [InlineData(TetrominoType.O,  ConsoleColor.Yellow)]
    [InlineData(TetrominoType.T,  ConsoleColor.Magenta)]
    [InlineData(TetrominoType.S,  ConsoleColor.Green)]
    [InlineData(TetrominoType.Z,  ConsoleColor.Red)]
    [InlineData(TetrominoType.J,  ConsoleColor.Blue)]
    [InlineData(TetrominoType.L,  ConsoleColor.DarkYellow)]
    public void Color_CorretoParaCadaTipo(TetrominoType tipo, ConsoleColor corEsperada)
    {
        var peca = new Tetromino(tipo);
        Assert.Equal(corEsperada, peca.Color);
    }
}
