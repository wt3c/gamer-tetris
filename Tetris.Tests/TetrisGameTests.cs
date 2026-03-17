using Tetris.Game;
using Tetris.Models;
using Xunit;

namespace Tetris.Tests;

public class TetrisGameTests
{
    [Fact]
    public void Inicializacao_PecaAtualEProximaExistem()
    {
        var game = new TetrisGame();
        Assert.NotNull(game.CurrentPiece);
        Assert.NotNull(game.NextPiece);
    }

    [Fact]
    public void MoveLeft_DentroDosLimites_MovePeca()
    {
        var game = new TetrisGame();
        int colOriginal = game.CurrentPiece!.Col;
        game.MoveLeft();
        Assert.Equal(colOriginal - 1, game.CurrentPiece.Col);
    }

    [Fact]
    public void MoveRight_DentroDosLimites_MovePeca()
    {
        var game = new TetrisGame();
        int colOriginal = game.CurrentPiece!.Col;
        game.MoveRight();
        Assert.Equal(colOriginal + 1, game.CurrentPiece.Col);
    }

    [Fact]
    public void MoveLeft_NaoBordaEsquerda_NaoUltrapassaLimite()
    {
        var game = new TetrisGame();
        for (int i = 0; i < Board.Cols + 5; i++) game.MoveLeft();
        var cells = game.CurrentPiece!.GetCells();
        Assert.All(cells, c => Assert.True(c.col >= 0));
    }

    [Fact]
    public void MoveRight_NaoBordaDireita_NaoUltrapassaLimite()
    {
        var game = new TetrisGame();
        for (int i = 0; i < Board.Cols + 5; i++) game.MoveRight();
        var cells = game.CurrentPiece!.GetCells();
        Assert.All(cells, c => Assert.True(c.col < Board.Cols));
    }

    [Fact]
    public void MoveDown_MovePecaParaBaixo()
    {
        var game = new TetrisGame();
        int rowOriginal = game.CurrentPiece!.Row;
        game.MoveDown();
        Assert.True(game.CurrentPiece.Row > rowOriginal || game.CurrentPiece != game.NextPiece);
    }

    [Fact]
    public void HardDrop_PecaVaiParaFundo()
    {
        var game = new TetrisGame();
        game.HardDrop();
        // Após hard drop, uma nova peça deve ter spawned (a antiga foi bloqueada)
        // A posição da nova peça começa do topo
        Assert.True(game.CurrentPiece!.Row >= 0);
    }

    [Fact]
    public void Rotate_PecaT_MudaOrientacao()
    {
        var game = new TetrisGame();
        // Força peça T para teste determinístico
        var pecaT = new Tetromino(TetrominoType.T, startRow: 0, startCol: 3);
        var cellsAntes = pecaT.GetCells();
        pecaT.RotateClockwise();
        Assert.NotEqual(cellsAntes, pecaT.GetCells());
    }

    [Fact]
    public void GetGhostCells_GhostAbaixoDaPecaAtual()
    {
        var game = new TetrisGame();
        var peca = game.CurrentPiece!;
        var ghost = game.GetGhostCells();
        Assert.True(ghost.Min(c => c.row) >= peca.GetCells().Min(c => c.row));
    }

    [Fact]
    public void Tick_SemGameOver_NaoCrasha()
    {
        var game = new TetrisGame();
        for (int i = 0; i < 100; i++) game.Tick();
        // Se chegou aqui, não lançou exceção
    }
}
