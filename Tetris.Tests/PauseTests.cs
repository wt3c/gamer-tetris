using Tetris.Game;
using Xunit;

namespace Tetris.Tests;

public class PauseTests
{
    [Fact]
    public void IsPaused_InicialmenteFalse()
    {
        var game = new TetrisGame();
        Assert.False(game.State.IsPaused);
    }

    [Fact]
    public void TogglePause_PausaOJogo()
    {
        var game = new TetrisGame();
        game.TogglePause();
        Assert.True(game.State.IsPaused);
    }

    [Fact]
    public void TogglePause_DuasVezes_Retoma()
    {
        var game = new TetrisGame();
        game.TogglePause();
        game.TogglePause();
        Assert.False(game.State.IsPaused);
    }

    [Fact]
    public void TogglePause_QuandoGameOver_NaoPausa()
    {
        var game = new TetrisGame();
        game.State.IsGameOver = true;
        game.TogglePause();
        Assert.False(game.State.IsPaused);
    }

    [Fact]
    public void Tick_QuandoPausado_NaoMovePeca()
    {
        var game = new TetrisGame();
        game.TogglePause();
        int rowAntes = game.CurrentPiece!.Row;

        for (int i = 0; i < 20; i++) game.Tick();

        Assert.Equal(rowAntes, game.CurrentPiece.Row);
    }

    [Fact]
    public void MoveLeft_QuandoPausado_NaoMove()
    {
        var game = new TetrisGame();
        game.TogglePause();
        int colAntes = game.CurrentPiece!.Col;
        game.MoveLeft();
        Assert.Equal(colAntes, game.CurrentPiece.Col);
    }

    [Fact]
    public void MoveRight_QuandoPausado_NaoMove()
    {
        var game = new TetrisGame();
        game.TogglePause();
        int colAntes = game.CurrentPiece!.Col;
        game.MoveRight();
        Assert.Equal(colAntes, game.CurrentPiece.Col);
    }

    [Fact]
    public void HardDrop_QuandoPausado_NaoDropa()
    {
        var game = new TetrisGame();
        var pecaAntes = game.CurrentPiece;
        game.TogglePause();
        game.HardDrop();
        Assert.Same(pecaAntes, game.CurrentPiece);
    }

    [Fact]
    public void Rotate_QuandoPausado_NaoRotaciona()
    {
        var game = new TetrisGame();
        var cellsAntes = game.CurrentPiece!.GetCells();
        game.TogglePause();
        game.Rotate(clockwise: true);
        Assert.Equal(cellsAntes, game.CurrentPiece.GetCells());
    }

    [Fact]
    public void Tick_ApósRetomar_MovePecaNovamente()
    {
        var game = new TetrisGame();
        game.TogglePause();
        game.TogglePause(); // retoma

        int rowAntes = game.CurrentPiece!.Row;
        for (int i = 0; i < 15; i++) game.Tick();

        Assert.True(game.CurrentPiece.Row > rowAntes);
    }
}
