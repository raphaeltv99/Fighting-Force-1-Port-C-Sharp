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
}
