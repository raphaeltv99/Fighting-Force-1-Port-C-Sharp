using FF1.App;
using FF1.Game;
using FF1.Psx;
using FF1.Runtime;

namespace FF1.Tests;

[NonParallelizable]
public class NativeBootTests
{
    [Test]
    public void Startup_nativo_reproduz_BSS_e_registradores_do_startup_MIPS()
    {
        const uint inicioBss = 0x80093F40;
        const uint fimBss = 0x800C0D68;
        Mem.Zerar();
        Cpu.Reiniciar();
        Mem.W8(inicioBss - 1, 0xA5);
        Mem.Preencher(inicioBss, 0x5A, checked((int)(fimBss - inicioBss)));
        Mem.W8(fimBss, 0xA6);

        Boot.InicializarStartupNativo();

        Assert.Multiple(() =>
        {
            Assert.That(Mem.U8(inicioBss - 1), Is.EqualTo(0xA5));
            Assert.That(Mem.U8(inicioBss), Is.Zero);
            Assert.That(Mem.U8(fimBss - 1), Is.Zero);
            Assert.That(Mem.U8(fimBss), Is.EqualTo(0xA6));
            Assert.That(Mem.U32(0x80093FB0), Is.EqualTo(Mips.Sentinela));
            Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(0x80200000));
            Assert.That(Cpu.R[Cpu.GP], Is.EqualTo(0x8008D48C));
            Assert.That(Cpu.R[Cpu.FP], Is.EqualTo(0x80200000));
            Assert.That(Cpu.R[Cpu.RA], Is.EqualTo(Mips.Sentinela));
            Assert.That(Cpu.Pc, Is.EqualTo(0x80015C6C));
        });
    }

    [Test]
    public void Duas_partidas_seguidas_no_mesmo_processo_rodam()
    {
        // O launcher chama Boot.Rodar a cada JOGAR; a segunda parava com "endereço registrado duas vezes".
        string dados = Path.GetDirectoryName(Path.GetDirectoryName(CarregadorExeTests.CaminhoGameExe()))!;
        string[] args = { "--sem-launcher", "--sem-janela", "--dados", dados, "--quadros", "120" };
        try
        {
            for (int partida = 1; partida <= 2; partida++)
            {
                int codigo = Boot.Rodar(Opcoes.Ler(args));
                Assert.That(codigo, Is.Zero, $"partida {partida}: {Boot.UltimoErro}");
                Assert.That(Plataforma.Quadros, Is.EqualTo(120), $"partida {partida}");
            }
        }
        finally
        {
            Despacho.Limpar();
        }
    }

    [Test]
    public void Despacho_nativo_recusa_endereco_sem_CSharp()
    {
        var anterior = Despacho.ChamarOriginal;
        try
        {
            Despacho.Limpar();
            Despacho.DesativarOriginal();

            var erro = Assert.Throws<InvalidOperationException>(() => Despacho.Chamar(0x0007676C));
            Assert.That(erro!.Message, Does.Contain("0x8007676C"));
            Assert.That(erro.Message, Does.Contain("interpretador MIPS não está ativo"));
        }
        finally
        {
            Despacho.ChamarOriginal = anterior;
            Despacho.Limpar();
        }
    }

    [Test]
    public void Callback_VSync_interna_retorna_zero_pelo_despacho_nativo()
    {
        var anterior = Despacho.ChamarOriginal;
        try
        {
            Mem.Zerar();
            Cpu.Reiniciar();
            CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
            uint retornoMips = Mips.Chamar(0x8006467C);

            Despacho.Limpar();
            Despacho.DesativarOriginal();
            Despacho.Registrar(typeof(Jogo).Assembly);

            Assert.Multiple(() =>
            {
                Assert.That(retornoMips, Is.Zero);
                Assert.That(Despacho.Tem(0x8006467C), Is.True);
                Assert.That(Despacho.Chamar(0x8006467C), Is.EqualTo(retornoMips));
            });
        }
        finally
        {
            Despacho.ChamarOriginal = anterior;
            Despacho.Limpar();
        }
    }

    [TestCase((short)-1)]
    [TestCase((short)0)]
    [TestCase((short)1)]
    [TestCase((short)2)]
    public void Entrada_interna_8002CDE0_reproduz_MIPS(short contador)
    {
        const uint estrutura = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        PrepararEntrada(estrutura, contador);
        uint retornoMips = Mips.Chamar(0x8002CDE0, estrutura);
        byte[] esperado = Enumerable.Range(0, 0x20).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Mem.Preencher(estrutura, 0, 0x20);
        PrepararEntrada(estrutura, contador);
        uint retornoCSharp = Jogo.LAB_8002cde0(estrutura);
        byte[] atual = Enumerable.Range(0, 0x20).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(retornoCSharp, Is.EqualTo(retornoMips));
            Assert.That(atual, Is.EqualTo(esperado));
        });
    }

    private static void PrepararEntrada(uint estrutura, short contador)
    {
        Mem.W16(estrutura + 6, unchecked((ushort)-7));
        Mem.W16(estrutura + 0x0E, 11);
        Mem.W16(estrutura + 0x16, unchecked((ushort)contador));
        Mem.W16(estrutura + 0x1A, unchecked((ushort)-13));
        Mem.W16(estrutura + 0x1C, 17);
    }

    [TestCase((short)-256, (short)62)]
    [TestCase((short)-255, (short)63)]
    [TestCase((short)20, (short)-1)]
    public void Entrada_interna_8002BEC0_reproduz_MIPS(short velocidadeY, short contador)
    {
        const uint estrutura = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        PrepararEntradaMovimento(estrutura, velocidadeY, contador);
        uint retornoMips = Mips.Chamar(0x8002BEC0, estrutura);
        byte[] esperado = Enumerable.Range(0, 0x24).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Mem.Preencher(estrutura, 0, 0x24);
        PrepararEntradaMovimento(estrutura, velocidadeY, contador);
        uint retornoCSharp = Jogo.LAB_8002bec0(estrutura);
        byte[] atual = Enumerable.Range(0, 0x24).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(retornoCSharp, Is.EqualTo(retornoMips));
            Assert.That(atual, Is.EqualTo(esperado));
        });
    }

    private static void PrepararEntradaMovimento(uint estrutura, short velocidadeY, short contador)
    {
        Mem.W32(estrutura + 4, 0x00120000);
        Mem.W32(estrutura + 8, 0x00010000);
        Mem.W32(estrutura + 0x0C, 0x00230000);
        Mem.W16(estrutura + 0x10, 0x80);
        Mem.W16(estrutura + 0x18, unchecked((ushort)-12));
        Mem.W16(estrutura + 0x1A, unchecked((ushort)contador));
        Mem.W16(estrutura + 0x20, unchecked((ushort)velocidadeY));
    }

    [TestCase((short)5)]
    [TestCase((short)6)]
    [TestCase((short)-1)]
    public void Entrada_interna_8002B28C_reproduz_MIPS(short contador)
    {
        const uint estrutura = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(estrutura, 0x12345678);
        Mem.W16(estrutura + 0x16, unchecked((ushort)contador));
        uint retornoMips = Mips.Chamar(0x8002B28C, estrutura);
        uint estadoMips = Mem.U32(estrutura);
        ushort contadorMips = Mem.U16(estrutura + 0x16);

        Mem.W32(estrutura, 0x12345678);
        Mem.W16(estrutura + 0x16, unchecked((ushort)contador));
        uint retornoCSharp = Jogo.LAB_8002b28c(estrutura);

        Assert.Multiple(() =>
        {
            Assert.That(retornoCSharp, Is.EqualTo(retornoMips));
            Assert.That(Mem.U32(estrutura), Is.EqualTo(estadoMips));
            Assert.That(Mem.U16(estrutura + 0x16), Is.EqualTo(contadorMips));
        });
    }

    [TestCase((ushort)6)]
    [TestCase((ushort)7)]
    [TestCase(ushort.MaxValue)]
    public void Entrada_interna_8002B120_reproduz_MIPS(ushort contador)
    {
        const uint estrutura = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(estrutura, 0x12345678);
        Mem.W16(estrutura + 0x16, contador);
        uint retornoMips = Mips.Chamar(0x8002B120, estrutura);
        uint estadoMips = Mem.U32(estrutura);
        ushort contadorMips = Mem.U16(estrutura + 0x16);

        Mem.W32(estrutura, 0x12345678);
        Mem.W16(estrutura + 0x16, contador);
        uint retornoCSharp = Jogo.LAB_8002b120(estrutura);

        Assert.Multiple(() =>
        {
            Assert.That(retornoCSharp, Is.EqualTo(retornoMips));
            Assert.That(Mem.U32(estrutura), Is.EqualTo(estadoMips));
            Assert.That(Mem.U16(estrutura + 0x16), Is.EqualTo(contadorMips));
        });
    }

    [TestCase(0x00010000u, (short)2)]
    [TestCase(0xDFFF0000u, (short)0)]
    [TestCase(0xE0010000u, (short)-2)]
    public void Entrada_interna_8002AC8C_reproduz_MIPS(uint y, short velocidade)
    {
        const uint estrutura = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(estrutura, 0x12345678);
        Mem.W32(estrutura + 8, y);
        Mem.W16(estrutura + 0x20, unchecked((ushort)velocidade));
        uint retornoMips = Mips.Chamar(0x8002AC8C, estrutura);
        byte[] esperado = Enumerable.Range(0, 0x24).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Mem.W32(estrutura, 0x12345678);
        Mem.W32(estrutura + 8, y);
        Mem.W16(estrutura + 0x20, unchecked((ushort)velocidade));
        uint retornoCSharp = Jogo.LAB_8002ac8c(estrutura);
        byte[] atual = Enumerable.Range(0, 0x24).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(retornoCSharp, Is.EqualTo(retornoMips));
            Assert.That(atual, Is.EqualTo(esperado));
        });
    }

    [TestCase((ushort)12, (ushort)0)]
    [TestCase((ushort)13, (ushort)5)]
    [TestCase(ushort.MaxValue, ushort.MaxValue)]
    public void Entrada_interna_8002AE10_reproduz_MIPS(ushort idade, ushort contador)
    {
        const uint estrutura = 0x80100000;
        Mem.Zerar();
        Cpu.Reiniciar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
        Mem.W32(estrutura, 0x12345678);
        Mem.W32(estrutura + 8, 0x00100000);
        Mem.W16(estrutura + 0x16, idade);
        Mem.W16(estrutura + 0x1A, contador);
        uint retornoMips = Mips.Chamar(0x8002AE10, estrutura);
        byte[] esperado = Enumerable.Range(0, 0x1C).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Mem.W32(estrutura, 0x12345678);
        Mem.W32(estrutura + 8, 0x00100000);
        Mem.W16(estrutura + 0x16, idade);
        Mem.W16(estrutura + 0x1A, contador);
        uint retornoCSharp = Jogo.LAB_8002ae10(estrutura);
        byte[] atual = Enumerable.Range(0, 0x1C).Select(i => Mem.U8(estrutura + (uint)i)).ToArray();

        Assert.Multiple(() =>
        {
            Assert.That(retornoCSharp, Is.EqualTo(retornoMips));
            Assert.That(atual, Is.EqualTo(esperado));
        });
    }
}
