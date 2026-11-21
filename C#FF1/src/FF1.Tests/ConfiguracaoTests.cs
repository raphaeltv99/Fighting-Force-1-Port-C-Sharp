using FF1.App;
using FF1.Psx;
using Raylib_cs;

namespace FF1.Tests;

[TestFixture]
public sealed class ConfiguracaoTests
{
    private string _pasta = null!;

    [SetUp]
    public void Preparar()
    {
        _pasta = Path.Combine(Path.GetTempPath(), "ff1_config_testes", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_pasta);
    }

    [TearDown]
    public void Limpar()
    {
        if (Directory.Exists(_pasta))
            Directory.Delete(_pasta, true);
    }

    [Test]
    public void Salva_e_carrega_configuracao_versionada()
    {
        string caminho = Path.Combine(_pasta, "configuracao.json");
        var original = new ConfiguracaoUsuario { UltimaSecao = "Vídeo" };
        original.Controles.Jogador1.Teclas[BotaoPs1.X] = (int)KeyboardKey.Space;

        ArmazenamentoConfiguracao.Salvar(caminho, original);
        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual));
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Vídeo"));
            Assert.That(carregada.Controles.Jogador1.Teclas[BotaoPs1.X], Is.EqualTo((int)KeyboardKey.Space));
            Assert.That(File.Exists(caminho + ".tmp"), Is.False);
        });
    }

    [Test]
    public void Configuracao_corrompida_e_preservada_e_recupera_padrao()
    {
        string caminho = Path.Combine(_pasta, "configuracao.json");
        File.WriteAllText(caminho, "{ isto não é json");

        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Jogar"));
            Assert.That(File.Exists(caminho), Is.False);
            Assert.That(File.Exists(caminho + ".corrompido"), Is.True);
        });
    }

    [Test]
    public void Configuracao_antiga_e_normalizada_para_versao_atual()
    {
        string caminho = Path.Combine(_pasta, "configuracao.json");
        File.WriteAllText(caminho, "{\"Versao\":0,\"UltimaSecao\":\"\"}");

        ConfiguracaoUsuario carregada = ArmazenamentoConfiguracao.Carregar(caminho);

        Assert.Multiple(() =>
        {
            Assert.That(carregada.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual));
            Assert.That(carregada.UltimaSecao, Is.EqualTo("Jogar"));
        });
    }

    [Test]
    public void Modos_automatizados_nao_abrem_launcher()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Opcoes.Ler(new[] { "--sem-janela" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(new[] { "--quadros", "1" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(new[] { "--entrada", "teste.txt" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(new[] { "--sem-launcher" }).DeveAbrirLauncher, Is.False);
            Assert.That(Opcoes.Ler(Array.Empty<string>()).DeveAbrirLauncher, Is.True);
        });
    }

    [Test]
    public void Modo_padrao_e_nativo_e_hibrido_continua_disponivel()
    {
        // T11.6: o nativo é o padrão (launcher e linha de comando); o híbrido fica para diagnóstico.
        Assert.Multiple(() =>
        {
            Assert.That(Opcoes.Ler(Array.Empty<string>()).Modo, Is.EqualTo("nativo"));
            Assert.That(Opcoes.Ler(new[] { "--sem-janela" }).Modo, Is.EqualTo("nativo"));
            Assert.That(Opcoes.Ler(new[] { "--modo", "hibrido" }).Modo, Is.EqualTo("hibrido"));
            Assert.That(Opcoes.Ler(new[] { "--modo", "NATIVO" }).Modo, Is.EqualTo("nativo"));
            Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--modo", "outro" }));
        });
    }

    [Test]
    public void Mapeamento_combina_teclado_gamepad_e_analogico_na_mascara_ps1()
    {
        ConfiguracaoJogador jogador = ConfiguracaoJogador.Padrao(0);
        int teclaCima = jogador.Teclas[BotaoPs1.Cima];
        int botaoCirculo = jogador.BotoesGamepad[BotaoPs1.Circulo];

        ushort mascara = MapeadorControles.Ler(jogador, true,
            tecla => tecla == teclaCima,
            botao => botao == botaoCirculo,
            eixoX: -0.8f,
            eixoY: 0);

        ushort esperado = (ushort)((1 << (int)BotaoPs1.Cima)
            | (1 << (int)BotaoPs1.Circulo)
            | (1 << (int)BotaoPs1.Esquerda));
        Assert.That(mascara, Is.EqualTo(esperado));
    }

    [Test]
    public void Tela_video_tem_uma_descricao_ascii_por_opcao()
    {
        Assert.That(EditorVideoRaylib.Descricoes, Has.Length.EqualTo(16)); // T12.7 widescreen, T12.8 60 FPS
        Assert.That(EditorVideoRaylib.Descricoes, Has.All.Matches<string>(d => d.Length > 0 && d.All(c => c < 128)),
            "a fonte padrão do Raylib só desenha ASCII");
    }

    [Test]
    public void Esc_do_teclado_e_start_do_jogador_1_e_nao_afeta_o_jogador_2_nem_so_gamepad()
    {
        ushort start = (ushort)(1 << (int)BotaoPs1.Start);
        ConfiguracaoJogador jogador1 = ConfiguracaoJogador.Padrao(0);
        ConfiguracaoJogador jogador2 = ConfiguracaoJogador.Padrao(1);
        Assert.Multiple(() =>
        {
            Assert.That(MapeadorControles.AplicarEscComoStart(0, 0, jogador1, true), Is.EqualTo(start));
            Assert.That(MapeadorControles.AplicarEscComoStart(0, 0, jogador1, false), Is.Zero);
            Assert.That(MapeadorControles.AplicarEscComoStart(0, 1, jogador2, true), Is.Zero);
        });
        jogador1.Fonte = FonteEntrada.Gamepad;
        Assert.That(MapeadorControles.AplicarEscComoStart(0, 0, jogador1, true), Is.Zero);
    }

    [Test]
    public void Conflitos_ignoram_tecla_nula_e_detectam_duplicata_real()
    {
        ConfiguracaoJogador jogador = ConfiguracaoJogador.Padrao(0);
        jogador.Teclas[BotaoPs1.X] = (int)KeyboardKey.Space;
        jogador.Teclas[BotaoPs1.Circulo] = (int)KeyboardKey.Space;

        IReadOnlySet<BotaoPs1> conflitos = jogador.ConflitosTeclado();

        Assert.That(conflitos, Is.EquivalentTo(new[] { BotaoPs1.X, BotaoPs1.Circulo }));
    }

    [Test]
    public void Fonte_gamepad_exige_conexao_e_teclado_nao()
    {
        ConfiguracaoJogador jogador = ConfiguracaoJogador.Padrao(1);
        Assert.That(MapeadorControles.ControleDisponivel(jogador, false), Is.False);
        jogador.Fonte = FonteEntrada.Teclado;
        Assert.That(MapeadorControles.ControleDisponivel(jogador, false), Is.True);
    }

    [Test]
    public void Video_invalido_e_normalizado_e_persistido()
    {
        string caminho = Path.Combine(_pasta, "video.json");
        var config = new ConfiguracaoUsuario();
        config.Video.Largura = 10; config.Video.Altura = 99999; config.Video.LimiteFps = 17;
        config.Video.Filtro = FiltroVideo.Bilinear;
        ArmazenamentoConfiguracao.Salvar(caminho, config);
        ConfiguracaoUsuario lida = ArmazenamentoConfiguracao.Carregar(caminho);
        Assert.Multiple(() => { Assert.That(lida.Video.Largura, Is.EqualTo(640)); Assert.That(lida.Video.Altura, Is.EqualTo(4320)); Assert.That(lida.Video.LimiteFps, Is.EqualTo(60)); Assert.That(lida.Video.Filtro, Is.EqualTo(FiltroVideo.Bilinear)); });
    }

    [Test]
    public void Destino_padrao_preserva_4_por_3_e_esticar_ocupa_tela()
    {
        var video = new ConfiguracaoVideo();
        Rectangle fiel = ApresentacaoVideo.CalcularDestino(1920, 1080, video);
        video.Proporcao = ProporcaoVideo.Esticar;
        Rectangle esticado = ApresentacaoVideo.CalcularDestino(1920, 1080, video);
        Assert.Multiple(() => { Assert.That(fiel.Width / fiel.Height, Is.EqualTo(4f / 3f).Within(0.001)); Assert.That(fiel.X, Is.GreaterThan(0)); Assert.That(esticado.Width, Is.EqualTo(1920)); Assert.That(esticado.Height, Is.EqualTo(1080)); });
    }

    [Test]
    public void Escala_inteira_usa_multiplos_da_imagem_logica()
    {
        var video = new ConfiguracaoVideo { EscalaInteira = true };
        Rectangle destino = ApresentacaoVideo.CalcularDestino(1919, 1079, video);
        Assert.Multiple(() => { Assert.That(destino.Width % 320, Is.Zero); Assert.That(destino.Height % 240, Is.Zero); });
    }

    [Test]
    public void Perfis_de_save_criam_duplicam_exportam_e_importam()
    {
        var saves = new ConfiguracaoSaves { PastaRaiz = Path.Combine(_pasta, "raiz"), PerfilAtivo = "A" };
        string a = GerenciadorSaves.CriarPerfil(saves, "A");
        File.WriteAllBytes(Path.Combine(a, "bu00", "save.bin"), new byte[] { 1, 2, 3 });
        GerenciadorSaves.DuplicarPerfil(saves, "A", "B");
        string zip = GerenciadorSaves.ExportarPerfil(saves, "B", Path.Combine(_pasta, "B.ff1save"));
        GerenciadorSaves.ImportarPerfil(saves, zip, "C", false);
        Assert.That(File.ReadAllBytes(Path.Combine(saves.PastaRaiz, "C", "bu00", "save.bin")), Is.EqualTo(new byte[] { 1, 2, 3 }));
    }

    [Test]
    public void Save_rejeita_escape_da_raiz_e_exige_confirmacao_para_sobrescrever()
    {
        var saves = new ConfiguracaoSaves { PastaRaiz = Path.Combine(_pasta, "raiz") };
        Assert.Throws<ArgumentException>(() => GerenciadorSaves.CriarPerfil(saves, ".."));
        GerenciadorSaves.CriarPerfil(saves, "A");
        string vazio = Path.Combine(_pasta, "vazio"); Directory.CreateDirectory(vazio);
        string zip = Path.Combine(_pasta, "vazio.zip"); System.IO.Compression.ZipFile.CreateFromDirectory(vazio, zip);
        Assert.Throws<IOException>(() => GerenciadorSaves.ImportarPerfil(saves, zip, "A", false));
    }

    [TestCase("", 19797)] [TestCase("host com espaço", 19797)] [TestCase("localhost", 0)] [TestCase("127.0.0.1", 65536)]
    public void Diagnostico_rejeita_endereco_ou_porta_invalidos(string endereco, int porta) =>
        Assert.That(DiagnosticoRede.Validar(endereco, porta, out _), Is.False);

    [Test]
    public async Task Diagnostico_conecta_localmente_e_pode_ser_cancelado()
    {
        var servidor = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); servidor.Start();
        int porta = ((System.Net.IPEndPoint)servidor.LocalEndpoint).Port;
        try { ResultadoDiagnostico resultado = await DiagnosticoRede.TestarAsync("127.0.0.1", porta, TimeSpan.FromSeconds(2)); Assert.That(resultado.Sucesso, Is.True); }
        finally { servidor.Stop(); }
        using var cts = new CancellationTokenSource(); cts.Cancel();
        ResultadoDiagnostico cancelado = await DiagnosticoRede.TestarAsync("10.255.255.1", 9, TimeSpan.FromSeconds(5), cts.Token);
        Assert.That(cancelado.Mensagem, Is.EqualTo("Teste cancelado."));
    }

    [Test]
    public void Acessibilidade_e_normalizada_e_persistida()
    {
        string caminho = Path.Combine(_pasta, "acessibilidade.json"); var c = new ConfiguracaoUsuario { AltoContraste = true, ReduzirMovimento = true, EscalaInterface = 9 };
        ArmazenamentoConfiguracao.Salvar(caminho, c); ConfiguracaoUsuario lida = ArmazenamentoConfiguracao.Carregar(caminho);
        Assert.Multiple(() => { Assert.That(lida.AltoContraste, Is.True); Assert.That(lida.ReduzirMovimento, Is.True); Assert.That(lida.EscalaInterface, Is.EqualTo(1.5f)); Assert.That(lida.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual)); });
    }

    [Test]
    public void Diagnostico_informa_dados_ausentes_e_confirma_acesso_ao_save()
    {
        var c = new ConfiguracaoUsuario(); c.Saves.PastaRaiz = Path.Combine(_pasta, "saves"); c.Saves.PerfilAtivo = "Teste";
        IReadOnlyList<ItemDiagnostico> itens = DiagnosticoSistema.Coletar(c, Path.Combine(_pasta, "dados-ausentes"));
        Assert.Multiple(() => { Assert.That(itens.Single(i => i.Nome == "Imagem do disco").Ok, Is.False); Assert.That(itens.Single(i => i.Nome == "Saves").Ok, Is.True); });

        // T13.1: com a imagem real, o GAME.EXE é lido e conferido dentro do disco.
        string dadosReais = Path.GetDirectoryName(CdTests.CaminhoDisc01())!;
        IReadOnlyList<ItemDiagnostico> reais = DiagnosticoSistema.Coletar(c, dadosReais);
        Assert.That(reais.Single(i => i.Nome == "GAME.EXE (no disco)").Ok, Is.True);
    }

    [Test]
    public void Fechar_janela_sinaliza_retorno_sem_encerrar_processo()
    {
        IJanela anterior = Plataforma.Janela; bool velocidade = Plataforma.VelocidadeMaxima;
        try { Plataforma.Janela = new JanelaFechada(); Plataforma.VelocidadeMaxima = true; Assert.Throws<JanelaFechadaException>(() => PsyQ.InterrupcaoVBlank()); }
        finally { Plataforma.Janela = anterior; Plataforma.VelocidadeMaxima = velocidade; }
    }

    [Test]
    public void Escape_que_fecha_subtela_nao_fecha_launcher()
    {
        var guarda = new GuardaEscapeLauncher(); guarda.Bloquear();
        Assert.That(guarda.DeveSair(true), Is.False);
        guarda.Atualizar(false); Assert.That(guarda.DeveSair(true), Is.False);
        guarda.Atualizar(true); Assert.That(guarda.DeveSair(true), Is.True);
    }

    [Test]
    public void Filtro_bicubico_sobrevive_a_persistencia()
    {
        string caminho = Path.Combine(_pasta, "bicubico.json"); var c = new ConfiguracaoUsuario(); c.Video.Filtro = FiltroVideo.Bicubico;
        ArmazenamentoConfiguracao.Salvar(caminho, c);
        Assert.That(ArmazenamentoConfiguracao.Carregar(caminho).Video.Filtro, Is.EqualTo(FiltroVideo.Bicubico));
    }

    [Test]
    public void Filtro_fxaa_sobrevive_a_persistencia()
    {
        string caminho = Path.Combine(_pasta, "fxaa.json");
        var c = new ConfiguracaoUsuario(); c.Video.Filtro = FiltroVideo.Fxaa;
        ArmazenamentoConfiguracao.Salvar(caminho, c);
        Assert.That(ArmazenamentoConfiguracao.Carregar(caminho).Video.Filtro, Is.EqualTo(FiltroVideo.Fxaa));
        Opcoes opcoes = Opcoes.Ler(new[] { "--sem-janela", "--filtro-video", "fxaa" });
        opcoes.AplicarConfiguracao(c);
        Assert.That(c.Video.Filtro, Is.EqualTo(FiltroVideo.Fxaa));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--filtro-video", "ruim" }));
    }

    [Test]
    public void Escala_interna_e_limitada_e_argumento_explicito_tem_precedencia()
    {
        // T12.9 (pedido do usuário): até 8x com a placa de vídeo (padrão); com o renderizador CPU, até 4x.
        var c = new ConfiguracaoUsuario(); c.Video.EscalaInterna = 99; c.Normalizar();
        Assert.That(c.Video.EscalaInterna, Is.EqualTo(8));
        c.Video.RenderizadorModerno = false; c.Normalizar();
        Assert.That(c.Video.EscalaInterna, Is.EqualTo(4), "a CPU fica limitada a 4x");
        c.Video.RenderizadorModerno = true;
        Opcoes opcoes = Opcoes.Ler(new[] { "--sem-janela", "--escala-interna", "3" });
        opcoes.AplicarConfiguracao(c);
        Assert.That(c.Video.EscalaInterna, Is.EqualTo(3));
        Opcoes oito = Opcoes.Ler(new[] { "--sem-janela", "--escala-interna", "8" });
        oito.AplicarConfiguracao(c);
        Assert.That(c.Video.EscalaInterna, Is.EqualTo(8));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--escala-interna", "9" }));
        FF1.Psx.Gpu.ConfigurarEscalaInterna(12);
        Assert.That(FF1.Psx.Gpu.EscalaInterna, Is.EqualTo(FF1.Psx.Gpu.EscalaInternaMaxima));
        FF1.Psx.Gpu.ConfigurarEscalaInterna(1);
    }

    [Test]
    public void Geometria_precisa_e_opcional_persistente_e_exige_escala_2x()
    {
        // T12.1: desligada por padrão; persiste; ligada em 1x sobe para 2x; --geometria-precisa força.
        string caminho = Path.Combine(_pasta, "geometria.json");
        var configuracao = new ConfiguracaoUsuario();
        Assert.That(configuracao.Video.GeometriaPrecisa, Is.False);
        configuracao.Video.GeometriaPrecisa = true;
        configuracao.Video.EscalaInterna = 1;
        configuracao.Video.Normalizar();
        Assert.That(configuracao.Video.EscalaInterna, Is.EqualTo(2));
        ArmazenamentoConfiguracao.Salvar(caminho, configuracao);
        Assert.That(ArmazenamentoConfiguracao.Carregar(caminho).Video.GeometriaPrecisa, Is.True);

        var limpa = new ConfiguracaoUsuario();
        Opcoes.Ler(new[] { "--sem-janela", "--geometria-precisa" }).AplicarConfiguracao(limpa);
        Assert.Multiple(() =>
        {
            Assert.That(limpa.Video.GeometriaPrecisa, Is.True);
            Assert.That(limpa.Video.EscalaInterna, Is.EqualTo(2));
        });
    }

    [Test]
    public void Texturas_em_perspectiva_sao_opcionais_persistentes_e_ligam_a_geometria_precisa()
    {
        // T12.2: desligadas por padrão; persistem; dependem da geometria precisa (que exige 2x).
        string caminho = Path.Combine(_pasta, "perspectiva.json");
        var configuracao = new ConfiguracaoUsuario();
        Assert.That(configuracao.Video.TexturasPerspectiva, Is.False);
        configuracao.Video.TexturasPerspectiva = true;
        configuracao.Video.Normalizar();
        Assert.Multiple(() =>
        {
            Assert.That(configuracao.Video.GeometriaPrecisa, Is.True);
            Assert.That(configuracao.Video.EscalaInterna, Is.EqualTo(2));
        });
        ArmazenamentoConfiguracao.Salvar(caminho, configuracao);
        Assert.That(ArmazenamentoConfiguracao.Carregar(caminho).Video.TexturasPerspectiva, Is.True);

        var limpa = new ConfiguracaoUsuario();
        Opcoes.Ler(new[] { "--sem-janela", "--texturas-perspectiva" }).AplicarConfiguracao(limpa);
        Assert.Multiple(() =>
        {
            Assert.That(limpa.Video.TexturasPerspectiva, Is.True);
            Assert.That(limpa.Video.GeometriaPrecisa, Is.True);
            Assert.That(limpa.Video.EscalaInterna, Is.EqualTo(2));
        });
    }

    [Test]
    public void Save_states_sao_opcionais_persistentes_com_teclas_e_espacos_validados()
    {
        // T12.4: desligados por padrão; teclas F5/F8 e F6/F7; espaços 1..9; persistem.
        string caminho = Path.Combine(_pasta, "estados.json");
        var configuracao = new ConfiguracaoUsuario();
        Assert.Multiple(() =>
        {
            Assert.That(configuracao.Saves.EstadosAtivos, Is.False);
            Assert.That(configuracao.Saves.TeclaSalvarEstado, Is.EqualTo("F5"));
            Assert.That(configuracao.Saves.TeclaCarregarEstado, Is.EqualTo("F8"));
        });
        configuracao.Saves.EstadosAtivos = true;
        configuracao.Saves.EspacoEstado = 42;
        configuracao.Saves.TeclaSalvarEstado = "tecla-inexistente";
        configuracao.Saves.TeclaCarregarEstado = "f9";
        configuracao.Normalizar();
        Assert.Multiple(() =>
        {
            Assert.That(configuracao.Saves.EspacoEstado, Is.EqualTo(ConfiguracaoSaves.EspacosEstado));
            Assert.That(configuracao.Saves.TeclaSalvarEstado, Is.EqualTo("F5"));
            Assert.That(configuracao.Saves.TeclaCarregarEstado, Is.EqualTo("F9"));
            Assert.That(configuracao.Saves.CaminhoEstado(3), Does.EndWith(Path.Combine("estados", "estado3.ff1estado")));
        });
        ArmazenamentoConfiguracao.Salvar(caminho, configuracao);
        var lida = ArmazenamentoConfiguracao.Carregar(caminho);
        Assert.That(lida.Saves.EstadosAtivos, Is.True);
        Assert.That(lida.Saves.TeclaCarregarEstado, Is.EqualTo("F9"));

        var opcoes = Opcoes.Ler(new[] { "--sem-janela", "--salvar-estado", "100:a.ff1estado", "--carregar-estado", @"200:C:\x\b.ff1estado" });
        Assert.That(opcoes.PedidosEstado, Has.Count.EqualTo(2));
        Assert.That(opcoes.PedidosEstado[1].Quadro, Is.EqualTo(200));
        Assert.That(opcoes.PedidosEstado[1].Caminho, Is.EqualTo(@"C:\x\b.ff1estado"));
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--sem-janela", "--salvar-estado", "abc" }));
    }

    [Test]
    public void Renderizador_gpu_e_padrao_persistente_e_pode_ser_forcado_na_linha_de_comando()
    {
        // T12.6 (pedido do usuário): a placa de vídeo é o padrão; a CPU continua escolhível e persistente.
        string caminho = Path.Combine(_pasta, "gpu.json");
        var configuracao = new ConfiguracaoUsuario();
        Assert.That(configuracao.Video.RenderizadorModerno, Is.True);
        configuracao.Video.RenderizadorModerno = false;
        ArmazenamentoConfiguracao.Salvar(caminho, configuracao);
        Assert.That(ArmazenamentoConfiguracao.Carregar(caminho).Video.RenderizadorModerno, Is.False);

        // Configuração antiga (versão 2, CPU) migra para a placa de vídeo uma única vez.
        var antiga = new ConfiguracaoUsuario { Versao = 2 };
        antiga.Video.RenderizadorModerno = false;
        antiga.Normalizar();
        Assert.Multiple(() =>
        {
            Assert.That(antiga.Video.RenderizadorModerno, Is.True);
            Assert.That(antiga.Versao, Is.EqualTo(ConfiguracaoUsuario.VersaoAtual));
        });

        var limpa = new ConfiguracaoUsuario();
        Opcoes opcoes = Opcoes.Ler(new[] { "--sem-janela", "--renderizador-gpu" });
        opcoes.AplicarConfiguracao(limpa);
        Assert.That(limpa.Video.RenderizadorModerno, Is.True);
    }

    [Test]
    public void Texturas_hd_e_catalogo_normalizam_pastas_e_ativam_o_caminho_gpu()
    {
        string hd = Path.Combine(_pasta, "hd");
        string catalogo = Path.Combine(_pasta, "catalogo");
        var configuracao = new ConfiguracaoUsuario();
        configuracao.Video.EscalaInterna = 4;
        Opcoes opcoes = Opcoes.Ler(new[]
        {
            "--quadros", "1", "--texturas-hd", hd, "--catalogar-texturas", catalogo
        });
        opcoes.AplicarConfiguracao(configuracao);
        Assert.Multiple(() =>
        {
            Assert.That(configuracao.Video.TexturasHd, Is.True);
            Assert.That(configuracao.Video.RenderizadorModerno, Is.True);
            Assert.That(configuracao.Video.EscalaInterna, Is.EqualTo(2));
            Assert.That(configuracao.Video.PastaTexturasHd, Is.EqualTo(Path.GetFullPath(hd)));
            Assert.That(opcoes.CatalogarTexturas, Is.EqualTo(Path.GetFullPath(catalogo)));
        });
    }

    [Test]
    public void Captura_de_tela_valida_modo_e_quadro()
    {
        Opcoes o = Opcoes.Ler(new[] { "--quadros", "25", "--capturar-tela", Path.Combine(_pasta, "tela.png") });
        Assert.Multiple(() => { Assert.That(o.CapturarNoQuadro, Is.EqualTo(25)); Assert.That(o.CapturarTela, Does.EndWith("tela.png")); });
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--sem-janela", "--capturar-tela", "x.png" }));
    }

    private sealed class JanelaFechada : IJanela
    {
        public bool DeveFechar => true;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => false;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
    }
}
