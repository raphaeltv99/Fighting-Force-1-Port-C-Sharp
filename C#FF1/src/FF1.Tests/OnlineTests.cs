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
        Assert.That(c.Servidor, Is.EqualTo("wss://ff1.raphaeldev.tech/sala"));
        c.Servidor = "http://nao-e-websocket"; c.UltimoCodigo = "k7m-4q"; c.Normalizar();
        Assert.That(c.Servidor, Is.EqualTo(Protocolo.EnderecoPadrao));
        Assert.That(c.UltimoCodigo, Is.EqualTo("K7M4Q"));
        c.Servidor = "wss://ff1.signa-app.net/sala"; c.Normalizar();
        Assert.That(c.Servidor, Is.EqualTo(Protocolo.EnderecoPadrao), "o endereço padrão antigo passa para o domínio novo");
        c.Servidor = "ws://127.0.0.1:18080/sala"; c.Normalizar();
        Assert.That(c.Servidor, Is.EqualTo("ws://127.0.0.1:18080/sala"), "um servidor próprio fica como está");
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
        Assert.That(EnderecoServidor.Saude(new Uri("wss://ff1.raphaeldev.tech/sala")).ToString(), Is.EqualTo("https://ff1.raphaeldev.tech/saude"));
        Assert.That(EnderecoServidor.Saude(new Uri("ws://127.0.0.1:5000/sala")).ToString(), Is.EqualTo("http://127.0.0.1:5000/saude"));
        Assert.That(EnderecoServidor.Valido("https://ff1.raphaeldev.tech/sala"), Is.False);
        Assert.That(EnderecoServidor.Valido("wss://ff1.raphaeldev.tech/sala"), Is.True);
    }

    [Test]
    public async Task Teste_de_conexao_usa_a_saude()
    {
        await Subir();
        ResultadoTesteServidor ok = await EnderecoServidor.TestarAsync(_ws, TimeSpan.FromSeconds(5));
        Assert.That(ok.Sucesso, Is.True, ok.Mensagem);
        Assert.That(ok.Mensagem, Does.Contain("Servidor no ar"));
        ResultadoTesteServidor invalido = await EnderecoServidor.TestarAsync("ff1.raphaeldev.tech", TimeSpan.FromSeconds(1));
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
        Assert.That((fluxo.Aba, fluxo.Etapa, fluxo.Modo), Is.EqualTo((AbaOnline.Criar, EtapaOnline.Inicio, ModoSala.Classico)));

        // Na aba CRIAR / ABRIR o código também é digitado (para abrir uma sala existente).
        foreach (char c in "k0o7m1L4qXYZW") fluxo.Teclar(c);
        Assert.That(fluxo.Codigo, Is.EqualTo("K7M4QXYZ"), "sem 0/O/1/I/L e no máximo 8");
        Assert.That(fluxo.Foco, Is.EqualTo(FocoOnline.Opcao), "na aba CRIAR, ENTER no código abre a sala");
        fluxo.Apagar();
        Assert.That(fluxo.Codigo, Is.EqualTo("K7M4QXY"));
        fluxo.AbrirExistente();
        Assert.That((fluxo.EstadoErro, fluxo.Ocupado), Is.EqualTo((true, false)), "código incompleto não vai ao servidor");

        // Nas abas, esquerda/direita troca de aba; na CONECTAR o código completo leva ao botão.
        fluxo.Focar(FocoOnline.Abas);
        fluxo.Alternar(1);
        Assert.That(fluxo.Aba, Is.EqualTo(AbaOnline.Entrar));
        fluxo.Colar(" k7m4-qxyz ");
        Assert.That((fluxo.Codigo, fluxo.Foco), Is.EqualTo(("K7M4QXYZ", FocoOnline.Botao)));

        // Servidor: digitar, colar, inválido, DELETE volta ao padrão.
        fluxo.Focar(FocoOnline.Servidor);
        fluxo.Colar("lixo");
        Assert.That(config.Servidor, Is.EqualTo("lixo"));
        fluxo.Entrar();
        Assert.That(fluxo.Estado, Does.Contain("Endereço do servidor inválido"));
        Assert.That(fluxo.Preparacao, Is.Null);
        fluxo.RestaurarServidor();
        Assert.That(config.Servidor, Is.EqualTo(Protocolo.EnderecoPadrao));

        // T18.8: SEU NOME (aparece no painel do servidor), com espaço e acento, no máximo 24.
        fluxo.Focar(FocoOnline.Nome);
        foreach (char c in "Alana Mc'Grath") fluxo.Teclar(c);
        fluxo.Apagar();
        Assert.That(config.Nome, Is.EqualTo("Alana Mc'Grat"));
        fluxo.Colar(new string('é', 40));
        Assert.That(config.Nome, Has.Length.EqualTo(ConfiguracaoOnline.TamanhoMaximoNome));
        Assert.That(fluxo.Codigo, Is.EqualTo("K7M4QXYZ"), "digitar o nome não mexe no código");

        // A navegação dá a volta.
        fluxo.Focar(FocoOnline.Nome);
        fluxo.Mover(1);
        Assert.That(fluxo.Foco, Is.EqualTo(FocoOnline.Abas));
        Assert.That(fluxo.Voltar(), Is.True);
    }

    /// <summary>Perfil de saves, salas.txt e nomes de fase de mentira numa pasta do teste.</summary>
    private ContextoOnlineLocal Local(string nome) =>
        new(new ConfiguracaoSaves { PastaRaiz = Path.Combine(_dados, nome, "saves") }, Path.Combine(_dados, nome, "salas.txt"),
            () => Enumerable.Range(0, 26).Select(i => i == 5 ? "HIGH STREET LEVEL" : $"FASE{i} LEVEL").ToArray());

    private static async Task<SessaoOnline?[]> AtePararem(params FluxoOnline[] fluxos)
    {
        var sessoes = new SessaoOnline?[fluxos.Length];
        for (int i = 0; i < 500 && sessoes.Any(s => s == null); i++)
        {
            for (int j = 0; j < fluxos.Length; j++) sessoes[j] ??= fluxos[j].Atualizar();
            await Task.Delay(10);
        }
        return sessoes;
    }

    [Test]
    public async Task Fluxo_da_tela_cria_a_sala_lista_os_saves_e_quem_conecta_so_conecta()
    {
        await Subir();
        ContextoOnlineLocal localA = Local("a"), localB = Local("b");
        var configA = new ConfiguracaoOnline { Servidor = _ws, UltimoModo = ModoSala.Modificado }; // de uma versão anterior
        var configB = new ConfiguracaoOnline { Servidor = _ws };
        using var a = new FluxoOnline(configA, () => Id, null, localA) { PausaAoParear = TimeSpan.Zero };
        using var b = new FluxoOnline(configB, () => Id, null, localB) { PausaAoParear = TimeSpan.Zero };

        // CRIAR SALA NOVA: o servidor gera o código e a lista abre com "Começar do início".
        a.Focar(FocoOnline.Botao);
        a.Confirmar();
        Assert.That(a.EsperarOperacao(TimeSpan.FromSeconds(10)), Is.True);
        Assert.That(a.Etapa, Is.EqualTo(EtapaOnline.Campanha), a.Estado);
        string codigo = a.Campanha!.Codigo;
        Assert.Multiple(() =>
        {
            Assert.That(a.Campanha.Nova, Is.True);
            Assert.That(a.LinhasDaCampanha(), Is.EqualTo(new[] { "COMEÇAR DO INÍCIO" }));
            Assert.That(a.Estado, Does.Contain(CodigoSala.Formatar(codigo)));
            Assert.That(File.ReadAllText(localA.ArquivoSalas), Does.Contain(CodigoSala.Formatar(codigo)).And.Contain("criei"));
        });

        // ENVIAR SAVE DESTE PC: o cartão 1 do perfil vai para a campanha e aparece com o nome da fase.
        a.EnviarSaveDestePc();
        Assert.That(a.Estado, Does.Contain("Não há save"), "perfil sem save");
        Directory.CreateDirectory(Path.GetDirectoryName(localA.CaminhoSaveDoPc)!);
        File.WriteAllBytes(localA.CaminhoSaveDoPc, SaveDeTeste(5));
        a.EnviarSaveDestePc();
        Assert.That(a.EsperarOperacao(TimeSpan.FromSeconds(10)), Is.True);
        Assert.That(a.LinhasDaCampanha(), Has.Length.EqualTo(2));
        Assert.That(a.LinhasDaCampanha()[1], Does.StartWith("HIGH STREET").And.Contain("2 JOGADORES").And.Contain("enviado"));
        Assert.That(a.Selecionado, Is.EqualTo(1));

        // BAIXAR CÓPIA: vai para o perfil Online-CODIGO, cartão 1.
        a.BaixarCopia();
        Assert.That(a.EsperarOperacao(TimeSpan.FromSeconds(10)), Is.True);
        string copia = Path.Combine(localA.Saves.PastaRaiz, "Online-" + codigo, "bu00", ArquivoSave.Nome);
        Assert.That(File.ReadAllBytes(copia), Is.EqualTo(SaveDeTeste(5)), a.Estado);

        // CRIAR SALA com o save escolhido: a sala espera o segundo jogador.
        a.Confirmar();
        for (int i = 0; i < 500 && a.Preparacao?.Codigo == null; i++) { a.Atualizar(); await Task.Delay(10); }
        Assert.That(a.Preparacao!.Estado, Is.EqualTo(EstadoPreparacao.AguardandoSegundo));
        // Contador da sala aberta: o servidor dos testes usa o padrão de 10 minutos.
        Assert.That(a.Preparacao.TempoRestante, Is.GreaterThan(TimeSpan.FromMinutes(9.5)).And.LessThanOrEqualTo(TimeSpan.FromMinutes(10)));

        // Outro PC que abre a mesma sala agora é avisado e convidado a CONECTAR.
        using (var c = new FluxoOnline(new ConfiguracaoOnline { Servidor = _ws }, () => Id, null, Local("c")))
        {
            c.UsarCodigo(codigo);
            c.Confirmar();
            Assert.That(c.EsperarOperacao(TimeSpan.FromSeconds(10)), Is.True);
            Assert.That(c.Campanha!.SalaAberta, Is.True);
            Assert.That(c.Estado, Does.Contain("CONECTAR"));
        }

        // Quem conecta só digita o código: não vê a lista de saves.
        b.TrocarAba(AbaOnline.Entrar);
        foreach (char ch in CodigoSala.Formatar(codigo)) b.Teclar(ch);
        b.Confirmar();
        Assert.That(b.Etapa, Is.EqualTo(EtapaOnline.Inicio));
        SessaoOnline?[] sessoes = await AtePararem(a, b);
        Assert.That(sessoes, Has.All.Not.Null);
        using (sessoes[0]) using (sessoes[1])
        {
            Assert.That(sessoes[0]!.Modo, Is.EqualTo(ModoSala.Classico), "o launcher só cria salas CLÁSSICAS");
            Assert.That(sessoes[0]!.Cartao, Is.EqualTo(SaveDeTeste(5)));
            Assert.That(sessoes[1]!.Cartao, Is.EqualTo(SaveDeTeste(5)));
            Assert.That(configB.UltimoCodigo, Is.EqualTo(codigo));
            Assert.That(File.ReadAllText(localB.ArquivoSalas), Does.Contain(CodigoSala.Formatar(codigo)).And.Contain("conectei"));
        }

        // As salas recentes saem do salas.txt.
        using var depois = new FluxoOnline(new ConfiguracaoOnline { Servidor = _ws }, () => Id, null, localA);
        Assert.That(depois.Recentes.Select(r => r.Codigo), Is.EqualTo(new[] { codigo }));

        // Cancelar enquanto espera o segundo jogador fecha a sala no servidor.
        a.Confirmar();
        Assert.That(a.EsperarOperacao(TimeSpan.FromSeconds(10)), Is.True);
        a.Confirmar();
        for (int i = 0; i < 500 && a.Preparacao?.Codigo == null; i++) { a.Atualizar(); await Task.Delay(10); }
        Assert.That(a.Voltar(), Is.False);
        Assert.That(a.Preparacao, Is.Null);
        await Task.Delay(200);
        using var tarde = PreparacaoOnline.Entrar(_ws, codigo, () => Id);
        Esperar(tarde);
        Assert.That(tarde.Mensagem, Does.Contain("ainda não foi aberta"));
    }

    [Test]
    public void Aviso_de_expiracao_aparece_no_ultimo_mes_e_os_nomes_das_fases_vem_do_disco()
    {
        var hoje = new DateTime(2027, 5, 10, 12, 0, 0, DateTimeKind.Utc);
        using var fluxo = new FluxoOnline(new ConfiguracaoOnline(), () => Id) { Agora = () => hoje };
        var info = new InfoSave("x", hoje.AddMonths(-5), 5, 2, "partida");
        Assert.That(fluxo.AvisoExpiracao(new Campanha("K7P2XM4Q", new[] { info }, hoje.AddDays(40), false, false, false)), Is.Null);
        Assert.That(fluxo.AvisoExpiracao(new Campanha("K7P2XM4Q", new[] { info }, hoje.AddDays(12), false, false, false)), Does.Contain("12 dia"));
        Assert.That(fluxo.AvisoExpiracao(new Campanha("K7P2XM4Q", Array.Empty<InfoSave>(), hoje.AddDays(2), false, false, false)), Is.Null, "sem saves, nada a perder");

        string[] nomes = NomesFases.Ler(File.ReadAllBytes(CarregadorExeTests.CaminhoGameExe()));
        Assert.That(nomes, Has.Length.EqualTo(26));
        Assert.That(NomesFases.Curto(nomes, 5), Is.EqualTo("High Street"));
        Assert.That(NomesFases.Curto(nomes, 99), Is.EqualTo("FASE 99"));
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
