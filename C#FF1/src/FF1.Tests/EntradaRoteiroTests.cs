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

    private static string CaminhoTeste() =>
        Path.Combine(TestContext.CurrentContext.TestDirectory, "roteiro-entrada-teste.txt");
}
