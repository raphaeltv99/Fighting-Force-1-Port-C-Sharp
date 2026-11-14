using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Psx.Hardware;
using FF1.Runtime;

namespace FF1.Tests;

[NonParallelizable]
public class AudioTests
{
    [Test]
    public void ProduzirQuadro_mistura_uma_voz_e_envia_735_quadros_estereos()
    {
        IJanela janelaAnterior = Plataforma.Janela;
        var janela = new JanelaAudioCapturada();
        try
        {
            Mem.Zerar();
            Spu.Reiniciar();
            Roteador.Instalar();
            MusicaCd.Parar();
            Plataforma.Janela = janela;

            const uint voz = 0x1F801C00;
            Spu.Ram[0x802] = 0x77;
            Mem.W16(voz, 0x3FFF);
            Mem.W16(voz + 2, 0);
            Mem.W16(voz + 4, 0x1000);
            Mem.W16(voz + 6, 0x0100);
            Mem.W16(voz + 8, 0x00FF);
            Mem.W16(voz + 0x0A, 0);
            Mem.W16(0x1F801D80, 0x3FFF);
            Mem.W16(0x1F801D82, 0x3FFF);
            Mem.W16(0x1F801D88, 1);

            Audio.ProduzirQuadro();

            Assert.That(janela.Quadros, Is.EqualTo(735));
            Assert.That(janela.Amostras, Has.Length.EqualTo(1470));
            Assert.That(janela.Amostras[0], Is.GreaterThan(0));
            Assert.That(janela.Amostras[1], Is.Zero);
        }
        finally
        {
            Plataforma.Janela = janelaAnterior;
            MusicaCd.Parar();
        }
    }

    private sealed class JanelaAudioCapturada : IJanela
    {
        public short[] Amostras { get; private set; } = Array.Empty<short>();
        public int Quadros { get; private set; }

        public bool DeveFechar => false;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => false;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura,
                                     bool cor24Bits, bool exibicaoLigada) { }
        public ushort LerBotoes(int porta) => 0;

        public void EnviarAudio(short[] amostras, int quadros)
        {
            Amostras = amostras.ToArray();
            Quadros = quadros;
        }
    }
}
