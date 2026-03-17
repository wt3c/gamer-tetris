using Tetris.Game;
using Xunit;

namespace Tetris.Tests;

public class HoldTests
{
    [Fact]
    public void Hold_PrimeiraVez_GuardaPecaEAvanca()
    {
        var game = new TetrisGame();
        var tipoCurrent = game.CurrentPiece!.Type;
        var tipoNext = game.NextPiece!.Type;

        game.Hold();

        Assert.NotNull(game.HeldPiece);
        Assert.Equal(tipoCurrent, game.HeldPiece!.Type);
        Assert.Equal(tipoNext, game.CurrentPiece!.Type);
    }

    [Fact]
    public void Hold_SegundaVez_PecaGuardadaVoltaComoCurrent()
    {
        var game = new TetrisGame();
        game.Hold(); // guarda a primeira peça
        var tipoGuardada = game.HeldPiece!.Type;

        // Avança e libera o hold via lock
        game.HardDrop();

        // Segundo hold: o que estava guardado deve voltar como current
        game.Hold();

        Assert.Equal(tipoGuardada, game.CurrentPiece!.Type);
    }

    [Fact]
    public void Hold_DuasVezesSeguidasSemLock_NaoTroca()
    {
        var game = new TetrisGame();
        game.Hold();
        var tipoGuardadaApos1 = game.HeldPiece!.Type;
        var tipoCurrentApos1  = game.CurrentPiece!.Type;

        game.Hold(); // deve ser ignorado

        Assert.Equal(tipoGuardadaApos1, game.HeldPiece!.Type);
        Assert.Equal(tipoCurrentApos1,  game.CurrentPiece!.Type);
    }

    [Fact]
    public void Hold_ApósLock_LibераHoldNovamente()
    {
        var game = new TetrisGame();
        game.Hold();
        game.HardDrop(); // lock -> libera _holdUsed

        var tipoCurrent = game.CurrentPiece!.Type;
        game.Hold(); // deve funcionar

        Assert.Equal(tipoCurrent, game.HeldPiece!.Type);
    }

    [Fact]
    public void Hold_PecaGuardadaReiniciaNoTopo()
    {
        var game = new TetrisGame();
        game.Hold();
        game.HardDrop();
        game.Hold(); // troca guardada com atual

        // Peça retornada do hold deve começar na posição inicial
        Assert.True(game.CurrentPiece!.Row >= 0);
        Assert.True(game.CurrentPiece.Row < 3);
    }
}
