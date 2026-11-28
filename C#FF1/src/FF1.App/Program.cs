// Ponto de entrada do porte de Fighting Force 1 (PS1, SLUS-00433) para C#.
// O conteúdo real é escrito na fase 8 (Boot) — por enquanto só identifica o programa.
using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Psx.Hardware;
using FF1.Runtime;

namespace FF1.App;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 4 && args[0] == "--comparar-capturas")
        {
            MetricasCapturas metricas = ComparadorCapturas.Comparar(args[1], args[2], args[3]);
            Console.WriteLine(metricas);
            return 0;
        }
        if (args.Length == 4 && args[0] == "--capturar-launcher"
            && int.TryParse(args[2], out int largura) && int.TryParse(args[3], out int altura))
        {
            LauncherRaylib.Capturar(new ConfiguracaoUsuario(), args[1], largura, altura);
            return 0;
        }
        if (args.Length == 5 && args[0] == "--capturar-online"
            && int.TryParse(args[3], out largura) && int.TryParse(args[4], out altura))
        {
            EditorOnlineRaylib.Capturar(args[1], args[2], largura, altura);
            return 0;
        }
        if (args.Length == 4 && args[0] == "--capturar-controles"
            && int.TryParse(args[2], out largura) && int.TryParse(args[3], out altura))
        {
            EditorControlesRaylib.Capturar(new ConfiguracaoControles(), args[1], largura, altura);
            return 0;
        }
        if (args.Length is 4 or 5 && args[0] == "--capturar-disco"
            && int.TryParse(args[2], out largura) && int.TryParse(args[3], out altura))
        {
            var disco = new ConfiguracaoDisco { Caminho = args.Length == 5 ? args[4] : string.Empty };
            disco.Normalizar();
            EditorDiscoRaylib.Capturar(disco, args[1], largura, altura);
            return 0;
        }
        if (args.Length == 4 && args[0] == "--capturar-video"
            && int.TryParse(args[2], out largura) && int.TryParse(args[3], out altura))
        {
            EditorVideoRaylib.Capturar(new ConfiguracaoVideo(), args[1], largura, altura);
            return 0;
        }
        if (args.Length == 4 && args[0] == "--capturar-upscale"
            && int.TryParse(args[2], out largura) && int.TryParse(args[3], out altura))
            return CapturarUpscale(args[1], largura, altura);

        if (args.Contains("--teste-som", StringComparer.Ordinal))
            return ExecutarTesteSom();

        if (args.Contains("--teste-gpu", StringComparer.Ordinal))
            return ExecutarTesteGpu();

        if (args.Contains("--teste-janela", StringComparer.Ordinal))
        {
            using var janela = new JanelaRaylib();
            var vram = new ushort[1024 * 512];
            for (int y = 0; y < 512; y++)
            {
                ushort cor = y < 512 / 3 ? (ushort)0x001F
                    : y < 2 * 512 / 3 ? (ushort)0x03E0
                    : (ushort)0x7C00;
                for (int x = 0; x < 1024; x++)
                    vram[y * 1024 + x] = cor;
            }

            while (!janela.DeveFechar)
            {
                janela.ProcessarEventos();
                if (!janela.DeveFechar)
                    janela.ApresentarQuadro(vram, 0, 0, 640, 512, false, true);
            }
            return 0;
        }

        // Um erro numa thread de fundo (som, rede) fecha o processo sem passar pelo Boot: pelo menos fica no ff1.log.
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Erro($"Erro não tratado: {e.ExceptionObject}");
        Opcoes opcoes = Opcoes.Ler(args);
        string caminhoConfiguracao = ArmazenamentoConfiguracao.CaminhoPadrao();
        ConfiguracaoUsuario configuracao = ArmazenamentoConfiguracao.Carregar(caminhoConfiguracao);
        opcoes.AplicarConfiguracao(configuracao);
        if (opcoes.DeveAbrirLauncher)
        {
            LauncherRaylib.PastaDados = opcoes.PastaDados;
            while (true)
            {
                ResultadoLauncher resultado = LauncherRaylib.Executar(configuracao, opcoes.PastaDados.Length > 0);
                ArmazenamentoConfiguracao.Salvar(caminhoConfiguracao, configuracao);
                if (resultado == ResultadoLauncher.Sair) return 0;
                opcoes.UsarDiscoDaConfiguracao(configuracao);
                opcoes.Online = resultado == ResultadoLauncher.JogarOnline ? LauncherRaylib.TomarSessaoOnline() : null;
                int codigoJogo = Boot.Rodar(opcoes);
                if (codigoJogo == 1 && Boot.UltimoErro != null)
                    LauncherRaylib.AvisoJogo = $"O jogo parou com um erro: {Boot.UltimoErro} Os detalhes ficam no arquivo ff1.log, na pasta do programa.";
                if (opcoes.Online != null)
                    LauncherRaylib.AvisoOnline = opcoes.Online.MotivoFim ?? "Partida online encerrada.";
                opcoes.Online = null;
            }
        }

        if (opcoes.PedeOnline)
        {
            opcoes.Online = PrepararOnlinePelaLinhaDeComando(opcoes, configuracao);
            if (opcoes.Online == null) return 3;
            int codigo = Boot.Rodar(opcoes);
            if (opcoes.Online.MotivoFim != null) Console.Error.WriteLine($"Online: {opcoes.Online.MotivoFim}");
            return codigo;
        }

        return Boot.Rodar(opcoes);
    }

    /// <summary>T14.4: --online-criar / --online-entrar (teste de ponta a ponta sem janela, ou jogar sem o launcher).</summary>
    private static SessaoOnline PrepararOnlinePelaLinhaDeComando(Opcoes opcoes, ConfiguracaoUsuario configuracao)
    {
        string servidor = opcoes.OnlineServidor ?? configuracao.Online.Servidor;
        Func<FF1.Rede.Identidade> identidade = () => IdentidadeLocal.Calcular(opcoes.Disco, opcoes.PastaDados);
        using PreparacaoOnline preparacao = opcoes.OnlineCriar == null
            ? PreparacaoOnline.Entrar(servidor, opcoes.OnlineEntrar!, identidade)
            : opcoes.OnlineCampanha != null
                ? PreparacaoOnline.Criar(servidor, opcoes.OnlineCampanha, opcoes.OnlineSave, identidade)
                : PreparacaoOnline.CriarNova(servidor, identidade);
        string ultima = null;
        bool codigoGravado = false;
        while (!preparacao.Terminou)
        {
            if (preparacao.Mensagem != ultima) { ultima = preparacao.Mensagem; Console.WriteLine($"Online: {ultima}"); }
            if (!codigoGravado && preparacao.Codigo != null && opcoes.OnlineCriar != null)
            {
                codigoGravado = true;
                Console.WriteLine($"Online: código da sala {preparacao.Codigo}");
                if (opcoes.OnlineCodigoArquivo != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(opcoes.OnlineCodigoArquivo)!);
                    File.WriteAllText(opcoes.OnlineCodigoArquivo, preparacao.Codigo);
                }
            }
            Thread.Sleep(20);
        }
        Console.WriteLine($"Online: {preparacao.Mensagem}");
        return preparacao.TomarSessao();
    }

    private static int ExecutarTesteSom()
    {
        using var janela = new JanelaRaylib();
        IJanela janelaAnterior = Plataforma.Janela;
        Plataforma.Janela = janela;

        try
        {
            Roteador.Instalar();
            Spu.Reiniciar();
            using var imagem = new ImagemCd(CaminhoDisc01());
            PsyQ.ConfigurarCd(imagem);
            PsyQ.CdInit();

            const uint mix = 0x80100000;
            Mem.W8(mix, 0x80);
            Mem.W8(mix + 1, 0);
            Mem.W8(mix + 2, 0x80);
            Mem.W8(mix + 3, 0);
            PsyQ.CdMix(mix);
            Mem.W16(0x1F801DB0, 0x3FFF);
            Mem.W16(0x1F801DB2, 0x3FFF);
            Mem.W16(0x1F801D80, 0x3FFF);
            Mem.W16(0x1F801D82, 0x3FFF);

            int lbaFaixaDois = imagem.Trilhas.Single(trilha => trilha.Numero == 2).LbaArquivo;
            MusicaCd.Tocar(lbaFaixaDois);
            for (int quadro = 0; quadro < 600 && !janela.DeveFechar; quadro++)
                PsyQ.VSync(0);
            MusicaCd.Parar();
        }
        finally
        {
            Plataforma.Janela = janelaAnterior;
        }

        return 0;
    }

    private static int ExecutarTesteGpu()
    {
        using var janela = new JanelaRaylib();
        IJanela janelaAnterior = Plataforma.Janela;
        Plataforma.Janela = janela;

        try
        {
            const uint ot = 0x80100000;
            const uint ambienteDesenho = 0x80100400;
            const uint ambienteExibicao = 0x80100440;

            PsyQ.ResetGraph(0);
            EscreverRect(ambienteDesenho, 0, 0, 640, 480);
            Mem.W16(ambienteDesenho + 0x14, 0x10C);
            Mem.W8(ambienteDesenho + 0x16, 1);
            EscreverRect(ambienteExibicao, 0, 0, 640, 480);
            PsyQ.PutDrawEnv(ambienteDesenho);
            PsyQ.PutDispEnv(ambienteExibicao);
            PsyQ.SetDispMask(1);

            for (int y = 0; y < 96; y++)
            {
                for (int x = 0; x < 96; x++)
                {
                    ushort cor = (ushort)(((x / 12 + y / 12) % 4) switch
                    {
                        0 => 0x001F,
                        1 => 0x03E0,
                        2 => 0x7C00,
                        _ => 0x7FFF
                    });
                    Gpu.Vram[y * 1024 + 768 + x] = cor;
                }
            }

            Mem.W32(ot, (9u << 24) | 0x00100040u);
            Mem.W32(ot + 4, 0x380000FF);
            Mem.W32(ot + 8, Coordenada(40, 60));
            Mem.W32(ot + 12, 0x0000FF00);
            Mem.W32(ot + 16, Coordenada(280, 60));
            Mem.W32(ot + 20, 0x00FF0000);
            Mem.W32(ot + 24, Coordenada(280, 260));
            Mem.W32(ot + 28, 0x0000FFFF);
            Mem.W32(ot + 32, Coordenada(40, 260));

            Mem.W32(ot + 0x40, (4u << 24) | 0x00100080u);
            Mem.W32(ot + 0x44, 0x65000000);
            Mem.W32(ot + 0x48, Coordenada(380, 100));
            Mem.W32(ot + 0x4C, 0);
            Mem.W32(ot + 0x50, (96u << 16) | 96u);

            Mem.W32(ot + 0x80, (3u << 24) | 0x00FFFFFFu);
            Mem.W32(ot + 0x84, 0x4000FFFF);
            Mem.W32(ot + 0x88, Coordenada(40, 340));
            Mem.W32(ot + 0x8C, Coordenada(600, 340));
            PsyQ.DrawOTag(ot);

            while (!janela.DeveFechar)
            {
                janela.ProcessarEventos();
                if (!janela.DeveFechar)
                    Gpu.Apresentar();
            }
        }
        finally
        {
            Plataforma.Janela = janelaAnterior;
        }

        return 0;
    }

    private static void EscreverRect(uint endereco, short x, short y, short largura, short altura)
    {
        Mem.W16(endereco, x);
        Mem.W16(endereco + 2, y);
        Mem.W16(endereco + 4, largura);
        Mem.W16(endereco + 6, altura);
    }

    private static string CaminhoDisc01()
    {
        DirectoryInfo diretorio = new(AppContext.BaseDirectory);
        while (diretorio != null && !Directory.Exists(Path.Combine(diretorio.FullName, "dados")))
            diretorio = diretorio.Parent;
        if (diretorio == null)
            throw new DirectoryNotFoundException("Não achei a pasta C#FF1/dados.");
        return Path.Combine(diretorio.FullName, "dados", "DISC01.bin");
    }

    private static uint Coordenada(ushort x, ushort y) => ((uint)y << 16) | x;

    private static int CapturarUpscale(string caminho, int largura, int altura)
    {
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        string anterior = Directory.GetCurrentDirectory();
        try
        {
            Directory.SetCurrentDirectory(Path.GetDirectoryName(completo)!);
            var config = new ConfiguracaoUsuario();
            config.Video.Largura = largura; config.Video.Altura = altura;
            config.Video.Filtro = FiltroVideo.Bicubico;
            config.Video.EscalaInterna = 4;
            using var janela = new JanelaRaylib(config);
            IJanela anteriorJanela = Plataforma.Janela;
            try
            {
                Plataforma.Janela = janela;
                Gpu.ConfigurarEscalaInterna(4); PsyQ.ResetGraph(0);
                Gpu.ExecutarGp0(new uint[]
                {
                    0xE3000000u, 0xE407FFFFu, 0xE5000000u,
                    0x02120A08u, 0u, (240u << 16) | 320u,
                    0x300000FFu, (30u << 16) | 40u, 0x0000FF00u, (205u << 16) | 80u,
                    0x00FF0000u, (70u << 16) | 285u,
                    0x30FFFFFFu, (190u << 16) | 25u, 0x000080FFu, (35u << 16) | 260u,
                    0x00FF40A0u, (220u << 16) | 310u
                });
                const uint ambiente = 0x80100000;
                EscreverRect(ambiente, 0, 0, 320, 240);
                Mem.W8(ambiente + 0x10, 0); Mem.W8(ambiente + 0x11, 0);
                PsyQ.PutDispEnv(ambiente); PsyQ.SetDispMask(1);
                for (int i = 0; i < 3; i++) Gpu.Apresentar();
                Raylib_cs.Raylib.TakeScreenshot(Path.GetFileName(completo));
            }
            finally { Plataforma.Janela = anteriorJanela; Gpu.ConfigurarEscalaInterna(1); }
            return 0;
        }
        finally { Directory.SetCurrentDirectory(anterior); }
    }
}
