namespace Tetris.Services;

public enum SoundEvent
{
    PieceLock,
    LineClear,
    Tetris,      // 4 linhas de uma vez
    HardDrop,
    LevelUp,
    GameOver,
}

public class SoundService
{
    public bool Muted { get; set; }

    private static readonly Dictionary<SoundEvent, (int freq, int ms)[]> Sounds = new()
    {
        [SoundEvent.PieceLock]  = [(220, 40)],
        [SoundEvent.HardDrop]   = [(300, 30), (200, 30)],
        [SoundEvent.LineClear]  = [(523, 60), (659, 60), (784, 80)],
        [SoundEvent.Tetris]     = [(523, 60), (659, 60), (784, 60), (1047, 120)],
        [SoundEvent.LevelUp]    = [(523, 80), (784, 80), (1047, 80), (1319, 120)],
        [SoundEvent.GameOver]   = [(440, 100), (349, 100), (294, 100), (220, 300)],
    };

    public void Play(SoundEvent evt)
    {
        if (Muted || !OperatingSystem.IsWindows() && !CanBeep()) return;

        var notes = Sounds[evt];
        Task.Run(() =>
        {
            foreach (var (freq, ms) in notes)
            {
                try { Console.Beep(freq, ms); }
                catch { return; }
            }
        });
    }

    // Linux/macOS: Console.Beep() sem argumentos funciona em alguns terminais
    private static bool CanBeep()
    {
        try { Console.Beep(); return true; }
        catch { return false; }
    }
}
