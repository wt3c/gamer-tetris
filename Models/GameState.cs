namespace Tetris.Models;

public class GameState
{
    public int Score { get; private set; }
    public int Level { get; private set; } = 1;
    public int LinesCleared { get; private set; }
    public bool IsGameOver { get; set; }
    public bool IsPaused { get; set; }

    // Pontos por linhas eliminadas de uma vez (Tetris scoring clássico)
    private static readonly int[] LinePoints = { 0, 100, 300, 500, 800 };

    public void AddLines(int lines)
    {
        LinesCleared += lines;
        Score += LinePoints[Math.Min(lines, 4)] * Level;
        Level = LinesCleared / 10 + 1;
    }
}
