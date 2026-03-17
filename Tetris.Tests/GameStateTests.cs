using Tetris.Models;
using Xunit;

namespace Tetris.Tests;

public class GameStateTests
{
    [Fact]
    public void EstadoInicial_ValoresZerados()
    {
        var state = new GameState();
        Assert.Equal(0, state.Score);
        Assert.Equal(1, state.Level);
        Assert.Equal(0, state.LinesCleared);
        Assert.False(state.IsGameOver);
    }

    [Fact]
    public void AddLines_UmaLinha_100PontosNivel1()
    {
        var state = new GameState();
        state.AddLines(1);
        Assert.Equal(100, state.Score);
    }

    [Fact]
    public void AddLines_DuasLinhas_300PontosNivel1()
    {
        var state = new GameState();
        state.AddLines(2);
        Assert.Equal(300, state.Score);
    }

    [Fact]
    public void AddLines_TresLinhas_500PontosNivel1()
    {
        var state = new GameState();
        state.AddLines(3);
        Assert.Equal(500, state.Score);
    }

    [Fact]
    public void AddLines_QuatroLinhas_800PontosNivel1()
    {
        var state = new GameState();
        state.AddLines(4);
        Assert.Equal(800, state.Score);
    }

    [Fact]
    public void AddLines_10Linhas_NivelSobe()
    {
        var state = new GameState();
        for (int i = 0; i < 10; i++)
            state.AddLines(1);
        Assert.Equal(2, state.Level);
    }

    [Fact]
    public void AddLines_PontosMultiplicadosPorNivel()
    {
        var state = new GameState();
        for (int i = 0; i < 10; i++) state.AddLines(1); // sobe para nível 2
        var pontoAntes = state.Score;
        state.AddLines(1);
        Assert.Equal(pontoAntes + 100 * 2, state.Score);
    }

    [Fact]
    public void LinesCleared_AcumulaCorretamente()
    {
        var state = new GameState();
        state.AddLines(2);
        state.AddLines(3);
        Assert.Equal(5, state.LinesCleared);
    }
}
