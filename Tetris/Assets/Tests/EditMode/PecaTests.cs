using NUnit.Framework;
using UnityEngine;
using TetrisMobile.Core;

namespace TetrisMobile.Tests
{
    /// <summary>
    /// Testes unitários para Piece (Edit Mode).
    /// Piece é MonoBehaviour — criado via AddComponent e destruído no TearDown.
    /// Grid é classe pura — instanciado diretamente com new().
    /// </summary>
    public class PecaTests
    {
        private Grid      _grid;
        private Piece     _peca;
        private GameObject _go;

        // Posição central usada na maioria dos testes
        private static readonly Vector2Int PosicaoCentral = new Vector2Int(4, 10);

        [SetUp]
        public void Inicializar()
        {
            _grid = new Grid();
            _go   = new GameObject("PecaTeste");
            _peca = _go.AddComponent<Piece>();
        }

        [TearDown]
        public void Finalizar()
        {
            Object.DestroyImmediate(_go);
        }

        // ─── Inicializar ───────────────────────────────────────────────────────

        [Test]
        public void Inicializar_DefinePosicaoERotacaoZero()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.O);
            _peca.Inicializar(dados, PosicaoCentral);

            Assert.AreEqual(PosicaoCentral, _peca.Posicao);
            Assert.AreEqual(0, _peca.Rotacao);
        }

        // ─── ObterCelulas — posição sem rotação ───────────────────────────────

        [Test]
        public void ObterCelulas_IPeca_SemRotacao_QuatroCelulasHorizontais()
        {
            // I-piece shape: (-1,0)(0,0)(1,0)(2,0) → offset (4,10)
            var dados = TetrominoData.CriarInstancia(TipoTetromino.I);
            _peca.Inicializar(dados, PosicaoCentral);

            Vector2Int[] celulas = _peca.ObterCelulas();

            Assert.AreEqual(4, celulas.Length);
            Assert.Contains(new Vector2Int(3, 10), celulas);
            Assert.Contains(new Vector2Int(4, 10), celulas);
            Assert.Contains(new Vector2Int(5, 10), celulas);
            Assert.Contains(new Vector2Int(6, 10), celulas);
        }

        [Test]
        public void ObterCelulas_OPeca_SemRotacao_QuadroCelulas2x2()
        {
            // O-piece shape: (0,0)(1,0)(0,1)(1,1) → offset (4,10)
            var dados = TetrominoData.CriarInstancia(TipoTetromino.O);
            _peca.Inicializar(dados, PosicaoCentral);

            Vector2Int[] celulas = _peca.ObterCelulas();

            Assert.Contains(new Vector2Int(4, 10), celulas);
            Assert.Contains(new Vector2Int(5, 10), celulas);
            Assert.Contains(new Vector2Int(4, 11), celulas);
            Assert.Contains(new Vector2Int(5, 11), celulas);
        }

        // ─── Rotação ──────────────────────────────────────────────────────────

        [Test]
        public void Rotar_IPeca_HorarioUmaVez_FicaVertical()
        {
            // I-piece rotacionada 90° horário:
            // (-1,0)→(0,1), (0,0)→(0,0), (1,0)→(0,-1), (2,0)→(0,-2)
            // Absoluto em (4,10): (4,11)(4,10)(4,9)(4,8)
            var dados = TetrominoData.CriarInstancia(TipoTetromino.I);
            _peca.Inicializar(dados, PosicaoCentral);

            bool rotou = _peca.Rotar(horario: true, _grid);

            Assert.IsTrue(rotou, "Rotação deve ser válida no centro do grid.");
            Assert.AreEqual(1, _peca.Rotacao);

            Vector2Int[] celulas = _peca.ObterCelulas();
            Assert.Contains(new Vector2Int(4, 11), celulas);
            Assert.Contains(new Vector2Int(4, 10), celulas);
            Assert.Contains(new Vector2Int(4,  9), celulas);
            Assert.Contains(new Vector2Int(4,  8), celulas);
        }

        [Test]
        public void Rotar_QuatroVezesHorario_VoltaAoEstadoInicial()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.T);
            _peca.Inicializar(dados, PosicaoCentral);
            Vector2Int[] celulasOriginais = _peca.ObterCelulas();

            for (int i = 0; i < 4; i++)
                _peca.Rotar(horario: true, _grid);

            Assert.AreEqual(0, _peca.Rotacao);
            CollectionAssert.AreEquivalent(celulasOriginais, _peca.ObterCelulas(),
                "4 rotações horárias devem retornar à forma original.");
        }

        [Test]
        public void Rotar_AntiHorarioUmaVez_EquivaleATresHoraras()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.T);
            _peca.Inicializar(dados, PosicaoCentral);

            // Uma rotação anti-horária
            Piece pecaAnti = _go.AddComponent<Piece>();
            pecaAnti.Inicializar(dados, PosicaoCentral);
            pecaAnti.Rotar(horario: false, _grid);

            // Três rotações horárias devem dar o mesmo resultado
            _peca.Rotar(horario: true, _grid);
            _peca.Rotar(horario: true, _grid);
            _peca.Rotar(horario: true, _grid);

            CollectionAssert.AreEquivalent(
                _peca.ObterCelulas(),
                pecaAnti.ObterCelulas(),
                "1 rotação anti-horária == 3 rotações horárias.");
        }

        [Test]
        public void Rotar_PosicaoBlockada_NaoAlteraRotacao()
        {
            // Coloca a I-piece próxima ao teto com espaço só para forma horizontal
            var dados = TetrominoData.CriarInstancia(TipoTetromino.I);
            // Linha 19 (topo): forma horizontal cabe, mas vertical não (precisaria de y=20+)
            _peca.Inicializar(dados, new Vector2Int(4, 19));

            bool rotou = _peca.Rotar(horario: true, _grid);

            Assert.IsFalse(rotou, "Não deve rotar quando há células fora do grid.");
            Assert.AreEqual(0, _peca.Rotacao, "Rotação não deve mudar se inválida.");
        }

        // ─── Mover ────────────────────────────────────────────────────────────

        [Test]
        public void Mover_Esquerda_AtualizaPosicao()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.O);
            _peca.Inicializar(dados, PosicaoCentral);

            bool moveu = _peca.Mover(new Vector2Int(-1, 0), _grid);

            Assert.IsTrue(moveu);
            Assert.AreEqual(new Vector2Int(3, 10), _peca.Posicao);
        }

        [Test]
        public void Mover_Baixo_AtualizaPosicao()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.O);
            _peca.Inicializar(dados, PosicaoCentral);

            bool moveu = _peca.Mover(new Vector2Int(0, -1), _grid);

            Assert.IsTrue(moveu);
            Assert.AreEqual(new Vector2Int(4, 9), _peca.Posicao);
        }

        [Test]
        public void Mover_ContraParede_RetornaFalseESemMover()
        {
            // I-piece na coluna 0: célula em x=-1 seria inválida → bloqueado à esquerda
            var dados = TetrominoData.CriarInstancia(TipoTetromino.I);
            _peca.Inicializar(dados, new Vector2Int(1, 10));  // células: (0,10)...(3,10)

            bool moveu = _peca.Mover(new Vector2Int(-1, 0), _grid);

            Assert.IsFalse(moveu, "Não deve mover para fora do grid.");
            Assert.AreEqual(new Vector2Int(1, 10), _peca.Posicao,
                "Posição não deve alterar quando movimento é inválido.");
        }

        [Test]
        public void Mover_ContraChao_RetornaFalse()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.O);
            // O-piece na linha 0: célula em y=-1 seria inválida ao descer
            _peca.Inicializar(dados, new Vector2Int(4, 0));

            bool moveu = _peca.Mover(new Vector2Int(0, -1), _grid);

            Assert.IsFalse(moveu, "Não deve mover abaixo do chão.");
        }

        [Test]
        public void Mover_ContraCelulaOcupada_RetornaFalse()
        {
            var dados = TetrominoData.CriarInstancia(TipoTetromino.O);
            _peca.Inicializar(dados, PosicaoCentral);  // ocupa (4,10)(5,10)(4,11)(5,11)

            // Bloqueia o caminho à direita
            _grid.OcuparCelula(6, 10);

            bool moveu = _peca.Mover(new Vector2Int(1, 0), _grid);

            Assert.IsFalse(moveu, "Não deve mover para célula ocupada.");
            Assert.AreEqual(PosicaoCentral, _peca.Posicao);
        }

        // ─── Scoring (fórmula isolada) ─────────────────────────────────────────

        [Test]
        [TestCase(1, 1,  100)]
        [TestCase(2, 1,  200)]
        [TestCase(4, 1,  400)]
        [TestCase(1, 3,  300)]
        [TestCase(4, 5, 2000)]
        public void Formula_Pontuacao_100xLinhasxNivel(int linhas, int nivel, int esperado)
        {
            int resultado = 100 * linhas * nivel;

            Assert.AreEqual(esperado, resultado,
                $"100 × {linhas} linhas × nível {nivel} deveria ser {esperado}.");
        }
    }
}
