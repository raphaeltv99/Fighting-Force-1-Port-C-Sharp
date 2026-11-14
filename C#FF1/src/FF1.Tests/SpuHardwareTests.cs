using FF1.Psx.Hardware;
using FF1.Runtime;

namespace FF1.Tests;

[NonParallelizable]
public class SpuHardwareTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
        Spu.Reiniciar();
        Dma4.Reiniciar();
        Roteador.Instalar();
    }

    [Test]
    public void FIFO_escreve_palavras_na_RAM_do_SPU()
    {
        Mem.W16(0x1F801DA6, 0x0200);
        for (int i = 0; i < 4; i++)
            Mem.W16(0x1F801DA8, (ushort)(0x1234 + i));

        Assert.That(Spu.Ram.Skip(0x1000).Take(8).ToArray(),
            Is.EqualTo(new byte[] { 0x34, 0x12, 0x35, 0x12, 0x36, 0x12, 0x37, 0x12 }));
    }

    [Test]
    public void DMA4_copia_RAM_para_o_SPU_e_limpa_o_bit_de_inicio()
    {
        const uint enderecoRam = 0x80100000;
        for (int i = 0; i < 16; i++)
            Mem.W8(enderecoRam + (uint)i, (uint)(0xA0 + i));

        Mem.W16(0x1F801DA6, 0x0400);
        Mem.W32(0x1F8010C0, enderecoRam);
        Mem.W32(0x1F8010C4, 0x00010004);
        Mem.W32(0x1F8010C8, 0x01000201);

        Assert.That(Spu.Ram.Skip(0x2000).Take(16).ToArray(),
            Is.EqualTo(Enumerable.Range(0xA0, 16).Select(valor => (byte)valor).ToArray()));
        Assert.That(Mem.U32(0x1F8010C8) & 0x01000000, Is.EqualTo(0u));
    }

    [Test]
    public void DMA4_copia_o_SPU_para_a_RAM()
    {
        const uint enderecoRam = 0x80100100;
        byte[] dados = Enumerable.Range(0x30, 16).Select(valor => (byte)valor).ToArray();
        Array.Copy(dados, 0, Spu.Ram, 0x3000, dados.Length);

        Mem.W16(0x1F801DA6, 0x0600);
        Mem.W32(0x1F8010C0, enderecoRam);
        Mem.W32(0x1F8010C4, 0x00010004);
        Mem.W32(0x1F8010C8, 0x01000200);

        Assert.That(Enumerable.Range(0, 16).Select(i => Mem.U8(enderecoRam + (uint)i)).ToArray(),
            Is.EqualTo(dados));
        Assert.That(Mem.U32(0x1F8010C8) & 0x01000000, Is.EqualTo(0u));
    }

    [Test]
    public void SPUSTAT_espelha_os_seis_bits_do_SPUCNT()
    {
        Mem.W16(0x1F801DAA, 0xC02D);

        Assert.That(Mem.U16(0x1F801DAA), Is.EqualTo(0xC02D));
        Assert.That(Mem.U16(0x1F801DAE), Is.EqualTo(0x002D));
    }
}
