using Tetris.Models;
using Xunit;

namespace Tetris.Tests;

public class BoardTests
{
    [Fact]
    public void IsValidPosition_CelulaDentroDoTabuleiro_RetornaTrue()
    {
        var board = new Board();
        var celulas = new[] { (0, 0), (0, 1), (1, 0) };
        Assert.True(board.IsValidPosition(celulas));
    }

    [Fact]
    public void IsValidPosition_ColunaFora_RetornaFalse()
    {
        var board = new Board();
        Assert.False(board.IsValidPosition(new[] { (0, Board.Cols) }));
    }

    [Fact]
    public void IsValidPosition_ColunaNegativa_RetornaFalse()
    {
        var board = new Board();
        Assert.False(board.IsValidPosition(new[] { (0, -1) }));
    }

    [Fact]
    public void IsValidPosition_LinhaFora_RetornaFalse()
    {
        var board = new Board();
        Assert.False(board.IsValidPosition(new[] { (Board.Rows, 0) }));
    }

    [Fact]
    public void IsValidPosition_CelulasOcupadas_RetornaFalse()
    {
        var board = new Board();
        var peca = new Tetromino(TetrominoType.O, startRow: 0, startCol: 0);
        board.PlacePiece(peca);
        Assert.False(board.IsValidPosition(new[] { (0, 0) }));
    }

    [Fact]
    public void ClearLines_LinhaCheia_RemoveERetornaUm()
    {
        var board = new Board();
        // Duas peças I preenchem cols 0-3 e 4-7 na última linha
        board.PlacePiece(new Tetromino(TetrominoType.I, startRow: Board.Rows - 1, startCol: 0));
        board.PlacePiece(new Tetromino(TetrominoType.I, startRow: Board.Rows - 1, startCol: 4));
        // Peça O preenche cols 8-9 nas duas últimas linhas (linha Board.Rows-1 fica completa)
        board.PlacePiece(new Tetromino(TetrominoType.O, startRow: Board.Rows - 2, startCol: 8));

        int cleared = board.ClearLines();
        Assert.Equal(1, cleared);
    }

    [Fact]
    public void ClearLines_SemLinhasCompletas_RetornaZero()
    {
        var board = new Board();
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        board.PlacePiece(peca);
        Assert.Equal(0, board.ClearLines());
    }

    [Fact]
    public void PlacePiece_RegistraCor()
    {
        var board = new Board();
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        board.PlacePiece(peca);

        // Peça I na rotação 0 ocupa (0,0..3)
        Assert.Equal(peca.Color, board[0, 0]);
        Assert.Equal(peca.Color, board[0, 3]);
    }

    [Fact]
    public void IsTopBlocked_TabuleiroCheioNoCima_RetornaTrue()
    {
        var board = new Board();
        var peca = new Tetromino(TetrominoType.I, startRow: 0, startCol: 0);
        board.PlacePiece(peca);
        Assert.True(board.IsTopBlocked());
    }

    [Fact]
    public void IsTopBlocked_TabuleirVazio_RetornaFalse()
    {
        var board = new Board();
        Assert.False(board.IsTopBlocked());
    }
}
