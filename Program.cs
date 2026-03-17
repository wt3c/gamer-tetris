using Tetris.Game;
using Tetris.Input;
using Tetris.Rendering;
using Tetris.Services;

var sound        = new SoundService();
var game         = new TetrisGame(sound);
var renderer     = new ConsoleRenderer();
var highScoreSvc = new HighScoreService();

renderer.Initialize();

const int TickMs = 50; // 20 fps

bool running = true;
while (running)
{
    var action = InputHandler.ReadInput();

    switch (action)
    {
        case GameAction.MoveLeft:             game.MoveLeft();              break;
        case GameAction.MoveRight:            game.MoveRight();             break;
        case GameAction.MoveDown:             game.MoveDown();              break;
        case GameAction.RotateClockwise:      game.Rotate(clockwise: true); break;
        case GameAction.RotateCounterClockwise: game.Rotate(clockwise: false); break;
        case GameAction.HardDrop:             game.HardDrop();              break;
        case GameAction.Hold:                 game.Hold();                  break;
        case GameAction.ToggleMute:           sound.Muted = !sound.Muted;  break;
        case GameAction.Pause:                game.TogglePause();           break;
        case GameAction.Quit:                 running = false;              break;
    }

    if (!running) break;

    game.Tick();
    renderer.Render(game);

    if (game.State.IsGameOver)
    {
        renderer.Render(game);
        Thread.Sleep(1200);
        var entry  = new ScoreEntry(game.State.Score, game.State.Level, game.State.LinesCleared, DateTime.Now);
        var scores = highScoreSvc.Save(entry);
        renderer.DrawHighScores(scores, game.State.Score);
        Console.ReadKey(intercept: true);
        break;
    }

    Thread.Sleep(TickMs);
}

Console.ResetColor();
Console.CursorVisible = true;
Console.Clear();
