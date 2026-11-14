using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;
using System.Reflection;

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
        PsyQ.StopPAD2();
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

    [Test]
    public void Funcoes_float_produzem_os_resultados_prescritos()
    {
        Assert.That(PsyQ.__addsf3(0x3FC00000, 0x40100000), Is.EqualTo(0x40700000u));
        Assert.That(PsyQ.__divsf3(0x40E00000, 0x40000000), Is.EqualTo(0x40600000u));
        Assert.That(PsyQ.__fixsfsi(0xC06CCCCD), Is.EqualTo(-3));
        Assert.That(PsyQ.__floatsisf(5), Is.EqualTo(0x40A00000u));
    }

    [Test]
    public void TodasAsFuncoesPsyQExistem()
    {
        DirectoryInfo? diretorio = new(TestContext.CurrentContext.TestDirectory);
        while (diretorio != null && !File.Exists(Path.Combine(diretorio.FullName, "FILA_DE_FUNCOES.tsv")))
            diretorio = diretorio.Parent;
        Assert.That(diretorio, Is.Not.Null, "Não achei FILA_DE_FUNCOES.tsv.");

        string caminho = Path.Combine(diretorio!.FullName, "FILA_DE_FUNCOES.tsv");
        string[] linhas = File.ReadAllLines(caminho);
        string[] cabecalho = linhas[0].Split('\t');
        int coluna = Array.IndexOf(cabecalho, "chama_biblioteca");
        Assert.That(coluna, Is.GreaterThanOrEqualTo(0), "A fila não tem a coluna chama_biblioteca.");

        var nomes = new HashSet<string>(StringComparer.Ordinal);
        foreach (string linha in linhas.Skip(1))
        {
            string[] campos = linha.Split('\t');
            Assert.That(campos.Length, Is.GreaterThan(coluna));
            foreach (string nome in campos[coluna].Split(',', StringSplitOptions.RemoveEmptyEntries))
                nomes.Add(nome);
        }
        Assert.That(nomes, Has.Count.EqualTo(108), "A fila deve listar 108 funções de biblioteca únicas.");

        var disponiveis = typeof(PsyQ)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(metodo => metodo.Name)
            .ToHashSet(StringComparer.Ordinal);
        string[] ausentes = nomes
            .Where(nome => nome != "setjmp" && nome != "longjmp" && !disponiveis.Contains(nome))
            .OrderBy(nome => nome, StringComparer.Ordinal)
            .ToArray();

        Assert.That(ausentes, Is.Empty, $"Métodos PsyQ ausentes: {string.Join(", ", ausentes)}");
    }

    [Test]
    public void RCnt_de_VBlank_conta_os_quadros_desde_o_reset()
    {
        PsyQ.Instalar();
        Assert.That(PsyQ.SetRCnt(0xF2000003, 0, 0), Is.EqualTo(1u));
        Assert.That(PsyQ.ResetRCnt(0xF2000003), Is.True);

        PsyQ.VSync(0);
        PsyQ.VSync(0);
        PsyQ.VSync(0);

        Assert.That(PsyQ.GetRCnt(0xF2000003), Is.EqualTo((ushort)3));
    }

    [Test]
    public void RCnt_aplica_modo_alvo_e_preserva_valor_ao_parar()
    {
        Assert.That(PsyQ.SetRCnt(0xF2000000, 4, 0), Is.EqualTo(1u));
        Assert.That(PsyQ.ResetRCnt(0xF2000000), Is.True);
        Mips.InstrucoesNoQuadro = 17;
        Assert.That(PsyQ.GetRCnt(0xF2000000), Is.EqualTo((ushort)2));

        Assert.That(PsyQ.SetRCnt(0xF2000002, 0, 0x200), Is.EqualTo(1u));
        Assert.That(PsyQ.ResetRCnt(0xF2000002), Is.True);
        Mips.InstrucoesNoQuadro = 97;
        Assert.That(PsyQ.GetRCnt(0xF2000002), Is.EqualTo((ushort)10));

        Mips.InstrucoesNoQuadro = 12;
        Assert.That(PsyQ.ResetRCnt(0xF2000000), Is.True);
        Mips.InstrucoesNoQuadro = 14;
        Assert.That(PsyQ.StopRCnt(0xF2000000), Is.EqualTo(1u));
        Mips.InstrucoesNoQuadro = 30;
        Assert.That(PsyQ.GetRCnt(0xF2000000), Is.EqualTo((ushort)2));
        Assert.That(PsyQ.StartRCnt(0xF2000000), Is.True);
        Mips.InstrucoesNoQuadro = 33;
        Assert.That(PsyQ.GetRCnt(0xF2000000), Is.EqualTo((ushort)0));
    }

    [Test]
    public void InitPAD_e_StartPAD_atualizam_os_buffers_a_cada_VBlank()
    {
        Plataforma.Janela = new JanelaNula
        {
            Roteiro = porta => porta == 0 ? (ushort)(1 << 3) : (ushort)0
        };

        PsyQ.InitPAD(0x80100000, 0x22, 0x80100100, 0x22);
        PsyQ.StartPAD();
        PsyQ.VSync(0);

        Assert.That(Mem.U8(0x80100000), Is.EqualTo(0));
        Assert.That(Mem.U8(0x80100001), Is.EqualTo(0x41));
        Assert.That(Mem.U16(0x80100002), Is.EqualTo(0xFFF7));
        Assert.That(Mem.U8(0x80100100), Is.EqualTo(0xFF));
    }

    [Test]
    public void StopPAD2_interrompe_a_atualizacao_dos_buffers()
    {
        Plataforma.Janela = new JanelaNula { Roteiro = _ => 0 };
        PsyQ.InitPAD(0x80100000, 0x22, 0, 0);
        PsyQ.StartPAD();
        PsyQ.VSync(0);
        PsyQ.StopPAD2();
        Mem.W16(0x80100002, 0);
        PsyQ.VSync(0);

        Assert.That(Mem.U16(0x80100002), Is.EqualTo(0));
    }
}
