using System;

namespace TetrisMobile.Core
{
    /// <summary>
    /// Representa o tabuleiro do Tetris: uma matriz de 10 colunas × 20 linhas.
    /// Classe puramente lógica, sem dependência de Unity ou MonoBehaviour.
    /// </summary>
    public class Grid
    {
        public const int Largura  = 10;
        public const int Altura   = 20;

        // true = célula ocupada por um bloco fixo
        private readonly bool[,] _celulas;

        public Grid()
        {
            _celulas = new bool[Largura, Altura];
        }

        // ─── Consultas ────────────────────────────────────────────────────────

        /// <summary>
        /// Verifica se a posição (x, y) está dentro dos limites e desocupada.
        /// </summary>
        public bool PosicaoValida(int x, int y)
        {
            if (x < 0 || x >= Largura) return false;
            if (y < 0 || y >= Altura)  return false;
            return !_celulas[x, y];
        }

        /// <summary>
        /// Retorna se a célula está ocupada. Lança exceção se fora dos limites.
        /// </summary>
        public bool EstaOcupada(int x, int y) => _celulas[x, y];

        // ─── Mutações ─────────────────────────────────────────────────────────

        /// <summary>
        /// Marca a célula como ocupada (trava um bloco no tabuleiro).
        /// </summary>
        public void OcuparCelula(int x, int y)
        {
            if (x < 0 || x >= Largura || y < 0 || y >= Altura)
                throw new ArgumentOutOfRangeException($"Posição ({x},{y}) fora do tabuleiro.");

            _celulas[x, y] = true;
        }

        /// <summary>
        /// Verifica e limpa todas as linhas completas.
        /// Retorna a quantidade de linhas limpas (útil para calcular pontuação).
        /// As linhas acima descem para preencher o espaço.
        /// </summary>
        public int LimparLinhasCompletas()
        {
            int linhasLimpas = 0;

            // Percorre de baixo para cima para simplificar o deslocamento
            for (int y = 0; y < Altura; y++)
            {
                if (LinhaCompleta(y))
                {
                    LimparLinha(y);
                    DeslocarLinhasParaBaixo(y);
                    // Reavalia a mesma linha pois desceu uma nova
                    y--;
                    linhasLimpas++;
                }
            }

            return linhasLimpas;
        }

        /// <summary>
        /// Reinicia o tabuleiro (todas as células vazias).
        /// </summary>
        public void Reiniciar()
        {
            Array.Clear(_celulas, 0, _celulas.Length);
        }

        // ─── Helpers privados ─────────────────────────────────────────────────

        private bool LinhaCompleta(int y)
        {
            for (int x = 0; x < Largura; x++)
            {
                if (!_celulas[x, y]) return false;
            }
            return true;
        }

        private void LimparLinha(int y)
        {
            for (int x = 0; x < Largura; x++)
                _celulas[x, y] = false;
        }

        /// <summary>
        /// Desloca todas as linhas acima de <paramref name="linhaRemovida"/> uma posição para baixo.
        /// </summary>
        private void DeslocarLinhasParaBaixo(int linhaRemovida)
        {
            for (int y = linhaRemovida; y < Altura - 1; y++)
            {
                for (int x = 0; x < Largura; x++)
                    _celulas[x, y] = _celulas[x, y + 1];
            }

            // Limpa a linha do topo (agora vazia)
            for (int x = 0; x < Largura; x++)
                _celulas[x, Altura - 1] = false;
        }
    }
}
