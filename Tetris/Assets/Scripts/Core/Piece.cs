using UnityEngine;

namespace TetrisMobile.Core
{
    /// <summary>
    /// Representa a peça ativa no tabuleiro.
    /// Controla posição, rotação e delega toda validação ao Grid recebido por parâmetro.
    /// </summary>
    public class Piece : MonoBehaviour
    {
        // ─── Estado ───────────────────────────────────────────────────────────

        /// <summary>Dados imutáveis do tetromino (forma + cor).</summary>
        public TetrominoData Dados { get; private set; }

        /// <summary>Posição do pivô no grid (coluna, linha).</summary>
        public Vector2Int Posicao { get; private set; }

        /// <summary>Índice de rotação atual: 0=0°, 1=90°, 2=180°, 3=270°.</summary>
        public int Rotacao { get; private set; }

        // ─── Inicialização ────────────────────────────────────────────────────

        /// <summary>
        /// Inicializa a peça com os dados do tetromino e posição de spawn.
        /// Deve ser chamado imediatamente após instanciar ou reciclar o GameObject.
        /// </summary>
        public void Inicializar(TetrominoData dados, Vector2Int posicaoInicial)
        {
            Dados    = dados;
            Posicao  = posicaoInicial;
            Rotacao  = 0;
        }

        // ─── Consultas ────────────────────────────────────────────────────────

        /// <summary>
        /// Retorna as posições absolutas de todas as células da peça no grid,
        /// considerando a posição e rotação atuais.
        /// </summary>
        public Vector2Int[] ObterCelulas()
        {
            return AplicarRotacaoEOffset(Dados.shape, Rotacao, Posicao);
        }

        // ─── Movimentação ─────────────────────────────────────────────────────

        /// <summary>
        /// Tenta mover a peça na direção informada.
        /// Retorna <c>true</c> e atualiza a posição se o movimento for válido.
        /// </summary>
        public bool Mover(Vector2Int direcao, Grid grid)
        {
            Vector2Int novaPosicao = Posicao + direcao;

            if (!MovimentoValido(Dados.shape, Rotacao, novaPosicao, grid))
                return false;

            Posicao = novaPosicao;
            return true;
        }

        /// <summary>
        /// Tenta rotar a peça 90°.
        /// Retorna <c>true</c> e atualiza a rotação se a posição resultante for válida.
        /// </summary>
        public bool Rotar(bool horario, Grid grid)
        {
            int novaRotacao = CalcularNovaRotacao(Rotacao, horario);

            if (!MovimentoValido(Dados.shape, novaRotacao, Posicao, grid))
                return false;

            Rotacao = novaRotacao;
            return true;
        }

        // ─── Helpers ──────────────────────────────────────────────────────────

        /// <summary>
        /// Aplica a matriz de rotação à forma e adiciona o offset de posição.
        /// Rotação horária 90°:   (x, y) → ( y, -x)
        /// Rotação anti-horária:  (x, y) → (-y,  x)
        /// </summary>
        private static Vector2Int[] AplicarRotacaoEOffset(
            Vector2Int[] forma, int rotacao, Vector2Int offset)
        {
            var resultado = new Vector2Int[forma.Length];

            for (int i = 0; i < forma.Length; i++)
            {
                Vector2Int celula = RotacionarCelula(forma[i], rotacao);
                resultado[i] = celula + offset;
            }

            return resultado;
        }

        /// <summary>
        /// Aplica a rotação horária <paramref name="vezes"/> vezes à célula.
        /// </summary>
        private static Vector2Int RotacionarCelula(Vector2Int celula, int vezes)
        {
            // Cada passo horário: (x, y) → (y, -x)
            for (int i = 0; i < vezes; i++)
                celula = new Vector2Int(celula.y, -celula.x);

            return celula;
        }

        /// <summary>
        /// Verifica se todas as células resultantes do movimento são válidas no grid.
        /// </summary>
        private static bool MovimentoValido(
            Vector2Int[] forma, int rotacao, Vector2Int posicao, Grid grid)
        {
            Vector2Int[] celulas = AplicarRotacaoEOffset(forma, rotacao, posicao);

            foreach (var celula in celulas)
            {
                if (!grid.PosicaoValida(celula.x, celula.y))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Calcula o próximo índice de rotação (0–3) em sentido horário ou anti-horário.
        /// </summary>
        private static int CalcularNovaRotacao(int rotacaoAtual, bool horario)
        {
            // +4 antes do módulo garante resultado positivo em C#
            return horario
                ? (rotacaoAtual + 1) % 4
                : (rotacaoAtual + 3) % 4;
        }
    }
}
