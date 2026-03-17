using Tetris.Services;
using Xunit;

namespace Tetris.Tests;

public class SoundServiceTests
{
    [Fact]
    public void MutedFalse_PorPadrao()
    {
        var svc = new SoundService();
        Assert.False(svc.Muted);
    }

    [Fact]
    public void ToggleMuted_AlternaBool()
    {
        var svc = new SoundService();
        svc.Muted = true;
        Assert.True(svc.Muted);
        svc.Muted = false;
        Assert.False(svc.Muted);
    }

    [Fact]
    public void Play_QuandoMuted_NaoLancaExcecao()
    {
        var svc = new SoundService { Muted = true };
        var ex = Record.Exception(() => svc.Play(SoundEvent.GameOver));
        Assert.Null(ex);
    }

    [Fact]
    public void Play_TodosEventos_NaoLancaExcecao()
    {
        var svc = new SoundService { Muted = true }; // mudo para não depender de hardware
        foreach (var evt in Enum.GetValues<SoundEvent>())
        {
            var ex = Record.Exception(() => svc.Play(evt));
            Assert.Null(ex);
        }
    }
}
