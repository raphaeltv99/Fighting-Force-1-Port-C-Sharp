using FF1.App;
using System.Net;

namespace FF1.Tests;

[TestFixture]
public sealed class NetplayTests
{
    [Test]
    public void Handshake_impede_versao_jogo_e_configuracao_incompativeis()
    {
        var baseId = new IdentidadeNetplay(1, "SLUS-00433", "1", "ABC");
        Assert.Multiple(() =>
        {
            Assert.That(baseId.Incompatibilidade(baseId), Is.Null);
            Assert.That(baseId.Incompatibilidade(baseId with { Protocolo = 2 }), Does.Contain("protocolo"));
            Assert.That(baseId.Incompatibilidade(baseId with { Jogo = "outro" }), Does.Contain("jogo"));
            Assert.That(baseId.Incompatibilidade(baseId with { Configuracao = "XYZ" }), Does.Contain("Configuração"));
        });
    }

    [Test]
    public async Task Duas_instancias_locais_trocam_handshake_e_entrada_por_udp()
    {
        using var a = new TransporteNetplayUdp(); using var b = new TransporteNetplayUdp();
        var id = new IdentidadeNetplay(1, "SLUS-00433", "1", "ABC");
        await a.EnviarAsync(new PacoteNetplay(TipoPacoteNetplay.Ola, Identidade: id), b.Local);
        var ola = await b.ReceberAsync(TimeSpan.FromSeconds(2));
        Assert.That(ola.Pacote.Identidade?.Incompatibilidade(id), Is.Null);
        await b.EnviarAsync(new PacoteNetplay(TipoPacoteNetplay.Entrada, 7, 0x1234, 0xABC), a.Local);
        var entrada = await a.ReceberAsync(TimeSpan.FromSeconds(2));
        Assert.Multiple(() => { Assert.That(entrada.Pacote.Quadro, Is.EqualTo(7)); Assert.That(entrada.Pacote.Entrada, Is.EqualTo(0x1234)); });
    }

    [Test]
    public void Perda_atraso_e_reordenacao_nao_travam_e_retransmissao_completa_roteiro()
    {
        var a = new BufferLockstep(2); var b = new BufferLockstep(2);
        ulong esperado = 14695981039346656037;
        var pacotesA = new List<(long Q, ushort E, ulong H)>(); var pacotesB = new List<(long Q, ushort E, ulong H)>();
        for (long quadro = 0; quadro < 100; quadro++)
        {
            ushort ea = (ushort)(quadro * 3), eb = (ushort)(quadro * 7);
            long q = a.AgendarLocal(quadro - 2, ea); b.AgendarLocal(quadro - 2, eb);
            pacotesA.Add((q, ea, esperado)); pacotesB.Add((q, eb, esperado));
            esperado = HashNetplay.Atualizar(esperado, quadro, ea, eb);
        }
        foreach (var p in pacotesA.AsEnumerable().Reverse().Where(p => p.Q % 11 != 0)) b.ReceberRemota(p.Q, p.E, p.H);
        foreach (var p in pacotesB.AsEnumerable().Reverse().Where(p => p.Q % 11 != 0)) a.ReceberRemota(p.Q, p.E, p.H);
        Assert.That(a.TentarConsumir(0, 14695981039346656037, out _, out _), Is.False, "a perda deve aguardar retransmissão, sem avançar incorretamente");
        foreach (var p in pacotesA.Where(p => p.Q % 11 == 0)) b.ReceberRemota(p.Q, p.E, p.H);
        foreach (var p in pacotesB.Where(p => p.Q % 11 == 0)) a.ReceberRemota(p.Q, p.E, p.H);
        ulong hashA = 14695981039346656037, hashB = hashA;
        for (long quadro = 0; quadro < 100; quadro++)
        {
            Assert.That(a.TentarConsumir(quadro, hashA, out ushort a1, out ushort a2), Is.True);
            Assert.That(b.TentarConsumir(quadro, hashB, out ushort b2, out ushort b1), Is.True);
            hashA = HashNetplay.Atualizar(hashA, quadro, a1, a2); hashB = HashNetplay.Atualizar(hashB, quadro, b1, b2);
        }
        Assert.Multiple(() => { Assert.That(hashA, Is.EqualTo(hashB)); Assert.That(a.Dessincronizacao, Is.Null); Assert.That(b.Dessincronizacao, Is.Null); });
    }

    [Test]
    public void Dessincronizacao_e_detectada_e_informada()
    {
        var buffer = new BufferLockstep(0); buffer.AgendarLocal(1, 1); buffer.ReceberRemota(1, 2, 0xDEAD);
        Assert.That(buffer.TentarConsumir(1, 0xBEEF, out _, out _), Is.True);
        Assert.That(buffer.Dessincronizacao, Does.Contain("quadro 0"));
    }

    [Test]
    public void Sessao_sincroniza_inicio_confirma_quadro_e_encerra_limpo()
    {
        var id = new IdentidadeNetplay(1, "SLUS-00433", "1", "ABC"); var a = new SessaoNetplay(id, 2); var b = new SessaoNetplay(id, 2);
        PacoteNetplay pronto = b.Processar(a.CriarOla())!; a.Processar(pronto);
        PacoteNetplay confirmacao = b.Processar(a.CriarEntrada(4, 0x42, 0x1234))!; a.Processar(confirmacao);
        b.Processar(a.CriarEncerramento());
        Assert.Multiple(() => { Assert.That(a.Estado, Is.EqualTo(EstadoNetplay.EmJogo)); Assert.That(a.QuadroConfirmado, Is.EqualTo(4)); Assert.That(b.Estado, Is.EqualTo(EstadoNetplay.Encerrado)); });
    }
}
