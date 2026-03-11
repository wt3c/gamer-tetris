using NUnit.Framework;
using TetrisMobile.Core;

namespace TetrisMobile.Tests
{
    /// <summary>
    /// Testes unitários para Grid (Edit Mode — sem dependência de MonoBehaviour).
    /// Cobre: limites, ocupação de células, limpeza de linhas e reinício.
    /// </summary>
    public class GridTests
    {
        private Grid _grid;

        [SetUp]
        public void Inicializar()
        {
            // Cria um grid limpo antes de cada teste
            _grid = new Grid();
        }

        // ─── Dimensões ─────────────────────────────────────────────────────────

        [Test]
        public void Grid_TodasCelulasComeçamLivres()
        {
            for (int x = 0; x < Grid.Largura; x++)
            for (int y = 0; y < Grid.Altura;  y++)
                Assert.IsTrue(_grid.PosicaoValida(x, y),
                    $"Célula ({x},{y}) deveria estar livre ao inicializar.");
        }

        // ─── PosicaoValida ─────────────────────────────────────────────────────

        [Test]
        public void PosicaoValida_CelulaCentral_RetornaTrue()
        {
            Assert.IsTrue(_grid.PosicaoValida(5, 10));
        }

        [Test]
        [TestCase(-1,  0)]
        [TestCase(10,  0)]
        [TestCase( 0, -1)]
        [TestCase( 0, 20)]
        public void PosicaoValida_ForaDosLimites_RetornaFalse(int x, int y)
        {
            Assert.IsFalse(_grid.PosicaoValida(x, y),
                $"Posição ({x},{y}) está fora do grid e deveria ser inválida.");
        }

        // ─── OcuparCelula ──────────────────────────────────────────────────────

        [Test]
        public void OcuparCelula_CelulaOcupada_NaoEhMaisValida()
        {
            _grid.OcuparCelula(3, 5);

            Assert.IsFalse(_grid.PosicaoValida(3, 5));
        }

        [Test]
        public void OcuparCelula_NaoAfetaCelulasVizinhas()
        {
            _grid.OcuparCelula(3, 5);

            // Vizinhos ortogonais devem permanecer livres
            Assert.IsTrue(_grid.PosicaoValida(2, 5));
            Assert.IsTrue(_grid.PosicaoValida(4, 5));
            Assert.IsTrue(_grid.PosicaoValida(3, 4));
            Assert.IsTrue(_grid.PosicaoValida(3, 6));
        }

        [Test]
        public void OcuparCelula_ForaDosLimites_LancaExcecao()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => _grid.OcuparCelula(-1, 0));
        }

        // ─── LimparLinhasCompletas ─────────────────────────────────────────────

        [Test]
        public void LimparLinhasCompletas_SemLinhasCompletas_RetornaZero()
        {
            // Apenas uma célula ocupada — linha incompleta
            _grid.OcuparCelula(0, 0);

            int limpas = _grid.LimparLinhasCompletas();

            Assert.AreEqual(0, limpas);
        }

        [Test]
        public void LimparLinhasCompletas_UmaLinhaCheia_RetornaUm()
        {
            PreencherLinha(0);

            int limpas = _grid.LimparLinhasCompletas();

            Assert.AreEqual(1, limpas);
        }

        [Test]
        public void LimparLinhasCompletas_DuasLinhasCheias_RetornaDois()
        {
            PreencherLinha(0);
            PreencherLinha(1);

            int limpas = _grid.LimparLinhasCompletas();

            Assert.AreEqual(2, limpas);
        }

        [Test]
        public void LimparLinhasCompletas_LinhaLimpa_CelulasFicamVazias()
        {
            PreencherLinha(0);

            _grid.LimparLinhasCompletas();

            // Toda a linha 0 deve estar vazia após a limpeza
            for (int x = 0; x < Grid.Largura; x++)
                Assert.IsTrue(_grid.PosicaoValida(x, 0),
                    $"Célula ({x},0) deveria estar vazia após limpeza.");
        }

        [Test]
        public void LimparLinhasCompletas_LinhaAcimaDesce()
        {
            // Linha 0 cheia → será limpa
            PreencherLinha(0);
            // Bloco isolado na linha 1
            _grid.OcuparCelula(0, 1);

            _grid.LimparLinhasCompletas();

            // O bloco que estava em (0,1) deve ter descido para (0,0)
            Assert.IsFalse(_grid.PosicaoValida(0, 0),
                "Bloco de (0,1) deveria ter descido para (0,0) após limpeza.");

            // (0,1) deve estar vazio agora
            Assert.IsTrue(_grid.PosicaoValida(0, 1),
                "(0,1) deveria estar vazio após deslocamento.");
        }

        [Test]
        public void LimparLinhasCompletas_LinhasNaoCheias_NaoSaoAfetadas()
        {
            // Linha 2 quase cheia (falta a coluna 9)
            for (int x = 0; x < Grid.Largura - 1; x++)
                _grid.OcuparCelula(x, 2);

            _grid.LimparLinhasCompletas();

            // As células que ocupamos ainda devem estar ocupadas
            Assert.IsFalse(_grid.PosicaoValida(0, 2));
            // A ausente ainda deve estar livre
            Assert.IsTrue(_grid.PosicaoValida(Grid.Largura - 1, 2));
        }

        // ─── Reiniciar ─────────────────────────────────────────────────────────

        [Test]
        public void Reiniciar_ApagaTodasAsCelulas()
        {
            // Ocupa várias células
            _grid.OcuparCelula(0, 0);
            _grid.OcuparCelula(5, 10);
            _grid.OcuparCelula(9, 19);

            _grid.Reiniciar();

            for (int x = 0; x < Grid.Largura; x++)
            for (int y = 0; y < Grid.Altura;  y++)
                Assert.IsTrue(_grid.PosicaoValida(x, y),
                    $"Célula ({x},{y}) deveria estar livre após Reiniciar().");
        }

        // ─── Helpers ───────────────────────────────────────────────────────────

        /// <summary>Preenche todas as células de uma linha horizontal.</summary>
        private void PreencherLinha(int y)
        {
            for (int x = 0; x < Grid.Largura; x++)
                _grid.OcuparCelula(x, y);
        }
    }
}
