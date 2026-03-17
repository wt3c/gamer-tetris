namespace Tetris.Input;

public enum GameAction
{
    None,
    MoveLeft,
    MoveRight,
    MoveDown,
    RotateClockwise,
    RotateCounterClockwise,
    HardDrop,
    Hold,
    ToggleMute,
    Pause,
    Quit,
}

public static class InputHandler
{
    public static GameAction ReadInput()
    {
        if (!Console.KeyAvailable) return GameAction.None;

        return Console.ReadKey(intercept: true).Key switch
        {
            ConsoleKey.LeftArrow  or ConsoleKey.A => GameAction.MoveLeft,
            ConsoleKey.RightArrow or ConsoleKey.D => GameAction.MoveRight,
            ConsoleKey.DownArrow  or ConsoleKey.S => GameAction.MoveDown,
            ConsoleKey.UpArrow    or ConsoleKey.W => GameAction.RotateClockwise,
            ConsoleKey.Z                          => GameAction.RotateCounterClockwise,
            ConsoleKey.Spacebar                   => GameAction.HardDrop,
            ConsoleKey.C                          => GameAction.Hold,
            ConsoleKey.M                          => GameAction.ToggleMute,
            ConsoleKey.P                          => GameAction.Pause,
            ConsoleKey.Q or ConsoleKey.Escape     => GameAction.Quit,
            _                                     => GameAction.None,
        };
    }
}
