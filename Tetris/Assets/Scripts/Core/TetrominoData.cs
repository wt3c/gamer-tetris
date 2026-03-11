using UnityEngine;

namespace TetrisMobile.Core
{
    /// <summary>
    /// Identifica cada um dos 7 tetrominós padrão.
    /// </summary>
    public enum TipoTetromino { I, O, T, S, Z, J, L }

    /// <summary>
    /// ScriptableObject que armazena a forma e a cor de um tetromino.
    /// As células são posições relativas ao pivô (0,0).
    ///
    /// Para criar no Editor: Assets → Create → TetrisMobile → Tetromino Data
    /// </summary>
    [CreateAssetMenu(fileName = "Tetromino", menuName = "TetrisMobile/Tetromino Data")]
    public class TetrominoData : ScriptableObject
    {
        [Tooltip("Tipo deste tetromino (usado para identificar e criar instâncias em testes).")]
        public TipoTetromino tipo;

        [Tooltip("Células relativas ao pivô (0,0). Definir no Inspector ou via CriarInstancia().")]
        public Vector2Int[] shape;

        [Tooltip("Cor exibida pelo renderer.")]
        public Color color = Color.white;

        // ─── Formas canônicas (spawn state, SRS) ─────────────────────────────
        //
        //  Eixo Y positivo = cima, X positivo = direita.
        //  Pivô em (0,0). Rotação 90° horário: (x,y) → (y,-x).
        //
        //  I:  · ■ ■ ■ ■ ·   shape: (-1,0)(0,0)(1,0)(2,0)
        //  O:  · ■ ■ ·         shape: (0,0)(1,0)(0,1)(1,1)
        //      · ■ ■ ·
        //  T:  · ■ ■ ■ ·      shape: (-1,0)(0,0)(1,0)(0,1)
        //        · ■ ·
        //  S:  · · ■ ■ ·      shape: (-1,0)(0,0)(0,1)(1,1)
        //      · ■ ■ · ·
        //  Z:  · ■ ■ · ·      shape: (0,0)(1,0)(-1,1)(0,1)
        //      · · ■ ■ ·
        //  J:  · ■ · · ·      shape: (-1,1)(-1,0)(0,0)(1,0)
        //      · ■ ■ ■ ·
        //  L:  · · · ■ ·      shape: (1,1)(-1,0)(0,0)(1,0)
        //      · ■ ■ ■ ·

        private static readonly Vector2Int[][] _formas = new Vector2Int[][]
        {
            // I
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0) },
            // O
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            // T
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
            // S
            new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            // Z
            new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1), new Vector2Int(0, 1) },
            // J
            new[] { new Vector2Int(-1, 1), new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0) },
            // L
            new[] { new Vector2Int(1, 1), new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0) },
        };

        private static readonly Color[] _cores = new Color[]
        {
            new Color(0f,   1f,   1f),   // I — ciano
            new Color(1f,   1f,   0f),   // O — amarelo
            new Color(0.6f, 0f,   1f),   // T — roxo
            new Color(0f,   1f,   0f),   // S — verde
            new Color(1f,   0f,   0f),   // Z — vermelho
            new Color(0f,   0f,   1f),   // J — azul
            new Color(1f,   0.5f, 0f),   // L — laranja
        };

        /// <summary>
        /// Retorna a forma canônica (sem rotação) para o tipo informado.
        /// </summary>
        public static Vector2Int[] ObterForma(TipoTetromino tipo) => _formas[(int)tipo];

        /// <summary>
        /// Retorna a cor padrão para o tipo informado.
        /// </summary>
        public static Color ObterCor(TipoTetromino tipo) => _cores[(int)tipo];

        /// <summary>
        /// Cria uma instância em memória (sem arquivo .asset) — útil em testes.
        /// </summary>
        public static TetrominoData CriarInstancia(TipoTetromino tipo)
        {
            var dado = CreateInstance<TetrominoData>();
            dado.tipo  = tipo;
            dado.shape = ObterForma(tipo);
            dado.color = ObterCor(tipo);
            return dado;
        }
    }
}
