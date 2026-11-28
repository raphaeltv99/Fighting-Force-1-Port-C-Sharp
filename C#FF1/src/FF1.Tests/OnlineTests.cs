#nullable enable
using FF1.App;
using FF1.Psx;
using FF1.Runtime;
using FF1.Rede;
using FF1.Servidor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace FF1.Tests;

// T14.4 e T14.5 — sessão online no jogo e seção ONLINE do launcher, contra o servidor real numa porta local.
[NonParallelizable]
public class OnlineTests
{
    private static readonly Identidade Id = new(Protocolo.Versao, "abc1234", "AA11");
    private WebApplication? _app;
    private string _ws = "";
    private readonly string _dados = Path.Combine(Path.GetTempPath(), "ff1-online-teste-" + Guid.NewGuid().ToString("N"));

    private async Task Subir(Action<ConfiguracaoServidor>? ajustar = null)
    {
        _app = ServidorFf1.Criar(new[] { "--urls", "http://127.0.0.1:0", "--Logging:LogLevel:Default=Warning" }, c =>
        {
            c.PastaDados = _dados;
            ajustar?.Invoke(c);
        });
        await _app.StartAsync();
        string endereco = _app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        _ws = endereco.Replace("http://", "ws://") + Protocolo.CaminhoSala;
    }

    [TearDown]
    public async Task Descer()
    {
        if (_app != null) { await _app.StopAsync(); await _app.DisposeAsync(); _app = null; }
        if (Directory.Exists(_dados)) Directory.Delete(_dados, true);
    }

    private static void Esperar(PreparacaoOnline p)
    {
        Assert.That(p.Esperar(TimeSpan.FromSeconds(10)), Is.True, "a preparação não terminou");
    }

    private async Task<(SessaoOnline A, SessaoOnline B)> Parear(string? codigo = null, string? save = null)
    {
        var a = codigo == null ? PreparacaoOnline.CriarNova(_ws, () => Id) : PreparacaoOnline.Criar(_ws, codigo, save, () => Id);
        for (int i = 0; i < 500 && a.Codigo == null && !a.Terminou; i++) await Task.Delay(10);
        Assert.That(a.Codigo, Is.Not.Null, a.Mensagem);
        Assert.That(a.Estado, Is.EqualTo(EstadoPreparacao.AguardandoSegundo));
        var b = PreparacaoOnline.Entrar(_ws, CodigoSala.Formatar(a.Codigo!).ToLowerInvariant(), () => Id);
        Esperar(a); Esperar(b);
        Assert.That(a.Estado, Is.EqualTo(EstadoPreparacao.Pareado), a.Mensagem);
        Assert.That(b.Estado, Is.EqualTo(EstadoPreparacao.Pareado), b.Mensagem);
        SessaoOnline sa = a.TomarSessao()!, sb = b.TomarSessao()!;
        a.Dispose(); b.Dispose();
        return (sa, sb);
    }

    // Botões diferentes em cada PC (dois jogadores simulados), de um jeito que dá para conferir depois.
    private static ushort BotoesA(long q) => (ushort)((q * 37) & 0xFFFF);
    private static ushort BotoesB(long q) => (ushort)(((q * 101) ^ 0x5A5A) & 0xFFFF);

    /// <summary>Um "jogo" determinístico: o estado depende só dos botões das duas portas a cada quadro.</summary>
    private static Task<(List<(ushort P1, ushort P2)> Quadros, Exception? Fim)> Jogar(SessaoOnline s, int quadros,
        Func<long, ushort> local, Func<long, uint, uint>? adulterarHash = null)
    {
        return Task.Run(() =>
        {
            var vistos = new List<(ushort, ushort)>();
            uint estado = 2166136261;
            try
            {
                for (long q = 0; q < quadros; q++)
                {
                    long quadro = q;
                    s.NovoQuadro(() => local(quadro));
                    ushort p1 = s.Ler(0), p2 = s.Ler(1);
                    vistos.Add((p1, p2));
                    unchecked { estado = ((estado ^ p1) * 16777619 ^ p2) * 16777619; }
                    uint hash = adulterarHash?.Invoke(q + 1, estado) ?? estado;
                    s.QuadroCompleto(q + 1, false, () => hash);
                }
                // Como o jogo ao terminar: o último lote sai e o outro pode usar os quadros já agendados.
                s.Dispose();
                return (vistos, (Exception?)null);
            }
            catch (Exception ex) { return (vistos, ex); }
        });
    }

    [Test]
    public void Configuracao_online_tem_o_servidor_publicado_e_normaliza()
    {
        var c = new ConfiguracaoOnline();
        Assert.That(c.Servidor, Is.EqualTo("wss://ff1.signa-app.net/sala"));
        c.Servidor = "http://nao-e-websocket"; c.UltimoCodigo = "k7m-4q"; c.Normalizar();
        Assert.That(c.Servidor, Is.EqualTo(Protocolo.EnderecoPadrao));
        Assert.That(c.UltimoCodigo, Is.EqualTo("K7M4Q"));
        c.Servidor = " ws://127.0.0.1:8080/sala "; c.UltimoCodigo = "OI0"; c.Normalizar();
        Assert.That(c.Servidor, Is.EqualTo("ws://127.0.0.1:8080/sala"));
        Assert.That(c.UltimoCodigo, Is.Empty);
    }

    [Test]
    public void Configuracao_antiga_do_prototipo_carrega_sem_erro()
    {
        string pasta = Path.Combine(Path.GetTempPath(), "ff1-online-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pasta);
        try
        {
            string caminho = Path.Combine(pasta, "c.json");
            File.WriteAllText(caminho, """{"Online":{"NomeJogador":"X","Papel":1,"Endereco":"1.2.3.4","Porta":19797,"AtrasoEntrada":2}}""");
            ConfiguracaoUsuario lida = ArmazenamentoConfiguracao.Carregar(caminho);
            Assert.That(lida.Online.Servidor, Is.EqualTo(Protocolo.EnderecoPadrao));
        }
        finally { Directory.Delete(pasta, true); }
    }

    [Test]
    public void Endereco_da_saude_vem_do_endereco_da_sala()
    {
        Assert.That(EnderecoServidor.Saude(new Uri("wss://ff1.signa-app.net/sala")).ToString(), Is.EqualTo("https://ff1.signa-app.net/saude"));
        Assert.That(EnderecoServidor.Saude(new Uri("ws://127.0.0.1:5000/sala")).ToString(), Is.EqualTo("http://127.0.0.1:5000/saude"));
        Assert.That(EnderecoServidor.Valido("https://ff1.signa-app.net/sala"), Is.False);
        Assert.That(EnderecoServidor.Valido("wss://ff1.signa-app.net/sala"), Is.True);
    }

    [Test]
    public async Task Teste_de_conexao_usa_a_saude()
    {
        await Subir();
        ResultadoTesteServidor ok = await EnderecoServidor.TestarAsync(_ws, TimeSpan.FromSeconds(5));
        Assert.That(ok.Sucesso, Is.True, ok.Mensagem);
        Assert.That(ok.Mensagem, Does.Contain("Servidor no ar"));
        ResultadoTesteServidor invalido = await EnderecoServidor.TestarAsync("ff1.signa-app.net", TimeSpan.FromSeconds(1));
        Assert.That(invalido.Sucesso, Is.False);
        ResultadoTesteServidor fora = await EnderecoServidor.TestarAsync("ws://127.0.0.1:1/sala", TimeSpan.FromSeconds(3));
        Assert.That(fora.Sucesso, Is.False);
        Assert.That(fora.Mensagem, Does.Contain("Não foi possível falar com o servidor"));
    }

    [Test]
    public async Task Criar_e_entrar_pareiam_os_dois_com_o_mesmo_modo()
    {
        await Subir();
        (SessaoOnline a, SessaoOnline b) = await Parear();
        using (a) using (b)
        {
            Assert.That((a.Jogador, b.Jogador), Is.EqualTo((1, 2)));
            Assert.That(a.Modo, Is.EqualTo(ModoSala.Classico));
            Assert.That(b.Modo, Is.EqualTo(ModoSala.Classico));
            Assert.That(a.Cartao, Is.Null, "sala nova começa do início");
            Assert.That(b.Cartao, Is.Null);
            Assert.That(a.Codigo, Is.EqualTo(b.Codigo));
            Assert.That(a.Atraso, Is.EqualTo(b.Atraso));
        }
    }

    [Test]
    public async Task Erros_de_preparacao_vem_em_portugues()
    {
        await Subir();
        using var naoExiste = PreparacaoOnline.Entrar(_ws, "ZZZZZZZZ", () => Id);
        Esperar(naoExiste);
        Assert.That(naoExiste.Estado, Is.EqualTo(EstadoPreparacao.Falhou));
        Assert.That(naoExiste.Mensagem, Does.Contain("não existe"));

        using var codigoRuim = PreparacaoOnline.Entrar(_ws, "AB", () => Id);
        Esperar(codigoRuim);
        Assert.That(codigoRuim.Mensagem, Does.Contain("Código inválido"));

        using var a = PreparacaoOnline.CriarNova(_ws, () => Id);
        for (int i = 0; i < 500 && a.Codigo == null; i++) await Task.Delay(10);
        using var outroDisco = PreparacaoOnline.Entrar(_ws, a.Codigo!, () => Id with { Jogo = "BB22" });
        Esperar(outroDisco);
        Assert.That(outroDisco.Mensagem, Does.Contain("Discos diferentes"));
        using var outraVersao = PreparacaoOnline.Entrar(_ws, a.Codigo!, () => Id with { Programa = "outra" });
        Esperar(outraVersao);
        Assert.That(outraVersao.Mensagem, Does.Contain("Versões do programa diferentes"));

        using var semDisco = PreparacaoOnline.CriarNova(_ws,
            () => throw new FF1.Psx.Cd.DiscoNaoSuportadoException("Escolha a imagem do disco."));
        Esperar(semDisco);
        Assert.That(semDisco.Mensagem, Is.EqualTo("Escolha a imagem do disco."));

        using var fora = PreparacaoOnline.CriarNova("ws://127.0.0.1:1/sala", () => Id);
        Esperar(fora);
        Assert.That(fora.Estado, Is.EqualTo(EstadoPreparacao.Falhou));
        Assert.That(fora.Mensagem, Does.Contain("servidor"));
    }

    [Test]
    public async Task Lockstep_pelo_servidor_da_as_mesmas_entradas_aos_dois_com_o_atraso()
    {
        await Subir();
        (SessaoOnline a, SessaoOnline b) = await Parear();
        const int Quadros = 900;
        using (a) using (b)
        {
            var ja = Jogar(a, Quadros, BotoesA);
            var jb = Jogar(b, Quadros, BotoesB);
            await Task.WhenAll(ja, jb);
            Assert.That(ja.Result.Fim, Is.Null, ja.Result.Fim?.ToString());
            Assert.That(jb.Result.Fim, Is.Null, jb.Result.Fim?.ToString());
            List<(ushort P1, ushort P2)> va = ja.Result.Quadros, vb = jb.Result.Quadros;
            Assert.That(va, Is.EqualTo(vb), "os dois PCs viram entradas diferentes");
            int atraso = a.Atraso;
            for (int q = 0; q < Quadros; q++)
            {
                (ushort p1, ushort p2) esperado = q < atraso ? ((ushort)0, (ushort)0) : (BotoesA(q - atraso), BotoesB(q - atraso));
                Assert.That(va[q], Is.EqualTo(esperado), $"quadro {q}");
            }
        }
    }

    /// <summary>Um save do jogo inventado para o teste: cabeçalho "SC", fase e jogadores em +0x200.</summary>
    private static byte[] SaveDeTeste(int fase)
    {
        var dados = new byte[Protocolo.TamanhoSave];
        for (int i = 0; i < dados.Length; i++) dados[i] = (byte)(i * 13 + fase);
        dados[0] = (byte)'S'; dados[1] = (byte)'C';
        dados[ArquivoSave.InicioDados] = (byte)fase;
        dados[ArquivoSave.InicioDados + 1] = 2;
        return dados;
    }

    /// <summary>Joga os quadros e, no quadro pedido, avisa que o jogo gravou o cartão (como o Boot faz no close).</summary>
    private static Task<Exception?> JogarGravando(SessaoOnline s, int quadros, Func<long, ushort> local, long quadroDoSave, byte[] save) =>
        Task.Run(() =>
        {
            try
            {
                for (long q = 0; q < quadros; q++)
                {
                    long quadro = q;
                    s.NovoQuadro(() => local(quadro));
                    if (q == quadroDoSave) s.CartaoGravado(save);
                    s.QuadroCompleto(q + 1, false, () => 1);
                }
                return (Exception?)null;
            }
            catch (Exception ex) { return ex; }
        });

    [Test]
    public async Task Save_gravado_na_partida_vai_para_a_campanha_e_a_proxima_sala_comeca_com_ele()
    {
        await Subir();
        byte[] save = SaveDeTeste(5);
        string codigo;
        (SessaoOnline a, SessaoOnline b) = await Parear();
        using (a) using (b)
        {
            codigo = a.Codigo;
            var ja = JogarGravando(a, 400, BotoesA, 100, save);
            var jb = JogarGravando(b, 400, BotoesB, 100, save);
            await Task.WhenAll(ja, jb);
            Assert.That(ja.Result, Is.Null, ja.Result?.ToString());
            Assert.That(jb.Result, Is.Null, jb.Result?.ToString());
            Assert.That((a.SavesGuardados, b.SavesGuardados), Is.EqualTo((1, 1)), "o servidor confirmou o save aos dois");
        }

        // Quem abre a sala de novo (de qualquer PC, com o código) vê o save e começa com ele nos dois.
        ResultadoCampanha campanha = await OperacoesCampanha.AbrirAsync(_ws, CodigoSala.Formatar(codigo), Id);
        Assert.That(campanha.Erro, Is.Null);
        InfoSave info = campanha.Campanha!.Saves.Single();
        Assert.That((info.Fase, info.Jogadores, info.Origem), Is.EqualTo((5, 2, "partida")));
        (SessaoOnline a2, SessaoOnline b2) = await Parear(codigo, info.Id);
        using (a2) using (b2)
        {
            Assert.That(a2.Cartao, Is.EqualTo(save));
            Assert.That(b2.Cartao, Is.EqualTo(save));
        }

        // Enviar um save do PC e baixar uma cópia.
        ResultadoCampanha enviado = await OperacoesCampanha.EnviarSaveAsync(_ws, codigo, Id, SaveDeTeste(7));
        Assert.That(enviado.Campanha!.Saves.Select(s => s.Fase), Is.EqualTo(new[] { 7, 5 }));
        ResultadoCampanha baixado = await OperacoesCampanha.BaixarSaveAsync(_ws, codigo, Id, info.Id);
        Assert.That(Convert.FromBase64String(baixado.Baixado!.Dados), Is.EqualTo(save));
        ResultadoCampanha ruim = await OperacoesCampanha.EnviarSaveAsync(_ws, codigo, Id, new byte[10]);
        Assert.That(ruim.CodigoDoErro, Is.EqualTo(CodigoErro.SaveInvalido));
    }

    [Test]
    public async Task Dessincronia_encerra_os_dois_com_o_quadro()
    {
        await Subir();
        (SessaoOnline a, SessaoOnline b) = await Parear();
        using (a) using (b)
        {
            var ja = Jogar(a, 3000, BotoesA);
            var jb = Jogar(b, 3000, BotoesB, (q, h) => q == 90 ? h ^ 1 : h);
            await Task.WhenAll(ja, jb);
            Assert.That(ja.Result.Fim, Is.InstanceOf<SessaoOnlineEncerradaException>());
            Assert.That(jb.Result.Fim, Is.InstanceOf<SessaoOnlineEncerradaException>());
            Assert.That(a.MotivoFim, Does.Contain("quadro 90"));
            Assert.That(b.MotivoFim, Does.Contain("quadro 90"));
        }
    }

    [Test]
    public async Task Quem_fica_recebe_o_aviso_de_que_o_outro_saiu()
    {
        await Subir();
        (SessaoOnline a, SessaoOnline b) = await Parear();
        using (b)
        {
            var ja = Jogar(a, 200, BotoesA);
            var jb = Jogar(b, 100_000, BotoesB);
            await ja;
            Assert.That(ja.Result.Fim, Is.Null);
            a.Dispose();
            await jb;
            Assert.That(jb.Result.Fim, Is.InstanceOf<SessaoOnlineEncerradaException>());
            Assert.That(b.MotivoFim, Does.Contain("saiu"));
            // As entradas que o outro já tinha mandado foram usadas até o fim.
            Assert.That(jb.Result.Quadros.Count, Is.GreaterThanOrEqualTo(200));
        }
    }

    [Test]
    public async Task Sem_resposta_do_outro_a_sessao_encerra_no_tempo_limite()
    {
        await Subir();
        (SessaoOnline a, SessaoOnline b) = await Parear();
        using (a) using (b)
        {
            b.LimiteEsperaInicial = TimeSpan.FromSeconds(1);
            var jb = Jogar(b, 100, BotoesB);
            await jb;   // a nunca joga
            Assert.That(jb.Result.Fim, Is.InstanceOf<SessaoOnlineEncerradaException>());
            Assert.That(b.MotivoFim, Does.Contain("não respondeu"));
        }
    }

    private sealed class EntradasFalsas : IEntradasSincronizadas
    {
        public ushort Local;
        public int Chamadas;
        public void NovoQuadro(Func<ushort> lerLocal) { Chamadas++; Local = lerLocal(); }
        public ushort Ler(int porta) => porta == 0 ? (ushort)0x1111 : (ushort)0x2222;
    }

    [Test]
    public void Janela_online_le_as_duas_portas_do_lockstep()
    {
        var nula = new JanelaNula { Roteiro = porta => porta == 0 ? (ushort)0x0042 : (ushort)0x0099 };
        using var janela = new JanelaComRoteiro(nula, null, null);
        Assert.That(janela.ControleConectado(1), Is.False);
        var falsas = new EntradasFalsas();
        janela.Sincronizadas = falsas;
        janela.ProcessarEventos();
        Assert.That(falsas.Chamadas, Is.EqualTo(1));
        Assert.That(falsas.Local, Is.EqualTo(0x0042), "a entrada local é a da porta 0 deste PC");
        Assert.That(janela.LerBotoes(0), Is.EqualTo(0x1111));
        Assert.That(janela.LerBotoes(1), Is.EqualTo(0x2222));
        Assert.That(janela.ControleConectado(0) && janela.ControleConectado(1), Is.True);
    }

    [Test]
    public void Fluxo_da_tela_tem_abas_e_filtra_o_codigo()
    {
        var config = new ConfiguracaoOnline();
        using var fluxo = new FluxoOnline(config, () => Id);
        Assert.That(fluxo.Aba, Is.EqualTo(AbaOnline.Criar));

        // Na aba CRIAR, letras não viram código; o modo é fixo (CLÁSSICO, Fase 18) e o quadro do modo não recebe foco.
        fluxo.Teclar('K');
        Assert.That(fluxo.Codigo, Is.Empty);
        fluxo.Focar(FocoOnline.Abas);
        fluxo.Mover(1);
        Assert.That(fluxo.Foco, Is.EqualTo(FocoOnline.Botao));
        fluxo.Alternar(1);
        Assert.That(fluxo.Modo, Is.EqualTo(ModoSala.Classico));

        // Nas abas, esquerda/direita troca de aba.
        fluxo.Focar(FocoOnline.Abas);
        fluxo.Alternar(1);
        Assert.That(fluxo.Aba, Is.EqualTo(AbaOnline.Entrar));
        foreach (char c in "k0o7m1L4qXYZW") fluxo.Teclar(c);
        Assert.That(fluxo.Codigo, Is.EqualTo("K7M4QXYZ"));
        Assert.That(fluxo.Foco, Is.EqualTo(FocoOnline.Botao), "código completo leva ao botão ENTRAR");
        fluxo.Apagar();
        Assert.That(fluxo.Codigo, Is.EqualTo("K7M4QXY"));
        fluxo.Entrar();
        Assert.That(fluxo.EstadoErro, Is.True);
        Assert.That(fluxo.Preparacao, Is.Null);

        // Colar um código leva para a aba ENTRAR, de qualquer lugar.
        fluxo.TrocarAba(AbaOnline.Criar);
        fluxo.Colar(" k7m4-qxyz ");
        Assert.That(fluxo.Aba, Is.EqualTo(AbaOnline.Entrar));
        Assert.That(fluxo.Codigo, Is.EqualTo("K7M4QXYZ"));

        // Servidor: digitar, colar, inválido, DELETE volta ao padrão.
        fluxo.Focar(FocoOnline.Servidor);
        fluxo.Colar("lixo");
        Assert.That(config.Servidor, Is.EqualTo("lixo"));
        fluxo.Entrar();
        Assert.That(fluxo.Estado, Does.Contain("Endereço do servidor inválido"));
        Assert.That(fluxo.Preparacao, Is.Null);
        fluxo.RestaurarServidor();
        Assert.That(config.Servidor, Is.EqualTo(Protocolo.EnderecoPadrao));

        // A navegação dá a volta.
        fluxo.Focar(FocoOnline.Testar);
        fluxo.Mover(1);
        Assert.That(fluxo.Foco, Is.EqualTo(FocoOnline.Abas));
        Assert.That(fluxo.Voltar(), Is.True);
    }

    [Test]
    public async Task Fluxo_da_tela_cria_entra_e_entrega_as_sessoes()
    {
        await Subir();
        var configA = new ConfiguracaoOnline { Servidor = _ws, UltimoModo = ModoSala.Modificado }; // de uma versão anterior
        var configB = new ConfiguracaoOnline { Servidor = _ws };
        using var a = new FluxoOnline(configA, () => Id) { PausaAoParear = TimeSpan.Zero };
        using var b = new FluxoOnline(configB, () => Id) { PausaAoParear = TimeSpan.Zero };
        a.CriarSala();
        for (int i = 0; i < 500 && a.Preparacao?.Codigo == null; i++) { a.Atualizar(); await Task.Delay(10); }
        string codigo = a.Preparacao!.Codigo!;
        Assert.That(a.Preparacao.Estado, Is.EqualTo(EstadoPreparacao.AguardandoSegundo));
        // Contador da expiração: o servidor dos testes usa o padrão de 10 minutos.
        Assert.That(a.Preparacao.TempoRestante, Is.GreaterThan(TimeSpan.FromMinutes(9.5)).And.LessThanOrEqualTo(TimeSpan.FromMinutes(10)));
        b.TrocarAba(AbaOnline.Entrar);
        foreach (char c in codigo) b.Teclar(c);
        b.Confirmar();
        SessaoOnline? sa = null, sb = null;
        for (int i = 0; i < 500 && (sa == null || sb == null); i++)
        {
            sa ??= a.Atualizar();
            sb ??= b.Atualizar();
            await Task.Delay(10);
        }
        Assert.That(sa, Is.Not.Null);
        Assert.That(sb, Is.Not.Null);
        using (sa) using (sb)
        {
            // Fase 18: o launcher só cria salas CLÁSSICAS, mesmo com um Modificado salvo antes.
            Assert.That(sa!.Modo, Is.EqualTo(ModoSala.Classico));
            Assert.That(sb!.Modo, Is.EqualTo(ModoSala.Classico));
            Assert.That(configB.UltimoCodigo, Is.EqualTo(codigo));
        }

        // Cancelar enquanto espera o segundo jogador fecha a sala no servidor.
        a.CriarSala();
        for (int i = 0; i < 500 && a.Preparacao?.Codigo == null; i++) { a.Atualizar(); await Task.Delay(10); }
        string fechada = a.Preparacao!.Codigo!;
        Assert.That(a.Voltar(), Is.False);
        Assert.That(a.Preparacao, Is.Null);
        await Task.Delay(200);
        using var tarde = PreparacaoOnline.Entrar(_ws, fechada, () => Id);
        Esperar(tarde);
        Assert.That(tarde.Mensagem, Does.Contain("ainda não foi aberta"));
    }

    [Test]
    public void Segunda_partida_no_mesmo_processo_comeca_com_a_maquina_igual()
    {
        // A tabela de eventos da PsyQ vivia de uma partida para a outra: a segunda recebia outros números
        // de evento, que vão para a RAM do jogo, e o online dessincronizava logo no quadro 30.
        EstadosSalvos.ReiniciarMaquina();
        uint primeiro = PsyQ.OpenEvent(0xF2000003, 2, 0x1000, 0);
        Mem.W32(0x80010000, 0x12345678);
        EstadosSalvos.ReiniciarMaquina();
        uint segundo = PsyQ.OpenEvent(0xF2000003, 2, 0x1000, 0);
        Assert.That(segundo, Is.EqualTo(primeiro));
        Assert.That(Mem.U32(0x80010000), Is.Not.EqualTo(0x12345678u));
        EstadosSalvos.ReiniciarMaquina();
    }

    [Test]
    public void Identidade_inclui_as_faixas_do_disco()
    {
        byte[] exe = { 1, 2, 3 };
        var comMusica = new[] { new FF1.Psx.Cd.TrilhaCd(1, "a.bin", 0, 0, 1000), new FF1.Psx.Cd.TrilhaCd(2, "b.bin", 0, 1150, 5000) };
        var semMusica = new[] { new FF1.Psx.Cd.TrilhaCd(1, "a.bin", 0, 0, 1000) };
        Identidade a = IdentidadeLocal.Criar(exe, comMusica), b = IdentidadeLocal.Criar(exe, semMusica);
        Assert.That(a.Incompatibilidade(b), Does.StartWith("Discos diferentes"));
        Assert.That(a.Incompatibilidade(IdentidadeLocal.Criar(exe, comMusica.ToArray())), Is.Null);
    }

    [Test]
    public void Linha_de_comando_online()
    {
        Opcoes criar = Opcoes.Ler(new[] { "--online-criar", "classico", "--online-servidor", "ws://127.0.0.1:9/sala", "--sem-janela" });
        Assert.That(criar.OnlineCriar, Is.EqualTo(ModoSala.Classico));
        // Fase 18: a sala modificada está desligada nesta versão.
        Assert.That(Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--online-criar", "modificado" }))!.Message, Does.Contain("desligada"));
        Assert.That(criar.DeveAbrirLauncher, Is.False);
        Opcoes entrar = Opcoes.Ler(new[] { "--online-entrar", "k7m4-qxyz" });
        Assert.That(entrar.OnlineEntrar, Is.EqualTo("K7M4QXYZ"));
        Assert.That(entrar.DeveAbrirLauncher, Is.False);
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--online-entrar", "OI" }));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--online-criar", "classico", "--online-entrar", "K7M4QXYZ" }));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--online-criar", "classico", "--modo", "hibrido" }));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--online-criar", "outro" }));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--online-criar", "classico", "--online-servidor", "http://x" }));
    }
}
