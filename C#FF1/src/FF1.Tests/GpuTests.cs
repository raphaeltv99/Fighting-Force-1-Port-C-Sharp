using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

[NonParallelizable]
public class GpuTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
        Array.Clear(Gpu.Vram);
    }

    [Test]
    public void ExecutarLista_executa_pacote_de_preenchimento_GP0()
    {
        const uint ot = 0x80100000;
        Mem.W32(ot, (3u << 24) | 0x00FFFFFF);
        Mem.W32(ot + 4, 0x020000FF);
        Mem.W32(ot + 8, 16);
        Mem.W32(ot + 12, (2u << 16) | 16);

        Gpu.ExecutarLista(ot);

        Assert.That(Gpu.Vram[16], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[1024 + 31], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[2 * 1024 + 16], Is.EqualTo(0));
    }

    [Test]
    public void ExecutarGp0_atualiza_estado_dos_comandos_E1_a_E6()
    {
        Gpu.ExecutarGp0(new[]
        {
            0xE1000FEFu,
            0xE2000000u | (17u << 15) | (9u << 10) | (7u << 5) | 3u,
            0xE3000000u | (12u << 10) | 11u,
            0xE4000000u | (24u << 10) | 23u,
            0xE5000000u | (0x7FDu << 11) | 0x7FEu,
            0xE6000003u
        });

        Assert.That(Gpu.Texpage, Is.EqualTo(0x1EF));
        Assert.That(Gpu.ModoSemitransparencia, Is.EqualTo(3));
        Assert.That(Gpu.ProfundidadeTextura, Is.EqualTo(3));
        Assert.That(Gpu.Dither, Is.True);
        Assert.That(Gpu.DesenharNaAreaExibida, Is.True);
        Assert.That(Gpu.TexturaDesligada, Is.True);
        Assert.That(Gpu.JanelaMascaraX, Is.EqualTo(3));
        Assert.That(Gpu.JanelaMascaraY, Is.EqualTo(7));
        Assert.That(Gpu.JanelaDesvioX, Is.EqualTo(9));
        Assert.That(Gpu.JanelaDesvioY, Is.EqualTo(17));
        Assert.That((Gpu.AreaX1, Gpu.AreaY1, Gpu.AreaX2, Gpu.AreaY2), Is.EqualTo((11, 12, 23, 24)));
        Assert.That((Gpu.OffsetX, Gpu.OffsetY), Is.EqualTo((-2, -3)));
        Assert.That(Gpu.ForcarBitMascara, Is.True);
        Assert.That(Gpu.VerificarBitMascara, Is.True);
    }
}
