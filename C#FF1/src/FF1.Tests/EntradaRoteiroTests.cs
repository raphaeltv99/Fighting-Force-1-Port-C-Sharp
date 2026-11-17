using FF1.Psx;

namespace FF1.Tests;

[NonParallelizable]
public class EntradaRoteiroTests
{
    [Test]
    public void Reprodutor_aplica_entradas_no_quadro_indicado()
    {
        string caminho = CaminhoTeste();
        try
        {
            File.WriteAllText(caminho,
                "# quadro botoes\n0 0000\n120 0008 <- START pressionado\n126 0000\n");
            Plataforma.Quadros = 0;
            using var janela = new JanelaComRoteiro(
                new JanelaNula { Roteiro = porta => porta == 0 ? (ushort)0xFFFF : (ushort)0x1234 },
                caminho, null);

            Assert.That(janela.LerBotoes(0), Is.Zero);
            Plataforma.Quadros = 119;
            Assert.That(janela.LerBotoes(0), Is.Zero);
            Plataforma.Quadros = 120;
            Assert.That(janela.LerBotoes(0), Is.EqualTo(0x0008));
            Plataforma.Quadros = 125;
            Assert.That(janela.LerBotoes(0), Is.EqualTo(0x0008));
            Plataforma.Quadros = 126;
            Assert.That(janela.LerBotoes(0), Is.Zero);
            Assert.That(janela.LerBotoes(1), Is.EqualTo(0x1234));
        }
        finally
        {
            File.Delete(caminho);
            Plataforma.Quadros = 0;
        }
    }

    [Test]
    public void Gravador_escreve_apenas_a_entrada_inicial_e_as_mudancas()
    {
        string caminho = CaminhoTeste();
        try
        {
            ushort botoes = 0;
            using (var janela = new JanelaComRoteiro(
                new JanelaNula { Roteiro = porta => porta == 0 ? botoes : (ushort)0xFFFF },
                null, caminho))
            {
                Plataforma.Quadros = 0;
                Assert.That(janela.LerBotoes(0), Is.Zero);
                Plataforma.Quadros = 1;
                Assert.That(janela.LerBotoes(0), Is.Zero);
                Plataforma.Quadros = 5;
                botoes = 0x0008;
                Assert.That(janela.LerBotoes(0), Is.EqualTo(0x0008));
                Plataforma.Quadros = 6;
                Assert.That(janela.LerBotoes(1), Is.EqualTo(0xFFFF));
                Plataforma.Quadros = 7;
                botoes = 0;
                Assert.That(janela.LerBotoes(0), Is.Zero);
                Assert.That(new FileInfo(caminho).Length, Is.GreaterThan(0));
            }

            Assert.That(File.ReadAllLines(caminho), Is.EqualTo(new[]
            {
                "0\t0000",
                "5\t0008",
                "7\t0000"
            }));
        }
        finally
        {
            File.Delete(caminho);
            Plataforma.Quadros = 0;
        }
    }

    [Test]
    public void Reprodutor_rejeita_roteiro_que_nao_comeca_no_quadro_zero()
    {
        string caminho = CaminhoTeste();
        try
        {
            File.WriteAllText(caminho, "1 0000\n");
            Assert.That(() => new ReprodutorRoteiro(caminho), Throws.TypeOf<FormatException>());
        }
        finally
        {
            File.Delete(caminho);
        }
    }

    [Test]
    public void Janela_com_roteiro_encaminha_alta_resolucao_e_renderizacao_moderna()
    {
        var baseModerna = new JanelaModernaTeste();
        using var janela = new JanelaComRoteiro(baseModerna, null, null);
        Assert.That(janela.RenderizacaoModernaAtiva, Is.True);
        janela.ApresentarQuadroAltaResolucao(Array.Empty<ushort>(), 0, 0, 0, 0, 0, 0, true);
        janela.ApresentarQuadroRenderizacaoModerna(Array.Empty<ushort>(), Array.Empty<ushort>(),
            0, 0, 0, 0, 0, 0, true, Array.Empty<TrianguloRenderizacaoModerna>());
        Assert.Multiple(() =>
        {
            Assert.That(baseModerna.Altas, Is.EqualTo(1));
            Assert.That(baseModerna.Modernas, Is.EqualTo(1));
        });
    }

    private static string CaminhoTeste() =>
        Path.Combine(TestContext.CurrentContext.TestDirectory, "roteiro-entrada-teste.txt");

    private sealed class JanelaModernaTeste : IJanela, IJanelaAltaResolucao, IJanelaRenderizacaoModerna
    {
        public int Altas { get; private set; }
        public int Modernas { get; private set; }
        public bool RenderizacaoModernaAtiva => true;
        public bool DeveFechar => false;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => false;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
        public void ApresentarQuadroAltaResolucao(ushort[] vram, int larguraVram, int alturaVram,
            int x, int y, int largura, int altura, bool exibicaoLigada) => Altas++;
        public void ApresentarQuadroRenderizacaoModerna(ushort[] vramNativa, ushort[] vramAlta,
            int larguraVramAlta, int alturaVramAlta, int x, int y, int largura, int altura,
            bool exibicaoLigada, IReadOnlyList<TrianguloRenderizacaoModerna> triangulos) => Modernas++;
    }
}
