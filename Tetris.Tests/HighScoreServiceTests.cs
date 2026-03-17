using Tetris.Services;
using Xunit;

namespace Tetris.Tests;

public class HighScoreServiceTests : IDisposable
{
    private readonly string _tempFile = Path.GetTempFileName();
    private readonly HighScoreService _svc;

    public HighScoreServiceTests()
    {
        _svc = new HighScoreService(_tempFile);
    }

    public void Dispose() => File.Delete(_tempFile);

    [Fact]
    public void Load_ArquivoInexistente_RetornaListaVazia()
    {
        var svc = new HighScoreService(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));
        Assert.Empty(svc.Load());
    }

    [Fact]
    public void Save_PrimeiraEntrada_SalvaERetorna()
    {
        var entry = new ScoreEntry(500, 1, 5, DateTime.Now);
        var scores = _svc.Save(entry);
        Assert.Single(scores);
        Assert.Equal(500, scores[0].Score);
    }

    [Fact]
    public void Save_MultiplasentradaS_OrdenaDecrescente()
    {
        _svc.Save(new ScoreEntry(100, 1, 1, DateTime.Now));
        _svc.Save(new ScoreEntry(500, 2, 5, DateTime.Now));
        var scores = _svc.Save(new ScoreEntry(300, 1, 3, DateTime.Now));

        Assert.Equal(500, scores[0].Score);
        Assert.Equal(300, scores[1].Score);
        Assert.Equal(100, scores[2].Score);
    }

    [Fact]
    public void Save_MaisDe10Entradas_MantemApenas10()
    {
        for (int i = 0; i < 12; i++)
            _svc.Save(new ScoreEntry(i * 100, 1, i, DateTime.Now));

        Assert.Equal(10, _svc.Load().Count);
    }

    [Fact]
    public void Save_MaisDe10Entradas_DescartaMenores()
    {
        for (int i = 0; i < 12; i++)
            _svc.Save(new ScoreEntry(i * 100, 1, i, DateTime.Now));

        var scores = _svc.Load();
        Assert.True(scores.Min(e => e.Score) >= 200); // os 2 menores (0 e 100) descartados
    }

    [Fact]
    public void Load_ApósSave_RetornaMesmaEntrada()
    {
        var data = new DateTime(2026, 1, 15);
        _svc.Save(new ScoreEntry(800, 3, 12, data));

        var loaded = _svc.Load();
        Assert.Single(loaded);
        Assert.Equal(800, loaded[0].Score);
        Assert.Equal(3,   loaded[0].Level);
        Assert.Equal(12,  loaded[0].Lines);
        Assert.Equal(data, loaded[0].Date);
    }

    [Fact]
    public void IsHighScore_ListaVazia_RetornaTrue()
    {
        Assert.True(_svc.IsHighScore(1));
    }

    [Fact]
    public void IsHighScore_ScoreMaiorQueMinimo_RetornaTrue()
    {
        for (int i = 1; i <= 10; i++)
            _svc.Save(new ScoreEntry(i * 100, 1, i, DateTime.Now));

        Assert.True(_svc.IsHighScore(1500));
    }

    [Fact]
    public void IsHighScore_ScoreMenorQueMinimo_RetornaFalse()
    {
        for (int i = 1; i <= 10; i++)
            _svc.Save(new ScoreEntry(i * 100, 1, i, DateTime.Now));

        Assert.False(_svc.IsHighScore(50));
    }
}
