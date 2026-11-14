using FF1.Psx;
using FF1.Psx.Hardware;
using FF1.Psx.Spu;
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
        uint evento = PsyQ.OpenEvent(0xF0000009, 0x20, 0x2000, 0);
        PsyQ.EnableEvent(evento);
        Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(0));

        for (int i = 0; i < 16; i++)
            Mem.W8(enderecoRam + (uint)i, (uint)(0xA0 + i));

        Mem.W16(0x1F801DA6, 0x0400);
        Mem.W32(0x1F8010C0, enderecoRam);
        Mem.W32(0x1F8010C4, 0x00010004);
        Mem.W32(0x1F8010C8, 0x01000201);

        Assert.That(Spu.Ram.Skip(0x2000).Take(16).ToArray(),
            Is.EqualTo(Enumerable.Range(0xA0, 16).Select(valor => (byte)valor).ToArray()));
        Assert.That(Mem.U32(0x1F8010C8) & 0x01000000, Is.EqualTo(0u));
        Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(1));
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

    [Test]
    public void ADPCM_decodifica_nibbles_e_avanca_com_pitch_fracionario()
    {
        EscreverBloco(0x1000, 0, 0x21, 0x43);
        Spu.Ram[0x1004] = 0x65;
        Voz voz = Spu.Vozes[0];
        voz.Iniciar(0x1000, 0x1800);

        Assert.That(voz.ProximaAmostra(), Is.EqualTo(1));
        Assert.That(voz.ProximaAmostra(), Is.EqualTo(2));
        Assert.That(voz.ProximaAmostra(), Is.EqualTo(4));
        Assert.That(voz.ProximaAmostra(), Is.EqualTo(5));
    }

    [Test]
    public void ADPCM_filtro_zero_e_deslocamento_doze_produzem_os_nibbles()
    {
        EscreverBloco(0x1000, 0, 0x21, 0x03);
        Voz voz = Spu.Vozes[0];
        voz.Iniciar(0x1000, 0x1000);

        Assert.That(new[] { voz.ProximaAmostra(), voz.ProximaAmostra(), voz.ProximaAmostra() },
            Is.EqualTo(new short[] { 1, 2, 3 }));
    }

    [Test]
    public void Fim_de_bloco_sem_repeticao_marca_ENDX_e_para_a_voz()
    {
        EscreverBloco(0x2000, 0x01, 0, 0);
        Voz voz = Spu.Vozes[3];
        voz.Iniciar(0x2000, 0x1000);

        for (int i = 0; i < 28; i++)
            voz.ProximaAmostra();

        Assert.That(voz.Parada, Is.True);
        Assert.That(voz.NivelAdsr, Is.Zero);
        Assert.That(Mem.U16(0x1F801D9C), Is.EqualTo(1 << 3));
    }

    [Test]
    public void KON_inicia_o_ataque_e_KOFF_libera_o_envelope()
    {
        const uint baseVoz = 0x1F801C00;
        Mem.W16(baseVoz + 0x04, 0x1000);
        Mem.W16(baseVoz + 0x06, 0x0100);
        Mem.W16(baseVoz + 0x08, 0x00FF);
        Mem.W16(baseVoz + 0x0A, 0);
        Mem.W16(0x1F801D88, 1);

        Voz voz = Spu.Vozes[0];
        Assert.That(voz.EnderecoAtual, Is.EqualTo(0x800u));
        for (int i = 0; i < 3; i++)
            voz.ProximaAmostra();
        Assert.That(voz.NivelAdsr, Is.EqualTo(0x7FFF));
        Assert.That(Mem.U16(0x1F801E00), Is.EqualTo(0x7FFF));

        Mem.W16(0x1F801D8C, 1);
        voz.ProximaAmostra();
        Assert.That(voz.NivelAdsr, Is.EqualTo(0x3FFF));
        voz.ProximaAmostra();
        Assert.That(voz.NivelAdsr, Is.Zero);
        Assert.That(voz.Parada, Is.True);
    }

    [Test]
    [Timeout(5000)]
    public void SpuInit_original_nao_faz_leituras_de_hardware_nao_tratadas()
    {
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Despacho.Limpar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());

        TextWriter consoleAnterior = Console.Out;
        bool noConsoleAnterior = Log.NoConsole;
        using var saida = new StringWriter();
        try
        {
            Log.NoConsole = true;
            Console.SetOut(saida);
            Mips.Chamar(0x8007676C);
        }
        finally
        {
            Console.SetOut(consoleAnterior);
            Log.NoConsole = noConsoleAnterior;
        }

        Assert.That(saida.ToString(), Does.Not.Contain("Leitura de hardware não tratada"));
    }

    [Test]
    [Timeout(5000)]
    public void Ponte_SpuInit_executa_a_rotina_original()
    {
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Despacho.Limpar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());

        Func<uint, uint[], uint> chamarOriginalAnterior = Despacho.ChamarOriginal;
        try
        {
            Mips.Instalar();
            Assert.DoesNotThrow(() => PsyQ.SpuInit());
        }
        finally
        {
            Despacho.ChamarOriginal = chamarOriginalAnterior;
        }
    }

    private static void EscreverBloco(uint endereco, byte bandeiras, byte amostras0, byte amostras1)
    {
        Spu.Ram[(int)endereco] = 0x0C;
        Spu.Ram[(int)endereco + 1] = bandeiras;
        Spu.Ram[(int)endereco + 2] = amostras0;
        Spu.Ram[(int)endereco + 3] = amostras1;
    }
}
