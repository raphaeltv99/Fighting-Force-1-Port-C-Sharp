using FF1.Psx;
using FF1.Psx.Hardware;
using FF1.Psx.Spu;
using FF1.Runtime;
using FF1.Game;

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

    [TearDown]
    public void Depois()
    {
        Despacho.Limpar();
        PsyQ.ReiniciarEventos();
    }

    // No jogo, as rotinas Spu* originais rodam com o HLE PsyQ interceptando ResetCallback,
    // OpenEvent, TestEvent etc. A referência MIPS precisa das mesmas condições.
    private static void PrepararDespachoComoNoJogo()
    {
        Despacho.Limpar();
        Despacho.Registrar(typeof(PsyQ).Assembly);
        PsyQ.ReiniciarEventos();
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
    public void SpuInit_HLE_nao_depende_do_interpretador()
    {
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Despacho.Limpar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());

        Func<uint, uint[], uint> chamarOriginalAnterior = Despacho.ChamarOriginal;
        try
        {
            Despacho.DesativarOriginal();
            Assert.DoesNotThrow(() => PsyQ.SpuInit());
        }
        finally
        {
            Despacho.ChamarOriginal = chamarOriginalAnterior;
        }
    }

    [Test]
    [Timeout(5000)]
    public void SpuInit_HLE_reproduz_globais_registradores_e_Ram_do_original()
    {
        Cpu.Reiniciar();
        Gte.Reiniciar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mips.Chamar(0x8007676C);
        byte[] esperado = CapturarEstadoInicialSpu();

        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Dma4.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        PsyQ.ReiniciarEventos();
        PsyQ.SpuInit();
        byte[] atual = CapturarEstadoInicialSpu();

        var diferencas = Enumerable.Range(0, esperado.Length)
            .Where(i => esperado[i] != atual[i])
            .Take(64)
            .Select(i => i < 0x1E0000
                ? $"0x{0x80000000u + (uint)i:X8}: {esperado[i]:X2} != {atual[i]:X2}"
                : $"estado+0x{i:X}: {esperado[i]:X2} != {atual[i]:X2}");

        Assert.That(atual, Is.EqualTo(esperado), string.Join(Environment.NewLine, diferencas));
    }

    [Test]
    [Timeout(5000)]
    public void Inicializacao_de_audio_do_jogo_com_HLE_reproduz_Ram_do_original()
    {
        byte[] esperado = ExecutarInicializacaoDeAudio(false);
        byte[] atual = ExecutarInicializacaoDeAudio(true);
        var diferencas = Enumerable.Range(0, esperado.Length)
            .Where(i => esperado[i] != atual[i])
            .Take(32)
            .Select(i => $"0x{0x80000000u + (uint)i:X8}: {esperado[i]:X2} != {atual[i]:X2}");

        Assert.That(atual, Is.EqualTo(esperado), string.Join(Environment.NewLine, diferencas));
    }

    private static byte[] ExecutarInicializacaoDeAudio(bool hle)
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Spu.Reiniciar();
        Dma4.Reiniciar();
        PrepararDespachoComoNoJogo();
        Roteador.Instalar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Cpu.R[Cpu.SP] = 0x801FFFF0;

        if (hle)
            Jogo.FUN_80056bc8();
        else
            Mips.Chamar(0x80056BC8);

        return Mem.Ram.Take(0x1E0000).ToArray();
    }

    [TestCase(0)]
    [TestCase(2)]
    public void SpuInitMalloc_HLE_reproduz_original(int quantidade)
    {
        const uint tabela = 0x80100000;
        Cpu.Reiniciar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(0x8008CFB8, 3);
        uint retornoOriginal = Mips.Chamar(0x800774D0, unchecked((uint)quantidade), tabela);
        byte[] tabelaOriginal = Enumerable.Range(0, 24).Select(i => Mem.U8(tabela + (uint)i)).ToArray();
        uint[] globaisOriginais = { Mem.U32(0x8008CFEC), Mem.U32(0x8008CFF0), Mem.U32(0x8008CFF4) };

        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(0x8008CFB8, 3);
        int retornoHle = PsyQ.SpuInitMalloc(quantidade, tabela);
        byte[] tabelaHle = Enumerable.Range(0, 24).Select(i => Mem.U8(tabela + (uint)i)).ToArray();
        uint[] globaisHle = { Mem.U32(0x8008CFEC), Mem.U32(0x8008CFF0), Mem.U32(0x8008CFF4) };

        Assert.Multiple(() =>
        {
            Assert.That(unchecked((uint)retornoHle), Is.EqualTo(retornoOriginal));
            Assert.That(tabelaHle, Is.EqualTo(tabelaOriginal));
            Assert.That(globaisHle, Is.EqualTo(globaisOriginais));
        });
    }

    [Test]
    public void SpuSetCommonAttr_HLE_reproduz_original_nos_campos_usados_pelo_jogo()
    {
        const uint atributo = 0x80100000;
        byte[] esperado = ExecutarCommonAttr(false, atributo);
        byte[] atual = ExecutarCommonAttr(true, atributo);
        Assert.That(atual, Is.EqualTo(esperado));
    }

    private static byte[] ExecutarCommonAttr(bool hle, uint atributo)
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Roteador.Instalar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(atributo, 0x2C3);
        Mem.W16(atributo + 4, 0x3FFF);
        Mem.W16(atributo + 6, 0x3FFF);
        Mem.W16(atributo + 0x10, 0x2345);
        Mem.W16(atributo + 0x12, 0x3456);
        Mem.W32(atributo + 0x18, 1);
        if (hle)
            PsyQ.SpuSetCommonAttr(atributo);
        else
            Mips.Chamar(0x80078E98, atributo);

        uint spu = Mem.U32(0x8008CF90);
        uint[] enderecos = { 0x180, 0x182, 0x1AA, 0x1B0, 0x1B2, 0x1B4, 0x1B6 };
        return enderecos.SelectMany(offset =>
        {
            ushort valor = Mem.U16(spu + offset);
            return new[] { (byte)valor, (byte)(valor >> 8) };
        }).ToArray();
    }

    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void SpuSetTransferMode_HLE_reproduz_original(int modo)
    {
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(0x8008CFAC, 0xAAAAAAAA);
        Mem.W32(0x8008CB2C, 0xBBBBBBBB);
        Mips.Chamar(0x80078DBC, unchecked((uint)modo));
        uint[] esperado = { Mem.U32(0x8008CFAC), Mem.U32(0x8008CB2C) };

        Mem.W32(0x8008CFAC, 0xAAAAAAAA);
        Mem.W32(0x8008CB2C, 0xBBBBBBBB);
        PsyQ.SpuSetTransferMode(modo);
        uint[] atual = { Mem.U32(0x8008CFAC), Mem.U32(0x8008CB2C) };

        Assert.That(atual, Is.EqualTo(esperado));
    }

    [Test]
    public void SpuSetVoiceAttr_HLE_reproduz_configuracao_inicial_do_jogo()
    {
        byte[] esperado = ExecutarVoiceAttr(false);
        byte[] atual = ExecutarVoiceAttr(true);
        Assert.That(atual, Is.EqualTo(esperado));
    }

    private static byte[] ExecutarVoiceAttr(bool hle)
    {
        const uint atributo = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Roteador.Instalar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(atributo, 0xFFFFFF);
        Mem.W32(atributo + 4, 0xFF1F);
        Mem.W16(atributo + 8, 0x3FFF);
        Mem.W16(atributo + 0x0A, 0x3FFF);
        Mem.W16(atributo + 0x0C, 0);
        Mem.W16(atributo + 0x0E, 0);
        Mem.W16(atributo + 0x14, 0x1000);
        Mem.W32(atributo + 0x24, 1);
        Mem.W32(atributo + 0x28, 1);
        Mem.W32(atributo + 0x2C, 3);
        if (hle)
            PsyQ.SpuSetVoiceAttr(atributo);
        else
            Mips.Chamar(0x8007922C, atributo);

        uint spu = Mem.U32(0x8008CF90);
        var estado = new List<byte>();
        for (uint endereco = spu; endereco < spu + 0x180; endereco++)
            estado.Add(Mem.U8(endereco));
        for (uint endereco = 0x8008CB58; endereco < 0x8008CB88; endereco++)
            estado.Add(Mem.U8(endereco));
        return estado.ToArray();
    }

    [TestCase(0, 0x000001u)]
    [TestCase(1, 0x800001u)]
    public void SpuSetKey_HLE_reproduz_original(int operacao, uint vozes)
    {
        byte[] esperado = ExecutarSetKey(false, operacao, vozes);
        byte[] atual = ExecutarSetKey(true, operacao, vozes);
        Assert.That(atual, Is.EqualTo(esperado));
    }

    private static byte[] ExecutarSetKey(bool hle, int operacao, uint vozes)
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Roteador.Instalar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(0x8008CB28, 0x0055AA55);
        if (hle)
            PsyQ.SpuSetKey(operacao, vozes);
        else
            Mips.Chamar(0x80078AD0, unchecked((uint)operacao), vozes);

        uint spu = Mem.U32(0x8008CF90);
        var estado = new List<byte>();
        foreach (uint endereco in new[] { spu + 0x188, spu + 0x18A, spu + 0x18C, spu + 0x18E })
        {
            ushort valor = Mem.U16(endereco);
            estado.Add((byte)valor);
            estado.Add((byte)(valor >> 8));
        }
        estado.AddRange(BitConverter.GetBytes(Mem.U32(0x8008CB28)));
        return estado.ToArray();
    }

    [Test]
    public void Reverb_HLE_reproduz_sequencia_usada_pelo_jogo()
    {
        byte[] esperado = ExecutarReverb(false);
        byte[] atual = ExecutarReverb(true);
        Assert.That(atual, Is.EqualTo(esperado));
    }

    private static byte[] ExecutarReverb(bool hle)
    {
        const uint atributo = 0x80100100;
        const uint tabela = 0x80100200;
        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Roteador.Instalar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(0x8008CFB8, 3);
        if (hle)
            PsyQ.SpuInitMalloc(2, tabela);
        else
            Mips.Chamar(0x800774D0, 2, tabela);

        Mem.W32(atributo, 0x19);
        Mem.W32(atributo + 4, 3);
        Mem.W32(atributo + 0x0C, 0x20);
        Mem.W32(atributo + 0x10, 0x30);
        if (hle)
            PsyQ.SpuSetReverbModeParam(atributo);
        else
            Mips.Chamar(0x80077CC8, atributo);

        Mem.W32(atributo, 6);
        Mem.W16(atributo + 8, 0x1111);
        Mem.W16(atributo + 10, 0x2222);
        if (hle)
        {
            PsyQ.SpuSetReverbModeParam(atributo);
            PsyQ.SpuReserveReverbWorkArea(1);
            PsyQ.SpuSetReverb(1);
            PsyQ.SpuSetReverbVoice(1, 0xFFFFFF);
        }
        else
        {
            Mips.Chamar(0x80077CC8, atributo);
            Mips.Chamar(0x800786A8, 1);
            Mips.Chamar(0x80077AEC, 1);
            Mips.Chamar(0x800786F8, 1, 0xFFFFFF);
        }

        var estado = new List<byte>();
        for (uint endereco = 0x8008CB30; endereco < 0x8008CB50; endereco++)
            estado.Add(Mem.U8(endereco));
        uint spu = Mem.U32(0x8008CF90);
        for (uint endereco = spu + 0x184; endereco < spu + 0x188; endereco++)
            estado.Add(Mem.U8(endereco));
        for (uint endereco = spu + 0x198; endereco < spu + 0x1A4; endereco++)
            estado.Add(Mem.U8(endereco));
        for (uint endereco = spu + 0x1C0; endereco < spu + 0x200; endereco++)
            estado.Add(Mem.U8(endereco));
        return estado.ToArray();
    }

    [TestCase(1u)]
    [TestCase(0x2345u)]
    public void SpuMalloc_HLE_reproduz_primeira_alocacao_do_original(uint tamanho)
    {
        (uint retorno, byte[] tabela, uint usadas) esperado = ExecutarMalloc(false, tamanho);
        (uint retorno, byte[] tabela, uint usadas) atual = ExecutarMalloc(true, tamanho);
        Assert.Multiple(() =>
        {
            Assert.That(atual.retorno, Is.EqualTo(esperado.retorno));
            Assert.That(atual.tabela, Is.EqualTo(esperado.tabela));
            Assert.That(atual.usadas, Is.EqualTo(esperado.usadas));
        });
    }

    private static (uint retorno, byte[] tabela, uint usadas) ExecutarMalloc(bool hle, uint tamanho)
    {
        const uint tabela = 0x80100200;
        Mem.Zerar();
        Cpu.Reiniciar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(0x8008CFB8, 3);
        Mem.W32(0x8008CFC0, 7);
        if (hle)
            PsyQ.SpuInitMalloc(2, tabela);
        else
            Mips.Chamar(0x800774D0, 2, tabela);
        uint retorno = hle ? PsyQ.SpuMalloc(tamanho) : Mips.Chamar(0x80077524, tamanho);
        byte[] conteudo = Enumerable.Range(0, 16).Select(i => Mem.U8(tabela + (uint)i)).ToArray();
        return (retorno, conteudo, Mem.U32(0x8008CFF0));
    }

    [Test]
    public void SpuSetKeyOnWithAttr_HLE_reproduz_original()
    {
        byte[] esperado = ExecutarKeyOnWithAttr(false);
        byte[] atual = ExecutarKeyOnWithAttr(true);
        Assert.That(atual, Is.EqualTo(esperado));
    }

    private static byte[] ExecutarKeyOnWithAttr(bool hle)
    {
        const uint atributo = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Roteador.Instalar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(atributo, 1);
        Mem.W32(atributo + 4, 0xFF1F);
        Mem.W16(atributo + 8, 0x1234);
        Mem.W16(atributo + 0x0A, 0x2345);
        Mem.W16(atributo + 0x14, 0x1000);
        Mem.W32(atributo + 0x24, 1);
        Mem.W32(atributo + 0x28, 1);
        Mem.W32(atributo + 0x2C, 3);
        if (hle)
            PsyQ.SpuSetKeyOnWithAttr(atributo);
        else
            Mips.Chamar(0x80078CD4, atributo);

        uint spu = Mem.U32(0x8008CF90);
        var estado = new List<byte>();
        for (uint endereco = spu; endereco < spu + 0x10; endereco++)
            estado.Add(Mem.U8(endereco));
        for (uint endereco = spu + 0x188; endereco < spu + 0x18C; endereco++)
            estado.Add(Mem.U8(endereco));
        estado.AddRange(BitConverter.GetBytes(Mem.U32(0x8008CB28)));
        return estado.ToArray();
    }

    [TestCase(1)]
    [TestCase(0)]
    [Timeout(5000)]
    public void Transferencias_Spu_HLE_reproduzem_original(int modo)
    {
        (int endereco, uint escritos, int completo, byte[] ram) esperado = ExecutarTransferencia(false, modo);
        (int endereco, uint escritos, int completo, byte[] ram) atual = ExecutarTransferencia(true, modo);
        Assert.Multiple(() =>
        {
            Assert.That(atual.endereco, Is.EqualTo(esperado.endereco));
            Assert.That(atual.escritos, Is.EqualTo(esperado.escritos));
            Assert.That(atual.completo, Is.EqualTo(esperado.completo));
            Assert.That(atual.ram, Is.EqualTo(esperado.ram), string.Join(Environment.NewLine,
                Enumerable.Range(0, esperado.ram.Length)
                    .Where(i => esperado.ram[i] != atual.ram[i])
                    .Take(32)
                    .Select(i => i < 32
                        ? $"spu+0x{0x1238 + i:X}: {esperado.ram[i]:X2} != {atual.ram[i]:X2}"
                        : i < 32 + 0x1E0000
                            ? $"0x{0x80000000u + (uint)(i - 32):X8}: {esperado.ram[i]:X2} != {atual.ram[i]:X2}"
                            : $"0x{0x1F801D80u + (uint)(i - 32 - 0x1E0000):X8}: {esperado.ram[i]:X2} != {atual.ram[i]:X2}")));
        });
    }

    private static (int endereco, uint escritos, int completo, byte[] ram) ExecutarTransferencia(bool hle, int modo)
    {
        const uint origem = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        Spu.Reiniciar();
        Roteador.Instalar();
        PrepararDespachoComoNoJogo();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Cpu.R[Cpu.SP] = 0x801FFFF0;
        for (uint i = 0; i < 32; i++)
            Mem.W8(origem + i, (byte)(0x40 + i));

        int endereco;
        uint escritos;
        int completo;
        if (hle)
        {
            PsyQ.SpuInit();
            PsyQ.SpuSetTransferMode(modo);
            endereco = PsyQ.SpuSetTransferStartAddr(0x1234);
            escritos = PsyQ.SpuWrite(origem, 32);
            completo = PsyQ.SpuIsTransferCompleted(1);
        }
        else
        {
            Mips.Chamar(0x8007676C);
            Mips.Chamar(0x80078DBC, unchecked((uint)modo));
            endereco = unchecked((int)Mips.Chamar(0x80078D68, 0x1234));
            escritos = Mips.Chamar(0x80078D08, origem, 32);
            completo = unchecked((int)Mips.Chamar(0x80078DF0, 1));
        }
        // RAM do SPU transferida e RAM principal (globais Spu*, eventos), sem a pilha.
        var registros = new List<byte>();
        for (uint registro = 0x1F801D80; registro <= 0x1F801DB8; registro += 2)
            registros.AddRange(BitConverter.GetBytes(Mem.U16(registro)));
        byte[] ram = Spu.Ram.Skip(0x1238).Take(32).Concat(Mem.Ram.Take(0x1E0000)).Concat(registros).ToArray();
        return (endereco, escritos, completo, ram);
    }

    private static byte[] CapturarEstadoInicialSpu()
    {
        var estado = new List<byte>(0x1E0000 + 0x200);
        estado.AddRange(Mem.Ram.Take(0x1E0000));
        for (uint endereco = 0x1F801C00; endereco <= 0x1F801DB8; endereco += 2)
        {
            ushort valor = Mem.U16(endereco);
            estado.Add((byte)valor);
            estado.Add((byte)(valor >> 8));
        }
        estado.AddRange(Spu.Ram.Skip(0x1000).Take(0x10));

        return estado.ToArray();
    }

    private static void EscreverBloco(uint endereco, byte bandeiras, byte amostras0, byte amostras1)
    {
        Spu.Ram[(int)endereco] = 0x0C;
        Spu.Ram[(int)endereco + 1] = bandeiras;
        Spu.Ram[(int)endereco + 2] = amostras0;
        Spu.Ram[(int)endereco + 3] = amostras1;
    }
}
