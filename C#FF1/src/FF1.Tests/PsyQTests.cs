using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

[NonParallelizable]
public class PsyQTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Despacho.Limpar();
        Plataforma.Quadros = 0;
        Plataforma.VelocidadeMaxima = true;
        Plataforma.Janela = new JanelaNula();
        Mips.ZerarQuadro();
    }

    [Test]
    public void Eventos_sao_abertos_habilitados_disparados_e_testados()
    {
        Despacho.Registrar(typeof(PsyQ).Assembly);
        Mem.W32(0x80094E88, 123);

        try
        {
            uint evento = PsyQ.OpenEvent(0xF0000011, 7, 0x1000, 0x8006D378);
            Assert.That(evento & 0xFFFFFFF0u, Is.EqualTo(0xF1000000u));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(0));

            Assert.That(PsyQ.EnableEvent(evento), Is.EqualTo(1));
            PsyQ.DispararEvento(0xF0000011, 7);
            Assert.That(Mem.U32(0x80094E88), Is.EqualTo(0u));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(1));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(0));
        }
        finally
        {
            Despacho.Limpar();
        }
    }

    [Test]
    public void VSync_atualiza_contador_RAM_e_chama_callback_uma_vez_por_quadro()
    {
        Action quadroAnterior = Mips.QuadroSemVSync;
        Despacho.Registrar(typeof(PsyQ).Assembly);
        PsyQ.Instalar();
        PsyQ.srand(1);
        PsyQ.VSyncCallback(0x8006D348);

        try
        {
            Assert.That(PsyQ.VSync(-1), Is.EqualTo(0u));
            Assert.That(PsyQ.VSync(0), Is.EqualTo(263u));
            uint semente1 = unchecked(1u * 0x41C64E6Du + 0x3039u);
            Assert.That(Mem.U32(0x80094E88), Is.EqualTo(semente1));

            Assert.That(PsyQ.VSync(0), Is.EqualTo(263u));
            uint semente2 = unchecked(semente1 * 0x41C64E6Du + 0x3039u);
            Assert.That(Mem.U32(0x80094E88), Is.EqualTo(semente2));
            Assert.That(PsyQ.VSync(-1), Is.EqualTo(2u));
            Assert.That(Mem.U32(0x8008CAE8), Is.EqualTo(2u));
        }
        finally
        {
            PsyQ.ResetCallback();
            Despacho.Limpar();
            Mips.QuadroSemVSync = quadroAnterior;
        }
    }

    [Test]
    public void VSync_espera_a_quantidade_de_quadros_pedida_e_modo_um_nao_espera()
    {
        Action quadroAnterior = Mips.QuadroSemVSync;
        try
        {
            PsyQ.Instalar();

            Assert.That(PsyQ.VSync(1), Is.EqualTo(0u));
            Assert.That(PsyQ.VSync(3), Is.EqualTo(263u));
            Assert.That(Mem.U32(0x8008CAE8), Is.EqualTo(3u));
        }
        finally
        {
            Mips.QuadroSemVSync = quadroAnterior;
        }
    }
}
