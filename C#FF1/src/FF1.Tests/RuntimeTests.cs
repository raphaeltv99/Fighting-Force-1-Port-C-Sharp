using FF1.Runtime;
using FF1.Psx.Hardware;
using NUnit.Framework;

namespace FF1.Tests;

// Testes da fase 4. Rodam em sequência porque Mem/Cpu/Despacho são estáticos.
[NonParallelizable]
public class MemTests
{
    [SetUp] public void Antes() => Mem.Zerar();

    [Test]
    public void Escreve_e_le_32_bits_little_endian()
    {
        Mem.W32(0x80010000, 0x11223344);
        Assert.That(Mem.U32(0x80010000), Is.EqualTo(0x11223344u));
        Assert.That(Mem.U8(0x80010000), Is.EqualTo(0x44));   // byte de baixo primeiro
        Assert.That(Mem.U8(0x80010003), Is.EqualTo(0x11));
        Assert.That(Mem.U16(0x80010002), Is.EqualTo(0x1122));
    }

    [Test]
    public void Leitura_com_sinal()
    {
        Mem.W16(0x80020000, 0xFFFF);
        Assert.That(Mem.S16(0x80020000), Is.EqualTo(-1));
        Assert.That(Mem.U16(0x80020000), Is.EqualTo(0xFFFF));
        Mem.W8(0x80020004, -2);
        Assert.That(Mem.S8(0x80020004), Is.EqualTo(-2));
        Mem.W32(0x80020008, -1);
        Assert.That(Mem.S32(0x80020008), Is.EqualTo(-1));
    }

    [Test]
    public void Espelhos_da_ram_sao_a_mesma_memoria()
    {
        Mem.W32(0x80001000, 0xCAFEBABE);
        Assert.That(Mem.U32(0x00001000), Is.EqualTo(0xCAFEBABEu));
        Assert.That(Mem.U32(0xA0001000), Is.EqualTo(0xCAFEBABEu));
        Assert.That(Mem.U32(0x80201000), Is.EqualTo(0xCAFEBABEu)); // espelho a cada 2 MB
    }

    [Test]
    public void Scratchpad_e_separado_da_ram()
    {
        Mem.W32(0x1F8003EC, 0x12345678);
        Assert.That(Mem.U32(0x1F8003EC), Is.EqualTo(0x12345678u));
        Assert.That(Mem.Scratch[0x3EC], Is.EqualTo(0x78));
        Assert.That(Mem.U32(0x800003EC), Is.EqualTo(0u));
    }

    [Test]
    public void Acesso_desalinhado_funciona()
    {
        Mem.W32(0x80030001, 0xA1B2C3D4);
        Assert.That(Mem.U32(0x80030001), Is.EqualTo(0xA1B2C3D4u));
        Assert.That(Mem.U8(0x80030001), Is.EqualTo(0xD4));
    }

    [Test]
    public void Hardware_chama_os_ganchos()
    {
        uint lidoEm = 0, escritoEm = 0, valorEscrito = 0;
        var lerAntigo = Mem.LerHardware;
        var escAntigo = Mem.EscreverHardware;
        try
        {
            Mem.LerHardware = (e, t) => { lidoEm = e; return 0x55; };
            Mem.EscreverHardware = (e, t, v) => { escritoEm = e; valorEscrito = v; };
            Assert.That(Mem.U32(0x1F801814), Is.EqualTo(0x55u));
            Mem.W32(0x1F801810, 0xE1000000);
            Assert.That(lidoEm, Is.EqualTo(0x1F801814u));
            Assert.That(escritoEm, Is.EqualTo(0x1F801810u));
            Assert.That(valorEscrito, Is.EqualTo(0xE1000000u));
        }
        finally
        {
            Mem.LerHardware = lerAntigo;
            Mem.EscreverHardware = escAntigo;
        }
    }

    [Test]
    public void Textos()
    {
        Mem.EscreverTexto(0x80040000, "HAWK.WAD");
        Assert.That(Mem.LerTexto(0x80040000), Is.EqualTo("HAWK.WAD"));
        Assert.That(Mem.U8(0x80040008), Is.EqualTo(0));
    }
}

[NonParallelizable]
public class QuadroTests
{
    [Test]
    public void Reserva_e_devolve_a_pilha()
    {
        Cpu.Reiniciar();
        uint antes = Cpu.R[Cpu.SP];
        using (var q = new Quadro(13))       // 13 arredonda para 16
        {
            Assert.That(q.Endereco, Is.EqualTo(antes - 16));
            Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(antes - 16));
            using (var q2 = new Quadro(8))
            {
                Assert.That(q2.Endereco, Is.EqualTo(antes - 24));
            }
            Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(antes - 16));
        }
        Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(antes));
    }
}

// Funções de teste para o Despacho (não são do jogo).
public static class FuncoesDeTeste
{
    [Ps1(0x80001000)] public static int Soma(int a, int b) => a + b;
    [Ps1(0x80001010)] public static void Escreve(uint end, short v) => Mem.W16(end, v);
    [Ps1(0x80001020)] public static short Negativo() => -5;
}

[NonParallelizable]
public class DespachoTests
{
    [SetUp]
    public void Antes()
    {
        Despacho.Limpar();
        Despacho.ChamarOriginal = null;
        Despacho.Registrar(typeof(FuncoesDeTeste).Assembly);
    }

    [Test]
    public void Chama_e_converte_argumentos()
    {
        Assert.That(Despacho.Chamar(0x80001000, 2, unchecked((uint)-5)), Is.EqualTo(unchecked((uint)-3)));
        Mem.Zerar();
        Despacho.Chamar(0x80001010, 0x80050000, 0xFFFF);
        Assert.That(Mem.S16(0x80050000), Is.EqualTo(-1));
        Assert.That(Despacho.Chamar(0x80001020), Is.EqualTo(0xFFFFFFFBu)); // short -5 estendido
    }

    [Test]
    public void Endereco_em_outro_segmento_e_normalizado()
    {
        Assert.That(Despacho.Tem(0x00001000), Is.True);
        Assert.That(Despacho.Tem(0xA0001000), Is.True);
    }

    [Test]
    public void Sem_versao_csharp_usa_o_original()
    {
        uint chamado = 0;
        Despacho.ChamarOriginal = (e, a) => { chamado = e; return 7; };
        Assert.That(Despacho.Chamar(0x80009999), Is.EqualTo(7u));
        Assert.That(chamado, Is.EqualTo(0x80009999u));
    }

    [Test]
    public void Desligar_faz_usar_o_original()
    {
        Despacho.ChamarOriginal = (e, a) => 99;
        Despacho.Desligar(0x80001000);
        Assert.That(Despacho.Chamar(0x80001000, 1, 1), Is.EqualTo(99u));
        Despacho.Ligar(0x80001000);
        Assert.That(Despacho.Chamar(0x80001000, 1, 1), Is.EqualTo(2u));
    }

    [Test]
    public void Sem_versao_e_sem_interpretador_da_erro()
    {
        Assert.Throws<InvalidOperationException>(() => Despacho.Chamar(0x80009999));
    }

    [Test]
    public void Registrar_duas_vezes_da_erro()
    {
        Assert.Throws<InvalidOperationException>(() => Despacho.Registrar(typeof(FuncoesDeTeste).Assembly));
    }
}

[NonParallelizable]
public class CarregadorExeTests
{
    // Caminho do GAME.EXE extraído na fase 1, relativo à pasta de saída dos testes.
    internal static string CaminhoGameExe()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "dados")))
            dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "Não achei a pasta C#FF1/dados. A fase 1 foi feita?");
        return Path.Combine(dir!.FullName, "dados", "iso", "GAME.EXE");
    }

    [Test]
    public void Carrega_o_GAME_EXE_nos_enderecos_certos()
    {
        Mem.Zerar();
        var info = CarregadorExe.Carregar(CaminhoGameExe());
        Assert.That(info.Pc0, Is.EqualTo(0x8006CD64u));
        Assert.That(info.EnderecoCarga, Is.EqualTo(0x80010000u));
        Assert.That(info.TamanhoCodigo, Is.EqualTo(0xB1000u));
        Assert.That(Mem.U32(0x8006CD64), Is.EqualTo(0x3C028009u));      // lui v0,0x8009 (início de start)
        Assert.That(Mem.LerTexto(0x8008D660), Is.EqualTo("VAMP.ACH"));
        Assert.That(Mem.LerTexto(0x80091724), Is.EqualTo("\\CHAR\\HAWK.WAD;1"));
        Assert.That(Mem.U32(0x8007A0CC), Is.EqualTo(0x80013A98u));      // tabela de ponteiros de função
    }
}

[NonParallelizable]
public class RoteadorTests
{
    [Test]
    public void Instalar_guarda_e_devolve_o_ultimo_valor_do_SPU()
    {
        var lerAnterior = Mem.LerHardware;
        var escreverAnterior = Mem.EscreverHardware;
        try
        {
            Roteador.Instalar();
            Mem.W16(0x1F801DAA, 0xC000);

            Assert.That(Mem.U16(0x1F801DAA), Is.EqualTo(0xC000));
        }
        finally
        {
            Mem.LerHardware = lerAnterior;
            Mem.EscreverHardware = escreverAnterior;
        }
    }
}
