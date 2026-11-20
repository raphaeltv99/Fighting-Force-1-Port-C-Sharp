using System.Reflection;
using System.Runtime.CompilerServices;
using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T12.4 — save states: estado completo, ida e volta, validação do arquivo e ponto seguro.
[NonParallelizable]
public class EstadosSalvosTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Gpu.ConfigurarEscalaInterna(1);
        Array.Clear(Gpu.Vram);
        Plataforma.Quadros = 0;
        EstadosSalvos.HashJogo = new byte[32];
        EstadosSalvos.HashJogo[0] = 0xAB;
    }

    [TearDown]
    public void Depois()
    {
        EstadosSalvos.Habilitado = false;
        EstadosSalvos.Cancelar();
        EstadosSalvos.AoCarregar = null;
        EstadosSalvos.HashJogo = Array.Empty<byte>();
        Mem.Zerar();
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Array.Clear(Gpu.Vram);
        Plataforma.Quadros = 0;
    }

    [Test]
    public void Todo_campo_estatico_da_emulacao_e_salvo_ou_ignorado_com_motivo()
    {
        // Se alguém criar estado novo em Runtime/Psx/Game, este teste obriga a decidir se entra no save state.
        var salvos = EstadosSalvos.Campos().Select(EstadosSalvos.Nome).ToHashSet();
        var semDecisao = new List<string>();
        foreach (Assembly a in new[] { typeof(Gte).Assembly, typeof(Gpu).Assembly, typeof(FF1.Game.Jogo).Assembly })
        foreach (Type t in a.GetTypes())
        {
            if (t.IsDefined(typeof(CompilerGeneratedAttribute)) || t.FullName!.StartsWith("<", StringComparison.Ordinal)) continue;
            foreach (FieldInfo f in t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (f.IsLiteral || f.IsDefined(typeof(CompilerGeneratedAttribute)) && !f.Name.EndsWith("k__BackingField", StringComparison.Ordinal))
                    continue;
                if (!salvos.Contains(EstadosSalvos.Nome(f)) && !EstadosSalvos.Ignorado(f))
                    semDecisao.Add(EstadosSalvos.Nome(f));
            }
        }
        Assert.That(semDecisao, Is.Empty);
        Assert.That(salvos, Does.Contain("FF1.Runtime.Mem.Ram").And.Contain("FF1.Psx.Gpu.Vram")
            .And.Contain("FF1.Psx.Hardware.Spu.Vozes").And.Contain("FF1.Psx.PsyQ.Eventos")
            .And.Contain("FF1.Runtime.Cpu.R").And.Contain("FF1.Psx.Plataforma.Quadros"));
    }

    [Test]
    public void Capturar_e_restaurar_volta_ram_cpu_gte_gpu_e_quadro()
    {
        Mem.W32(0x80010000, 0x12345678);
        Mem.Scratch[5] = 0x77;
        Cpu.R[Cpu.SP] = 0x801FFF00;
        Gte.EscreverControle(58, 256);
        Gpu.Vram[1000] = 0x7C1F;
        Plataforma.Quadros = 4321;
        byte[] estado = EstadosSalvos.Capturar();

        Mem.W32(0x80010000, 0);
        Mem.Scratch[5] = 0;
        Cpu.R[Cpu.SP] = 0;
        Gte.EscreverControle(58, 0);
        Gpu.Vram[1000] = 0;
        Plataforma.Quadros = 9999;
        bool chamou = false;
        EstadosSalvos.AoCarregar = () => chamou = true;
        ushort[] vramAntes = Gpu.Vram; byte[] ramAntes = Mem.Ram;

        EstadosSalvos.Restaurar(estado);

        Assert.Multiple(() =>
        {
            Assert.That(Mem.U32(0x80010000), Is.EqualTo(0x12345678u));
            Assert.That(Mem.Scratch[5], Is.EqualTo(0x77));
            Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(0x801FFF00u));
            Assert.That(Gte.LerControle(58), Is.EqualTo(256u));
            Assert.That(Gpu.Vram[1000], Is.EqualTo(0x7C1F));
            Assert.That(Plataforma.Quadros, Is.EqualTo(4321));
            Assert.That(chamou, Is.True);
            Assert.That(Gpu.Vram, Is.SameAs(vramAntes), "arrays readonly são restaurados no lugar");
            Assert.That(Mem.Ram, Is.SameAs(ramAntes));
            Assert.That(EstadosSalvos.Capturar(), Is.EqualTo(estado), "capturar de novo dá os mesmos bytes");
        });
    }

    [Test]
    public void Restaurar_recusa_outro_executavel_arquivo_corrompido_e_lixo_sem_alterar_nada()
    {
        Mem.W32(0x80010000, 0xCAFEu);
        byte[] estado = EstadosSalvos.Capturar();
        Mem.W32(0x80010000, 0xBEEFu);

        byte[] corrompido = (byte[])estado.Clone();
        corrompido[^1] ^= 0xFF;
        Assert.Throws<InvalidDataException>(() => EstadosSalvos.Restaurar(corrompido));
        Assert.Throws<InvalidDataException>(() => EstadosSalvos.Restaurar(new byte[] { 1, 2, 3 }));
        Assert.Throws<InvalidDataException>(() => EstadosSalvos.Restaurar(estado[..(estado.Length / 2)]));
        EstadosSalvos.HashJogo = new byte[32];
        Assert.Throws<InvalidDataException>(() => EstadosSalvos.Restaurar(estado));
        Assert.That(Mem.U32(0x80010000), Is.EqualTo(0xBEEFu), "nada muda quando o arquivo é recusado");
    }

    [Test]
    public void Fora_da_cadeia_do_jogo_nao_e_ponto_seguro_e_o_pedido_expira()
    {
        Assert.That(EstadosSalvos.NoPontoSeguro(), Is.False);
        string caminho = Path.Combine(Path.GetTempPath(), $"ff1_estado_{Guid.NewGuid():N}.ff1estado");
        var mensagens = new List<string>();
        EstadosSalvos.Notificar = mensagens.Add;
        try
        {
            EstadosSalvos.Pedir(TipoPedidoEstado.Salvar, caminho);
            Assert.That(EstadosSalvos.Pendente, Is.False, "desabilitado: o pedido é ignorado");

            EstadosSalvos.Habilitado = true;
            EstadosSalvos.Pedir(TipoPedidoEstado.Salvar, caminho);
            EstadosSalvos.NoVSync();
            Assert.That(EstadosSalvos.Pendente, Is.True, "espera o ponto seguro");
            Plataforma.Quadros += EstadosSalvos.VBlanksDeEspera + 1;
            EstadosSalvos.NoVSync();
            Assert.Multiple(() =>
            {
                Assert.That(EstadosSalvos.Pendente, Is.False);
                Assert.That(File.Exists(caminho), Is.False);
                Assert.That(mensagens, Has.Count.EqualTo(1).And.Some.Contains("durante a fase"));
            });
        }
        finally
        {
            EstadosSalvos.Notificar = null;
            File.Delete(caminho);
        }
    }

    [Test]
    public void Roteiro_reposicionado_volta_a_ler_quadros_anteriores()
    {
        string caminho = Path.Combine(Path.GetTempPath(), $"ff1_roteiro_{Guid.NewGuid():N}.txt");
        File.WriteAllLines(caminho, new[] { "0\t0000", "10\t0008", "20\t0010" });
        try
        {
            var leitor = new ReprodutorRoteiro(caminho);
            Assert.That(leitor.Ler(25), Is.EqualTo(0x0010));
            Assert.Throws<InvalidOperationException>(() => leitor.Ler(12));
            leitor.Reposicionar();
            Assert.That(leitor.Ler(12), Is.EqualTo(0x0008));
        }
        finally { File.Delete(caminho); }
    }
}
