using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TetrisMobile.Core
{
    /// <summary>
    /// Estados possíveis da partida.
    /// </summary>
    public enum EstadoJogo { Jogando, Pausado, GameOver }

    /// <summary>
    /// Máquina de estados central do jogo.
    /// Orquestra o loop principal: spawn → gravidade → travamento → limpeza → próxima peça.
    /// Não usa Singleton — recebe todas as dependências via Inspector.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ─── Referências (configurar no Inspector) ────────────────────────────

        [Header("Dependências")]
        [Tooltip("Grid lógico do tabuleiro. Arraste o componente Grid da cena.")]
        [SerializeField] private Grid _grid;

        [Tooltip("Os 7 ScriptableObjects de tetromino (I, O, T, S, Z, J, L).")]
        [SerializeField] private TetrominoData[] _tetrominoes;

        [Tooltip("Prefab com o componente Piece. Será instanciado uma vez e reusado.")]
        [SerializeField] private Piece _prefabPeca;

        // ─── Eventos públicos ─────────────────────────────────────────────────

        [Header("Eventos")]
        [Tooltip("Disparado quando uma ou mais linhas são limpas. Parâmetro: quantidade de linhas.")]
        public UnityEvent<int> OnLineClear  = new();

        [Tooltip("Disparado quando o jogo termina (peça não coube no spawn).")]
        public UnityEvent        OnGameOver   = new();

        [Tooltip("Disparado sempre que a pontuação muda. Parâmetro: nova pontuação.")]
        public UnityEvent<int>  OnScoreChanged = new();

        // ─── Estado interno ───────────────────────────────────────────────────

        /// <summary>Estado atual da máquina de estados.</summary>
        public EstadoJogo Estado { get; private set; } = EstadoJogo.GameOver;

        /// <summary>Pontuação acumulada na partida.</summary>
        public int Pontuacao { get; private set; }

        /// <summary>Nível atual (começa em 1, sobe a cada 10 linhas limpas).</summary>
        public int Nivel { get; private set; }

        /// <summary>Total de linhas limpas na partida.</summary>
        public int LinhasLimpas { get; private set; }

        // Posição de spawn: coluna central, linha quase no topo.
        // Usa Altura-2 para que peças com célula em +1 (O, T, S, Z, J, L) caibam.
        private static readonly Vector2Int _posicaoSpawn =
            new Vector2Int(Grid.Largura / 2 - 1, Grid.Altura - 2);

        private Piece       _pecaAtual;
        private Coroutine   _corotinaGravidade;

        // Tempo (segundos) entre cada descida automática. Diminui com o nível.
        private float _tempoGravidade = 1f;

        // ─── Ciclo de vida Unity ──────────────────────────────────────────────

        private void Awake()
        {
            // Instancia a peça uma única vez; ela será reinicializada a cada spawn.
            _pecaAtual = Instantiate(_prefabPeca);
            _pecaAtual.gameObject.SetActive(false);
        }

        // ─── API pública ──────────────────────────────────────────────────────

        /// <summary>
        /// Inicia ou reinicia uma partida do zero:
        /// reseta grid, pontuação e spawna a primeira peça.
        /// </summary>
        public void IniciarJogo()
        {
            _grid.Reiniciar();

            Pontuacao    = 0;
            Nivel        = 1;
            LinhasLimpas = 0;
            _tempoGravidade = CalcularGravidade(Nivel);

            Estado = EstadoJogo.Jogando;
            SpawnarPeca();
        }

        /// <summary>
        /// Pausa o jogo se estiver rodando. Interrompe a corrotina de gravidade.
        /// </summary>
        public void PausarJogo()
        {
            if (Estado != EstadoJogo.Jogando) return;

            Estado = EstadoJogo.Pausado;
            PararGravidade();
        }

        /// <summary>
        /// Retoma o jogo se estiver pausado. Reinicia a corrotina de gravidade.
        /// </summary>
        public void RetornarJogo()
        {
            if (Estado != EstadoJogo.Pausado) return;

            Estado = EstadoJogo.Jogando;
            IniciarGravidade();
        }

        // ─── Spawn ────────────────────────────────────────────────────────────

        /// <summary>
        /// Escolhe um tetromino aleatório, posiciona a peça no spawn e verifica
        /// se há espaço. Caso não haja, declara GameOver.
        /// </summary>
        private void SpawnarPeca()
        {
            // Seleciona dados aleatórios entre os 7 tetrominós
            TetrominoData dados = _tetrominoes[Random.Range(0, _tetrominoes.Length)];

            // Reinicializa o GameObject de peça com os novos dados
            _pecaAtual.gameObject.SetActive(true);
            _pecaAtual.Inicializar(dados, _posicaoSpawn);

            // Verifica se a posição de spawn está livre; caso contrário, fim de jogo
            foreach (Vector2Int celula in _pecaAtual.ObterCelulas())
            {
                if (!_grid.PosicaoValida(celula.x, celula.y))
                {
                    DeclararGameOver();
                    return;
                }
            }

            // Posição válida: inicia a gravidade para esta peça
            IniciarGravidade();
        }

        // ─── Travamento de peça ───────────────────────────────────────────────

        /// <summary>
        /// Chamado quando a peça não consegue mais descer.
        /// Ocupa as células no grid, verifica/limpa linhas completas,
        /// atualiza pontuação e spawna a próxima peça.
        /// </summary>
        private void TravarPeca()
        {
            // Para a gravidade antes de processar o travamento
            PararGravidade();

            // Marca cada célula da peça como ocupada no grid lógico
            foreach (Vector2Int celula in _pecaAtual.ObterCelulas())
                _grid.OcuparCelula(celula.x, celula.y);

            _pecaAtual.gameObject.SetActive(false);

            // Verifica e limpa linhas completas
            int linhasFeitas = _grid.LimparLinhasCompletas();

            if (linhasFeitas > 0)
                ProcessarPontuacao(linhasFeitas);

            // Spawna a próxima peça (pode declarar GameOver internamente)
            SpawnarPeca();
        }

        // ─── Pontuação e nível ────────────────────────────────────────────────

        /// <summary>
        /// Atualiza pontuação, contagem de linhas e nível após um conjunto de linhas limpas.
        /// Fórmula: 100 × linhas × nível atual.
        /// </summary>
        private void ProcessarPontuacao(int linhas)
        {
            int pontosGanhos = 100 * linhas * Nivel;
            Pontuacao   += pontosGanhos;
            LinhasLimpas += linhas;

            // Sobe de nível a cada 10 linhas acumuladas
            int novoNivel = (LinhasLimpas / 10) + 1;
            if (novoNivel != Nivel)
            {
                Nivel = novoNivel;
                // Recalcula o tempo de gravidade para o novo nível
                _tempoGravidade = CalcularGravidade(Nivel);
            }

            OnLineClear.Invoke(linhas);
            OnScoreChanged.Invoke(Pontuacao);
        }

        /// <summary>
        /// Calcula o intervalo de gravidade (segundos) para um nível.
        /// Começa em 1 s no nível 1, reduz 0,1 s por nível, mínimo de 0,1 s.
        /// </summary>
        private static float CalcularGravidade(int nivel) =>
            Mathf.Max(0.1f, 1f - (nivel - 1) * 0.1f);

        // ─── Game Over ────────────────────────────────────────────────────────

        /// <summary>
        /// Transiciona para o estado GameOver e notifica os ouvintes.
        /// </summary>
        private void DeclararGameOver()
        {
            Estado = EstadoJogo.GameOver;
            _pecaAtual.gameObject.SetActive(false);
            OnGameOver.Invoke();
        }

        // ─── Corrotina de gravidade ───────────────────────────────────────────

        /// <summary>
        /// Inicia a corrotina que empurra a peça para baixo a cada <see cref="_tempoGravidade"/> s.
        /// Garante que não haja duas corrotinas rodando ao mesmo tempo.
        /// </summary>
        private void IniciarGravidade()
        {
            PararGravidade();
            _corotinaGravidade = StartCoroutine(CorotinaGravidade());
        }

        /// <summary>
        /// Para a corrotina de gravidade, se houver uma ativa.
        /// </summary>
        private void PararGravidade()
        {
            if (_corotinaGravidade != null)
            {
                StopCoroutine(_corotinaGravidade);
                _corotinaGravidade = null;
            }
        }

        /// <summary>
        /// Loop de gravidade: a cada <see cref="_tempoGravidade"/> segundos tenta
        /// mover a peça uma linha para baixo. Se não conseguir, trava a peça.
        /// Usa Vector2Int(0,-1) pois y=0 é a base do grid.
        /// </summary>
        private IEnumerator CorotinaGravidade()
        {
            var descida = new Vector2Int(0, -1);

            while (Estado == EstadoJogo.Jogando)
            {
                yield return new WaitForSeconds(_tempoGravidade);

                // Dupla checagem após o yield (estado pode ter mudado durante a espera)
                if (Estado != EstadoJogo.Jogando) yield break;

                bool desceu = _pecaAtual.Mover(descida, _grid);

                // Se não conseguiu descer, a peça encostou — trava e spawna próxima
                if (!desceu)
                    TravarPeca();
            }
        }
    }
}
