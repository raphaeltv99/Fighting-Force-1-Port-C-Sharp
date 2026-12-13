using System.Reflection;
using System.Text;
using FF1.Rede;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T14.1 — protocolo do jogo online (FF1.Rede).
public class RedeTests
{
    private static readonly Identidade Id = new(Protocolo.Versao, "abc1234", "AA11");
    private static readonly InfoSave Info = new("20261128-101500-AB12CD", new DateTime(2026, 11, 28, 10, 15, 0, DateTimeKind.Utc), 5, 2, "partida");

    [Test]
    public void Save_do_cartao_e_validado_antes_de_ir_ao_servidor()
    {
        var save = new byte[Protocolo.TamanhoSave];
        save[0] = (byte)'S'; save[1] = (byte)'C';
        save[ArquivoSave.InicioDados] = 5; save[ArquivoSave.InicioDados + 1] = 2;
        string base64 = Convert.ToBase64String(save);
        Assert.Multiple(() =>
        {
            Assert.That(ArquivoSave.Problema(save), Is.Null);
            Assert.That((ArquivoSave.Fase(save), ArquivoSave.Jogadores(save)), Is.EqualTo((5, 2)));
            Assert.That(ArquivoSave.DeBase64(base64, out _), Is.EqualTo(save));
            Assert.That(ArquivoSave.Problema(new byte[100]), Does.Contain("bytes"));
            Assert.That(ArquivoSave.Problema(new byte[Protocolo.TamanhoSave]), Does.Contain("não é um save"));
            Assert.That(ArquivoSave.DeBase64("não é base64!", out string? problema), Is.Null);
            Assert.That(problema, Does.Contain("formato"));
            // O cartão inteiro em base64 cabe numa mensagem do protocolo.
            Assert.DoesNotThrow(() => CodecMensagens.Decodificar(CodecMensagens.Codificar(new Pareado(1, 4, ModoSala.Classico, base64))));
        });
        save[ArquivoSave.InicioDados + 1] = 0;
        Assert.That(ArquivoSave.Problema(save), Does.Contain("jogadores"));
    }

    [Test]
    public void Todas_as_mensagens_vao_e_voltam_pelo_codec()
    {
        Mensagem[] mensagens =
        {
            new CriarSala(ModoSala.Modificado, Id), new SalaCriada("K7Q2M", ModoSala.Classico), new EntrarSala("K7Q2M", Id),
            new Pareado(2, 3, ModoSala.Modificado), new Entradas(10, new ushort[] { 1, 0x8000, 0xFFFF }, 7),
            new HashQuadro(30, 0xDEADBEEF), new Ping(123), new Pong(123), new Saida("tchau"), new Erro(CodigoErro.SalaCheia, "cheia"),
            // Fase 18 — campanhas.
            new CriarSala(ModoSala.Classico, Id, "K7P2XM4Q", "20261128-101500-AB12CD"), new Pareado(1, 4, ModoSala.Classico, "U0M="),
            new AbrirCampanha(null, Id), new AbrirCampanha("K7P2XM4Q", Id),
            new Campanha("K7P2XM4Q", new[] { Info }, new DateTime(2027, 5, 30, 0, 0, 0, DateTimeKind.Utc), false, true, false),
            new EnviarSave("U0M="), new BaixarSave(Info.Id), new SaveBaixado(Info, "U0M="), new SaveFeito("ABCD", "U0M="),
            new SaveFeito("ABCD"), new SaveGuardado(Info), new Erro(CodigoErro.SalaOcupada, "aberta"),
        };
        foreach (Mensagem m in mensagens)
        {
            Mensagem volta = CodecMensagens.Decodificar(CodecMensagens.Codificar(m));
            Assert.That(volta.GetType(), Is.EqualTo(m.GetType()));
            if (m is Entradas e)
                Assert.That(((Entradas)volta).Botoes, Is.EqualTo(e.Botoes));
            else if (m is Campanha campanha)
            {
                var c2 = (Campanha)volta;
                Assert.That(c2.Saves, Is.EqualTo(campanha.Saves));
                Assert.That(c2 with { Saves = campanha.Saves }, Is.EqualTo(campanha));
            }
            else if (m is CriarSala c)
                Assert.That(((CriarSala)volta).Identidade, Is.EqualTo(c.Identidade));
            else
                Assert.That(volta, Is.EqualTo(m));
        }
        Assert.That(Encoding.UTF8.GetString(CodecMensagens.Codificar(new Ping(1))), Does.Contain("\"tipo\":\"ping\""));
    }

    [Test]
    public void Mensagem_malformada_grande_ou_lote_absurdo_vira_InvalidDataException()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<InvalidDataException>(() => CodecMensagens.Decodificar(Encoding.UTF8.GetBytes("{\"tipo\":\"xyz\"}")));
            Assert.Throws<InvalidDataException>(() => CodecMensagens.Decodificar(Encoding.UTF8.GetBytes("não é json")));
            Assert.Throws<InvalidDataException>(() => CodecMensagens.Decodificar(Array.Empty<byte>()));
            Assert.Throws<InvalidDataException>(() => CodecMensagens.Decodificar(new byte[Protocolo.TamanhoMaximoMensagem + 1]));
            byte[] negativo = CodecMensagens.Codificar(new Entradas(-1, new ushort[] { 1 }, 0));
            Assert.Throws<InvalidDataException>(() => CodecMensagens.Decodificar(negativo));
            Assert.Throws<InvalidDataException>(() => CodecMensagens.Codificar(new Saida(new string('x', Protocolo.TamanhoMaximoMensagem))));
        });
    }

    [Test]
    public void Identidade_explica_em_portugues_o_que_difere()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Id.Incompatibilidade(Id with { }), Is.Null);
            Assert.That(Id.Incompatibilidade(Id with { Jogo = "aa11" }), Is.Null, "hash em maiúsculas ou minúsculas");
            Assert.That(Id.Incompatibilidade(Id with { Protocolo = 99 }), Does.Contain("protocolo"));
            Assert.That(Id.Incompatibilidade(Id with { Programa = "zzz" }), Does.Contain("mesma versão"));
            Assert.That(Id.Incompatibilidade(Id with { Jogo = "BB22" }), Does.Contain("SLUS-00433"));
            Assert.That(Id.Incompatibilidade(Id with { Nome = "Outro" }), Is.Null, "o nome não entra na compatibilidade");
            Assert.That(Identidade.NomeExibido(null), Is.EqualTo("Jogador"));
            Assert.That(Identidade.NomeExibido(new string('x', 40)), Has.Length.EqualTo(24));
        });
    }

    [Test]
    public void Codigos_de_sala_sao_curtos_sem_letras_ambiguas_e_aceitam_o_que_foi_digitado()
    {
        var codigos = Enumerable.Range(0, 1000).Select(_ => CodigoSala.Gerar()).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(codigos, Has.All.Matches<string>(CodigoSala.Valido));
            Assert.That(codigos.Distinct().Count(), Is.GreaterThan(990));
            Assert.That(CodigoSala.Alfabeto.Intersect("0O1IL"), Is.Empty);
            Assert.That(CodigoSala.Normalizar(" k7p2-xm4q "), Is.EqualTo("K7P2XM4Q"));
            Assert.That(CodigoSala.Formatar("K7P2XM4Q"), Is.EqualTo("K7P2-XM4Q"));
            Assert.That(CodigoSala.Valido("K7P2XM4O"), Is.False, "O não existe no alfabeto");
            Assert.That(CodigoSala.Valido("K7Q2M"), Is.False, "Fase 18: os códigos antigos de 5 letras não valem mais");
        });
    }

    [TestCase(0, 0, 0)]
    [TestCase(3, 0, 0)]
    [TestCase(3, 2, 1)]
    [TestCase(5, 4, 3)]
    public void Lockstep_dos_dois_lados_consome_as_mesmas_entradas_com_atraso_repeticao_e_reordenacao(
        int atraso, int atrasoRede, int seed)
    {
        // Duas máquinas: cada uma lê botões próprios a cada VBlank; as mensagens chegam com atraso de rede,
        // às vezes repetidas e fora de ordem. As duas têm de consumir exatamente a mesma sequência (p1, p2).
        var rnd = new Random(seed);
        var a = new Lockstep(1, atraso);
        var b = new Lockstep(2, atraso);
        var paraA = new List<(int Chega, Entradas M)>();
        var paraB = new List<(int Chega, Entradas M)>();
        var consumidosA = new List<(ushort, ushort)>();
        var consumidosB = new List<(ushort, ushort)>();
        ushort BotaoA(long q) => (ushort)(q * 7 + 1);
        ushort BotaoB(long q) => (ushort)(q * 13 + 2);

        for (int vblank = 0; vblank < 400 && (consumidosA.Count < 200 || consumidosB.Count < 200); vblank++)
        {
            foreach (var (lado, fila, botao) in new[] { (a, paraB, (Func<long, ushort>)BotaoA), (b, paraA, BotaoB) })
            {
                lado.RegistrarLocal(botao(lado.Quadro));
                Entradas lote = lado.Lote()!;
                int chega = vblank + atrasoRede + rnd.Next(0, 2);
                fila.Add((chega, lote));
                if (rnd.Next(4) == 0) fila.Add((chega + 1, lote));   // repetida
            }
            foreach (var (lado, fila, consumidos) in new[] { (a, paraA, consumidosA), (b, paraB, consumidosB) })
            {
                foreach (var item in fila.Where(f => f.Chega <= vblank).OrderBy(_ => rnd.Next()).ToList())
                {
                    lado.Receber(item.M);
                    fila.Remove(item);
                }
                if (lado.TentarConsumir(out ushort p1, out ushort p2)) consumidos.Add((p1, p2));
            }
        }

        Assert.That(consumidosA.Count, Is.GreaterThanOrEqualTo(150));
        int n = Math.Min(consumidosA.Count, consumidosB.Count);
        Assert.That(consumidosA.Take(n), Is.EqualTo(consumidosB.Take(n)), "as duas máquinas consomem a mesma sequência");
        for (int q = 0; q < n; q++)
        {
            (ushort esperado1, ushort esperado2) = q < atraso ? ((ushort)0, (ushort)0) : (BotaoA(q - atraso), BotaoB(q - atraso));
            Assert.That(consumidosA[q], Is.EqualTo((esperado1, esperado2)), $"quadro {q}");
        }
    }

    [Test]
    public void Lockstep_espera_a_entrada_do_outro_e_recusa_valor_trocado()
    {
        // A cada VBlank o jogo registra o botão local (vale para o quadro atual + atraso) e tenta consumir.
        var a = new Lockstep(1, 2);
        a.RegistrarLocal(1);
        Assert.That(a.TentarConsumir(out _, out _), Is.True, "quadro 0: nenhum botão nos dois (atraso)");
        a.RegistrarLocal(2);
        Assert.That(a.TentarConsumir(out _, out _), Is.True);
        a.RegistrarLocal(3);
        a.RegistrarLocal(3);   // mesmo VBlank repetido: não agenda duas vezes
        Assert.That(a.TentarConsumir(out _, out _), Is.False, "sem a entrada do outro, o quadro 2 espera");
        a.Receber(new Entradas(2, new ushort[] { 9 }, -1));
        Assert.That(a.TentarConsumir(out ushort p1, out ushort p2), Is.True);
        Assert.That((p1, p2), Is.EqualTo(((ushort)1, (ushort)9)), "o botão lido no quadro 0 vale para o quadro 0 + 2");
        Assert.That(a.Lote()!.Inicio, Is.EqualTo(2), "sem confirmação do outro, o lote reenvia desde o quadro 2");
        a.Receber(new Entradas(3, new ushort[] { 4 }, -1));
        Assert.Throws<InvalidDataException>(() => a.Receber(new Entradas(3, new ushort[] { 8 }, -1)));
        Assert.Multiple(() =>
        {
            Assert.That(Lockstep.AtrasoPeloPing(10), Is.EqualTo(2));
            Assert.That(Lockstep.AtrasoPeloPing(100), Is.EqualTo(4));
            Assert.That(Lockstep.AtrasoPeloPing(1000), Is.EqualTo(8));
        });
    }

    [Test]
    public void Conferencia_de_hash_acusa_o_primeiro_quadro_divergente()
    {
        var c = new ConferenciaHash();
        Assert.That(c.Receber(1, 30, 0xAAAA), Is.Null);
        Assert.That(c.Receber(2, 30, 0xAAAA), Is.Null);
        Assert.That(c.Receber(2, 60, 0xBBBB), Is.Null);
        Assert.That(c.Receber(1, 60, 0xCCCC), Is.EqualTo(60));
        Assert.That(c.Receber(1, 90, 0x1), Is.EqualTo(60), "fica a primeira divergência");
    }

    [Test]
    public void Toda_opcao_da_camada_de_pc_esta_no_catalogo_da_sala_ou_e_so_apresentacao()
    {
        // Regra 5 da Fase 14: uma opção nova que altera a RAM só existe depois de entrar em OpcoesDaSala.
        var catalogadas = OpcoesDaSala.QueAlteramRam.SelectMany(o => o.CamposCamadaPc).Concat(OpcoesDaSala.SoApresentacao).ToHashSet();
        var propriedades = typeof(CamadaPc).GetProperties(BindingFlags.Public | BindingFlags.Static).Select(p => p.Name).ToList();
        Assert.That(propriedades, Is.Not.Empty);
        Assert.That(propriedades.Where(p => !catalogadas.Contains(p)), Is.Empty);
        Assert.That(catalogadas.Where(c => !propriedades.Contains(c)), Is.Empty, "o catálogo não cita propriedades inexistentes");
        Assert.That(OpcoesDaSala.Ligadas(ModoSala.Classico), Is.False);
        Assert.That(OpcoesDaSala.Ligadas(ModoSala.Modificado), Is.True);
    }
    [Test]
    public void Conexao_alterna_ipv6_e_ipv4_mantendo_a_ordem_do_dns()
    {
        var a6 = System.Net.IPAddress.Parse("2606:4700::1");
        var b6 = System.Net.IPAddress.Parse("2606:4700::2");
        var a4 = System.Net.IPAddress.Parse("104.21.0.1");
        var b4 = System.Net.IPAddress.Parse("172.67.0.1");
        Assert.That(ConexaoRede.Alternar(new[] { a6, b6, a4, b4 }), Is.EqualTo(new[] { a6, a4, b6, b4 }));
        Assert.That(ConexaoRede.Alternar(new[] { a4, b4, a6 }), Is.EqualTo(new[] { a4, a6, b4 }));
        Assert.That(ConexaoRede.UserAgent, Does.StartWith("FightingForce1/"));
    }

    [Test]
    public async Task Conexao_nao_fica_presa_num_endereco_que_nao_responde()
    {
        // Simula IPv6 quebrado: o primeiro endereço nunca responde (rede de teste 198.51.100.0/24 descarta o pacote)
        // e o segundo aceita. A conexão tem de sair pelo segundo bem antes do tempo de conexão do sistema.
        var ouvinte = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        ouvinte.Start();
        try
        {
            int porta = ((System.Net.IPEndPoint)ouvinte.LocalEndpoint).Port;
            var relogio = System.Diagnostics.Stopwatch.StartNew();
            using var tempo = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var enderecos = new[] { System.Net.IPAddress.Parse("198.51.100.1"), System.Net.IPAddress.Loopback };
            await using Stream s = await ConexaoRede.ConectarAsync(enderecos, porta, tempo.Token);
            Assert.That(relogio.ElapsedMilliseconds, Is.LessThan(2000));
        }
        finally { ouvinte.Stop(); }
    }

    [Test]
    public void Conexao_cancelada_desiste_de_todas_as_tentativas()
    {
        // Dois endereços que nunca respondem: o cancelamento tem de sair logo, como cancelamento (não erro de rede).
        var relogio = System.Diagnostics.Stopwatch.StartNew();
        using var tempo = new CancellationTokenSource(TimeSpan.FromMilliseconds(400));
        var enderecos = new[] { System.Net.IPAddress.Parse("198.51.100.1"), System.Net.IPAddress.Parse("198.51.100.2") };
        Assert.That(async () => await ConexaoRede.ConectarAsync(enderecos, 9, tempo.Token),
            Throws.InstanceOf<OperationCanceledException>());
        Assert.That(relogio.ElapsedMilliseconds, Is.LessThan(3000));
    }
}
