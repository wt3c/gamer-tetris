using Tetris.Models;
using Tetris.Services;

namespace Tetris.Game;

public class TetrisGame
{
    public Board Board { get; } = new Board();
    public GameState State { get; } = new GameState();

    private readonly SoundService _sound;
    public Tetromino? CurrentPiece { get; private set; }
    public Tetromino? NextPiece { get; private set; }
    public Tetromino? HeldPiece { get; private set; }

    public int[] PendingClearRows { get; private set; } = [];
    public int ClearAnimFrame { get; private set; }
    private const int AnimFrames = 6;

    private readonly Random _random = new();
    private int _ticksUntilDrop;
    private bool _holdUsed;

    public TetrisGame(SoundService? sound = null)
    {
        _sound = sound ?? new SoundService();
        NextPiece = SpawnRandom();
        AdvancePiece();
    }

    // Quantos ticks até a peça descer um nível (diminui com o nível)
    private int DropInterval() => Math.Max(1, 10 - State.Level);

    private Tetromino SpawnRandom()
    {
        var types = Enum.GetValues<TetrominoType>();
        return new Tetromino(types[_random.Next(types.Length)]);
    }

    private void AdvancePiece()
    {
        CurrentPiece = NextPiece;
        NextPiece = SpawnRandom();
        _ticksUntilDrop = DropInterval();

        if (CurrentPiece is not null && !Board.IsValidPosition(CurrentPiece.GetCells()))
            State.IsGameOver = true;
    }

    public void TogglePause()
    {
        if (!State.IsGameOver)
            State.IsPaused = !State.IsPaused;
    }

    public void Tick()
    {
        if (State.IsGameOver || State.IsPaused) return;

        if (PendingClearRows.Length > 0)
        {
            ClearAnimFrame++;
            if (ClearAnimFrame >= AnimFrames)
            {
                int prevLevel = State.Level;
                Board.ClearSpecificLines(PendingClearRows);
                State.AddLines(PendingClearRows.Length);

                _sound.Play(PendingClearRows.Length >= 4 ? SoundEvent.Tetris : SoundEvent.LineClear);
                if (State.Level > prevLevel) _sound.Play(SoundEvent.LevelUp);
                if (State.IsGameOver) _sound.Play(SoundEvent.GameOver);

                PendingClearRows = [];
                ClearAnimFrame = 0;
                _holdUsed = false;
                AdvancePiece();
            }
            return;
        }

        if (CurrentPiece is null) return;

        if (--_ticksUntilDrop <= 0)
        {
            MoveDown();
            _ticksUntilDrop = DropInterval();
        }
    }

    public void MoveLeft()
    {
        if (CurrentPiece is null || State.IsPaused) return;
        CurrentPiece.Col--;
        if (!Board.IsValidPosition(CurrentPiece.GetCells()))
            CurrentPiece.Col++;
    }

    public void MoveRight()
    {
        if (CurrentPiece is null || State.IsPaused) return;
        CurrentPiece.Col++;
        if (!Board.IsValidPosition(CurrentPiece.GetCells()))
            CurrentPiece.Col--;
    }

    public void MoveDown()
    {
        if (CurrentPiece is null || State.IsPaused) return;
        CurrentPiece.Row++;
        if (!Board.IsValidPosition(CurrentPiece.GetCells()))
        {
            CurrentPiece.Row--;
            Lock();
        }
    }

    public void HardDrop()
    {
        if (CurrentPiece is null || State.IsPaused) return;
        while (Board.IsValidPosition(CurrentPiece.GetCells()))
            CurrentPiece.Row++;
        CurrentPiece.Row--;
        _sound.Play(SoundEvent.HardDrop);
        Lock();
    }

    public void Hold()
    {
        if (CurrentPiece is null || _holdUsed || State.IsPaused) return;
        _holdUsed = true;

        var toHold = new Tetromino(CurrentPiece.Type);

        if (HeldPiece is null)
        {
            HeldPiece = toHold;
            AdvancePiece();
        }
        else
        {
            var fromHold = new Tetromino(HeldPiece.Type);
            HeldPiece = toHold;
            CurrentPiece = fromHold;
            _ticksUntilDrop = DropInterval();

            if (!Board.IsValidPosition(CurrentPiece.GetCells()))
                State.IsGameOver = true;
        }
    }

    public void Rotate(bool clockwise)
    {
        if (CurrentPiece is null || State.IsPaused) return;

        if (clockwise) CurrentPiece.RotateClockwise();
        else CurrentPiece.RotateCounterClockwise();

        if (!Board.IsValidPosition(CurrentPiece.GetCells()))
        {
            // Wall kick: tenta deslocar lateralmente
            int[] kicks = { -1, 1, -2, 2 };
            bool resolved = false;
            foreach (var kick in kicks)
            {
                CurrentPiece.Col += kick;
                if (Board.IsValidPosition(CurrentPiece.GetCells()))
                {
                    resolved = true;
                    break;
                }
                CurrentPiece.Col -= kick;
            }

            if (!resolved)
            {
                if (clockwise) CurrentPiece.RotateCounterClockwise();
                else CurrentPiece.RotateClockwise();
            }
        }
    }

    // Retorna as células fantasma (onde a peça vai pousar)
    public (int row, int col)[] GetGhostCells()
    {
        if (CurrentPiece is null) return [];
        var ghost = CurrentPiece.Clone();
        while (Board.IsValidPosition(ghost.GetCells()))
            ghost.Row++;
        ghost.Row--;
        return ghost.GetCells();
    }

    private void Lock()
    {
        Board.PlacePiece(CurrentPiece!);
        var full = Board.FindFullLines();
        if (full.Length > 0)
        {
            PendingClearRows = full;
            ClearAnimFrame = 0;
            CurrentPiece = null;
        }
        else
        {
            _sound.Play(SoundEvent.PieceLock);
            _holdUsed = false;
            AdvancePiece();
        }

        if (State.IsGameOver) _sound.Play(SoundEvent.GameOver);
    }
}
