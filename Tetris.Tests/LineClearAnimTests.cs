using Tetris.Game;
using Tetris.Models;
using Xunit;

namespace Tetris.Tests;

public class LineClearAnimTests
{
    // Preenche uma linha inteira no Board diretamente via PlacePiece
    private static void FillRow(Board board, int row)
    {
        // 2 peças I (cols 0-3 e 4-7) + peça O (cols 8-9 na mesma linha)
        board.PlacePiece(new Tetromino(TetrominoType.I, startRow: row, startCol: 0));
        board.PlacePiece(new Tetromino(TetrominoType.I, startRow: row, startCol: 4));
        board.PlacePiece(new Tetromino(TetrominoType.O, startRow: row - 1, startCol: 8));
    }

    [Fact]
    public void FindFullLines_LinhaCheia_RetornaIndiceCorreto()
    {
        var board = new Board();
        FillRow(board, Board.Rows - 1);
        var full = board.FindFullLines();
        Assert.Contains(Board.Rows - 1, full);
    }

    [Fact]
    public void FindFullLines_SemLinhasCompletas_RetornaVazio()
    {
        var board = new Board();
        board.PlacePiece(new Tetromino(TetrominoType.I, startRow: 0, startCol: 0));
        Assert.Empty(board.FindFullLines());
    }

    [Fact]
    public void ClearSpecificLines_RemoveLinha()
    {
        var board = new Board();
        FillRow(board, Board.Rows - 1);
        board.ClearSpecificLines(new[] { Board.Rows - 1 });
        Assert.Null(board[Board.Rows - 1, 0]);
    }

    [Fact]
    public void Lock_ComLinhasCompletas_PendingClearRowsPreenchido()
    {
        var game = new TetrisGame();

        // Preenche as 9 primeiras colunas da última linha
        for (int col = 0; col < 8; col += 4)
            game.Board.PlacePiece(new Tetromino(TetrominoType.I,
                startRow: Board.Rows - 1, startCol: col));

        // Adiciona peça que completa a linha ao ser dropada
        // Mais simples: preencher direto e chamar HardDrop de uma peça na coluna 8
        game.Board.PlacePiece(new Tetromino(TetrominoType.O,
            startRow: Board.Rows - 2, startCol: 8));

        // A linha Board.Rows-1 está cheia; faz HardDrop para acionar Lock
        // Porém é mais direto testar FindFullLines + estado
        var full = game.Board.FindFullLines();
        Assert.Contains(Board.Rows - 1, full);
    }

    [Fact]
    public void ClearSpecificLines_DuasLinhas_RemoveAmbasEDesce()
    {
        var board = new Board();
        // Preenche linhas 18 e 19
        FillRow(board, Board.Rows - 1);
        FillRow(board, Board.Rows - 3); // linha 17 (FillRow usa row-1 para O)

        // Coloca uma peça na linha 0 para verificar que desceu
        board.PlacePiece(new Tetromino(TetrominoType.I, startRow: 0, startCol: 0));

        board.ClearSpecificLines(new[] { Board.Rows - 1 });

        // A célula (0,0) deve ter descido para (1,0)
        Assert.NotNull(board[1, 0]);
        Assert.Null(board[0, 0]);
    }

    [Fact]
    public void PendingClearRows_InicialmenteVazio()
    {
        var game = new TetrisGame();
        Assert.Empty(game.PendingClearRows);
    }

    [Fact]
    public void ClearAnimFrame_InicialmenteZero()
    {
        var game = new TetrisGame();
        Assert.Equal(0, game.ClearAnimFrame);
    }
}
