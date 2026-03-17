using Tetris.Game;
using Tetris.Models;
using Tetris.Services;

namespace Tetris.Rendering;

public class ConsoleRenderer
{
    private const int BoardLeft = 2;
    private const int BoardTop = 1;
    private const string BlockFull  = "██";
    private const string BlockGhost = "░░";
    private const string BlockEmpty = "  ";

    // Coluna inicial da sidebar (à direita do tabuleiro)
    private static int SideLeft => BoardLeft + Board.Cols * 2 + 3;

    public void Initialize()
    {
        Console.CursorVisible = false;
        Console.Clear();
        DrawBorder();
        DrawControls();
    }

    public void Render(TetrisGame game)
    {
        DrawBoard(game.Board, game.PendingClearRows, game.ClearAnimFrame);

        if (game.CurrentPiece is not null)
        {
            DrawGhost(game.GetGhostCells());
            DrawPiece(game.CurrentPiece);
        }

        DrawSidebar(game);

        if (game.State.IsPaused)
            DrawPaused();
        else if (game.State.IsGameOver)
            DrawGameOver();
    }

    private static void DrawBorder()
    {
        Console.ForegroundColor = ConsoleColor.White;

        At(BoardLeft - 1, BoardTop - 1);
        Console.Write("+" + new string('-', Board.Cols * 2) + "+");

        for (int row = 0; row < Board.Rows; row++)
        {
            At(BoardLeft - 1, BoardTop + row);
            Console.Write("|");
            At(BoardLeft + Board.Cols * 2, BoardTop + row);
            Console.Write("|");
        }

        At(BoardLeft - 1, BoardTop + Board.Rows);
        Console.Write("+" + new string('-', Board.Cols * 2) + "+");
    }

    private static void DrawControls()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        int left = SideLeft;
        At(left, 16); Console.Write("Controles:");
        At(left, 17); Console.Write("←/→  Mover    ");
        At(left, 18); Console.Write("↑    Girar    ");
        At(left, 19); Console.Write("↓    Descer   ");
        At(left, 20); Console.Write("SPC  HardDrop ");
        At(left, 21); Console.Write("C    Guardar  ");
        At(left, 22); Console.Write("M    Mudo     ");
        At(left, 23); Console.Write("P    Pausar   ");
        At(left, 24); Console.Write("Z    Girar ←  ");
        At(left, 25); Console.Write("Q    Sair     ");
    }

    private static void DrawBoard(Board board, int[] flashRows, int animFrame)
    {
        for (int row = 0; row < Board.Rows; row++)
        {
            bool isFlashing = Array.IndexOf(flashRows, row) >= 0;
            At(BoardLeft, BoardTop + row);
            for (int col = 0; col < Board.Cols; col++)
            {
                if (isFlashing)
                {
                    Console.ForegroundColor = animFrame % 2 == 0
                        ? ConsoleColor.White
                        : ConsoleColor.DarkGray;
                    Console.Write(BlockFull);
                    continue;
                }

                var color = board[row, col];
                if (color is not null)
                {
                    Console.ForegroundColor = color.Value;
                    Console.Write(BlockFull);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(BlockEmpty);
                }
            }
        }
    }

    private static void DrawGhost(IEnumerable<(int row, int col)> cells)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        foreach (var (row, col) in cells)
        {
            if (row < 0 || row >= Board.Rows) continue;
            At(BoardLeft + col * 2, BoardTop + row);
            Console.Write(BlockGhost);
        }
    }

    private static void DrawPiece(Tetromino piece)
    {
        Console.ForegroundColor = piece.Color;
        foreach (var (row, col) in piece.GetCells())
        {
            if (row < 0 || row >= Board.Rows) continue;
            At(BoardLeft + col * 2, BoardTop + row);
            Console.Write(BlockFull);
        }
    }

    private static void DrawSidebar(TetrisGame game)
    {
        int left = SideLeft;
        Console.ForegroundColor = ConsoleColor.White;

        At(left, 1); Console.Write("TETRIS        ");
        At(left, 3); Console.Write($"Pontos: {game.State.Score,6}");
        At(left, 4); Console.Write($"Nível:  {game.State.Level,6}");
        At(left, 5); Console.Write($"Linhas: {game.State.LinesCleared,6}");

        At(left, 7); Console.Write("Próxima:");

        // Limpa área da próxima peça
        for (int r = 0; r < 4; r++)
        {
            At(left, 8 + r);
            Console.Write("          ");
        }

        if (game.NextPiece is not null)
        {
            Console.ForegroundColor = game.NextPiece.Color;
            foreach (var (row, col) in game.NextPiece.GetCells())
            {
                At(left + col * 2, 8 + row);
                Console.Write(BlockFull);
            }
        }

        At(left, 13); Console.Write("Guardada:");

        // Limpa área da peça guardada
        for (int r = 0; r < 4; r++)
        {
            At(left, 14 + r);
            Console.Write("          ");
        }

        if (game.HeldPiece is not null)
        {
            Console.ForegroundColor = game.HeldPiece.Color;
            foreach (var (row, col) in game.HeldPiece.GetCells())
            {
                At(left + col * 2, 14 + row);
                Console.Write(BlockFull);
            }
        }
    }

    private static void DrawPaused()
    {
        int centerLeft = BoardLeft + Board.Cols - 7;
        int centerTop  = BoardTop  + Board.Rows / 2 - 1;

        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
        At(centerLeft, centerTop);     Console.Write("               ");
        At(centerLeft, centerTop + 1); Console.Write("    PAUSADO    ");
        At(centerLeft, centerTop + 2); Console.Write("  P p/ retomar ");
        At(centerLeft, centerTop + 3); Console.Write("               ");
        Console.ResetColor();
    }

    private static void DrawGameOver()
    {
        int centerLeft = BoardLeft + Board.Cols - 7;
        int centerTop  = BoardTop  + Board.Rows / 2 - 1;

        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.ForegroundColor = ConsoleColor.White;
        At(centerLeft, centerTop);     Console.Write("               ");
        At(centerLeft, centerTop + 1); Console.Write("  FIM DE JOGO  ");
        At(centerLeft, centerTop + 2); Console.Write("  Enter p/sair ");
        At(centerLeft, centerTop + 3); Console.Write("               ");
        Console.ResetColor();
    }

    public void DrawHighScores(IReadOnlyList<ScoreEntry> scores, int highlightScore)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        At(4, 1); Console.Write("══════════════════════════════");
        At(4, 2); Console.Write("        RECORDES              ");
        At(4, 3); Console.Write("══════════════════════════════");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        At(4, 4); Console.Write("  #  Pontos   Nível  Linhas  Data");

        for (int i = 0; i < scores.Count; i++)
        {
            var e = scores[i];
            bool isNew = e.Score == highlightScore;
            Console.ForegroundColor = isNew ? ConsoleColor.Cyan : ConsoleColor.White;
            At(4, 5 + i);
            Console.Write($" {i + 1,2}  {e.Score,6}   {e.Level,4}   {e.Lines,5}  {e.Date:dd/MM/yy}");
            if (isNew) Console.Write(" ◄");
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        At(4, 5 + scores.Count + 1);
        Console.Write("Pressione qualquer tecla para sair...");
        Console.ResetColor();
    }

    private static void At(int left, int top) =>
        Console.SetCursorPosition(left, top);
}
