using FF1.App;
using FF1.Game;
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
}
