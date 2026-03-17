namespace Tetris.Services;

public record ScoreEntry(int Score, int Level, int Lines, DateTime Date);

public class HighScoreService
{
    private const int MaxEntries = 10;
    private readonly string _filePath;

    public HighScoreService(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".tetris_scores");
    }

    public IReadOnlyList<ScoreEntry> Load()
    {
        if (!File.Exists(_filePath)) return [];

        return File.ReadAllLines(_filePath)
            .Select(TryParse)
            .Where(e => e is not null)
            .Select(e => e!)
            .ToList();
    }

    public IReadOnlyList<ScoreEntry> Save(ScoreEntry entry)
    {
        var scores = Load()
            .Append(entry)
            .OrderByDescending(e => e.Score)
            .Take(MaxEntries)
            .ToList();

        File.WriteAllLines(_filePath, scores.Select(Serialize));
        return scores;
    }

    public bool IsHighScore(int score) =>
        Load() is { Count: < MaxEntries } || Load().Any(e => score > e.Score);

    private static string Serialize(ScoreEntry e) =>
        $"{e.Score}|{e.Level}|{e.Lines}|{e.Date:O}";

    private static ScoreEntry? TryParse(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 4) return null;
        if (!int.TryParse(parts[0], out var score)) return null;
        if (!int.TryParse(parts[1], out var level)) return null;
        if (!int.TryParse(parts[2], out var lines)) return null;
        if (!DateTime.TryParse(parts[3], out var date)) return null;
        return new ScoreEntry(score, level, lines, date);
    }
}
