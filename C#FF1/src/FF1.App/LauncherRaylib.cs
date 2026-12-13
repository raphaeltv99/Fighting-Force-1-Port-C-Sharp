#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public enum ResultadoLauncher
{
    Jogar,
    Sair,
    /// <summary>T14.5: sala pareada; a sessão está em LauncherRaylib.TomarSessaoOnline().</summary>
    JogarOnline
}

public sealed class GuardaEscapeLauncher
{
    public bool Bloqueada { get; private set; }
    public void Bloquear() => Bloqueada = true;
    public void Atualizar(bool escapeSolto) { if (Bloqueada && escapeSolto) Bloqueada = false; }
    public bool DeveSair(bool escapePressionado) => !Bloqueada && escapePressionado;
}

public static class LauncherRaylib
{
    private static readonly string[] Secoes =
    {
        "JOGAR", "DISCO", "CONTROLES", "VÍDEO", "SAVES", "ONLINE", "DIAGNÓSTICO", "SAIR"
    };

    private static readonly string[] Descricoes =
    {
        "INICIAR O JOGO NO MODO NATIVO",
        "IMAGEM DO SEU DISCO DE PS1 (.CUE / .BIN)",
        "TECLADO E GAMEPADS DOS JOGADORES",
        "JANELA, PROPORÇÃO, ESCALA E FILTRO",
        "PERFIS E CARTÕES DE MEMÓRIA VIRTUAIS",
        "DOIS JOGADORES PELA INTERNET, COM CÓDIGO DE SALA",
        "VERSÃO, DADOS DO JOGO E ESTADO DA PLATAFORMA",
        "FECHAR O LAUNCHER"
    };

    /// <param name="temDadosDesenvolvimento">Existe C#FF1/dados (desenvolvimento): dá para jogar sem escolher imagem.</param>
    public static ResultadoLauncher Executar(ConfiguracaoUsuario configuracao, bool temDadosDesenvolvimento = false)
    {
        _temDadosDesenvolvimento = temDadosDesenvolvimento;
        return ExecutarInterno(configuracao, null, 1280, 720);
    }

    private static bool _temDadosDesenvolvimento;
    private static SessaoOnline? _sessaoOnline;

    /// <summary>T14.5: pasta C#FF1/dados (desenvolvimento), para ler o GAME.EXE quando não há imagem escolhida.</summary>
    public static string PastaDados { get; set; } = string.Empty;

    /// <summary>T14.5: aviso da última partida online (ex.: "O outro jogador saiu"); a seção ONLINE abre com ele.</summary>
    public static string? AvisoOnline { get; set; }

    /// <summary>Erro que fechou a última partida; aparece numa faixa no alto do launcher até o próximo clique ou tecla.</summary>
    public static string? AvisoJogo { get; set; }

    private static void DesenharAvisoJogo(string aviso)
    {
        const int tamanho = 18, margem = 16;
        int largura = GetScreenWidth() - 2 * margem;
        var linhas = new List<string>();
        string atual = string.Empty;
        foreach (string palavra in aviso.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string tentativa = atual.Length == 0 ? palavra : atual + " " + palavra;
            if (atual.Length > 0 && TextoLauncher.Medir(tentativa, tamanho) > largura - 2 * margem)
            {
                linhas.Add(atual);
                atual = palavra;
            }
            else atual = tentativa;
        }
        if (atual.Length > 0) linhas.Add(atual);
        if (linhas.Count > 4) linhas.RemoveRange(4, linhas.Count - 4);
        int altura = margem * 2 + linhas.Count * 26;
        DrawRectangle(margem, margem, largura, altura, new Color(120, 32, 24, 240));
        for (int i = 0; i < linhas.Count; i++)
            TextoLauncher.Desenhar(linhas[i], margem * 2, margem * 2 + i * 26, tamanho, Color.White);
    }

    /// <summary>A sessão pareada na seção ONLINE (depois de ResultadoLauncher.JogarOnline).</summary>
    public static SessaoOnline? TomarSessaoOnline()
    {
        SessaoOnline? sessao = _sessaoOnline;
        _sessaoOnline = null;
        return sessao;
    }

    private static FF1.Rede.Identidade IdentidadeParaOnline(ConfiguracaoUsuario configuracao)
    {
        ResultadoDisco estado = EstadoParaJogar(configuracao, _temDadosDesenvolvimento);
        if (!estado.PodeJogar)
            throw new FF1.Psx.Cd.DiscoNaoSuportadoException("Escolha a imagem do disco na seção DISCO antes de jogar online.");
        return IdentidadeLocal.Calcular(configuracao.Disco.Caminho.Length > 0 ? configuracao.Disco.Caminho : null, PastaDados);
    }

    /// <summary>Fase 18: saves do perfil, salas.txt e os nomes das fases (do GAME.EXE do disco do jogador).</summary>
    private static ContextoOnlineLocal ContextoOnline(ConfiguracaoUsuario configuracao) =>
        new(configuracao.Saves, RegistroSalas.CaminhoPadrao(), () => NomesFases.Ler(
            IdentidadeLocal.LerGameExe(configuracao.Disco.Caminho.Length > 0 ? configuracao.Disco.Caminho : null, PastaDados)));

    /// <summary>T13.3: há de onde ler o jogo? Com imagem escolhida, ela tem de ser válida.</summary>
    internal static ResultadoDisco EstadoParaJogar(ConfiguracaoUsuario configuracao, bool temDadosDesenvolvimento)
    {
        if (configuracao.Disco.Caminho.Length == 0 && temDadosDesenvolvimento)
            return new(EstadoDisco.Valido, "Pasta de desenvolvimento C#FF1/dados.");
        return ValidadorDisco.Validar(configuracao.Disco.Caminho);
    }

    public static void Capturar(ConfiguracaoUsuario configuracao, string caminho, int largura, int altura)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        string completo = Path.GetFullPath(caminho);
        string pasta = Path.GetDirectoryName(completo)!;
        Directory.CreateDirectory(pasta);
        string anterior = Directory.GetCurrentDirectory();
        try
        {
            Directory.SetCurrentDirectory(pasta);
            ExecutarInterno(configuracao, Path.GetFileName(completo), largura, altura);
        }
        finally
        {
            Directory.SetCurrentDirectory(anterior);
        }
    }

    private static ResultadoLauncher ExecutarInterno(ConfiguracaoUsuario configuracao, string? captura,
                                                       int largura, int altura)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        if (largura < 960 || altura < 540)
            throw new ArgumentOutOfRangeException(nameof(largura), "O launcher requer ao menos 960×540.");

        SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
        InitWindow(largura, altura, "Fighting Force 1 — Configuração");
        // Raylib usa ESC como fechamento global por padrão. As subtelas também usam ESC para voltar;
        // portanto o launcher decide explicitamente quando deve sair.
        SetExitKey(KeyboardKey.Null);
        SetWindowMinSize(960, 540);
        SetTargetFPS(60);

        Texture2D fundo = default;
        bool fundoCarregado = false;
        try
        {
            string caminhoFundo = Path.Combine(AppContext.BaseDirectory, "Assets", "launcher-fundo.png");
            if (File.Exists(caminhoFundo))
            {
                fundo = LoadTexture(caminhoFundo);
                fundoCarregado = IsTextureValid(fundo);
            }

            int selecionada = Math.Max(0, Array.FindIndex(Secoes,
                s => s.StartsWith(configuracao.UltimaSecao, StringComparison.OrdinalIgnoreCase)));
            // T14.5: voltando de uma partida online, a seção ONLINE abre direto com o motivo do fim.
            if (AvisoOnline != null && captura == null)
            {
                string aviso = AvisoOnline;
                AvisoOnline = null;
                selecionada = 5;
                _sessaoOnline = EditorOnlineRaylib.Executar(configuracao.Online, () => IdentidadeParaOnline(configuracao), aviso, ContextoOnline(configuracao));
                if (_sessaoOnline != null)
                    return ResultadoLauncher.JogarOnline;
            }
            float animacaoPainel = 0;
            float tempo = 0;
            int quadrosDesenhados = 0;
            var guardaEscape = new GuardaEscapeLauncher();

            while (!WindowShouldClose())
            {
                float dt = Math.Min(GetFrameTime(), 0.05f);
                tempo += dt;
                guardaEscape.Atualizar(IsKeyUp(KeyboardKey.Escape));
                int anterior = selecionada;
                if (IsKeyPressed(KeyboardKey.Down)
                    || IsGamepadButtonPressed(0, GamepadButton.LeftFaceDown))
                    selecionada = (selecionada + 1) % Secoes.Length;
                if (IsKeyPressed(KeyboardKey.Up)
                    || IsGamepadButtonPressed(0, GamepadButton.LeftFaceUp))
                    selecionada = (selecionada + Secoes.Length - 1) % Secoes.Length;

                Vector2 mouse = GetMousePosition();
                for (int i = 0; i < Secoes.Length; i++)
                {
                    if (CheckCollisionPointRec(mouse, AreaItem(i, configuracao.EscalaInterface)))
                        selecionada = i;
                }
                if (selecionada != anterior)
                    animacaoPainel = configuracao.ReduzirMovimento ? 0 : 1;
                animacaoPainel = Math.Max(0, animacaoPainel - dt * 5);

                if (IsKeyPressed(KeyboardKey.F8))
                    configuracao.ReduzirMovimento = !configuracao.ReduzirMovimento;
                if (IsKeyPressed(KeyboardKey.F7)) configuracao.AltoContraste = !configuracao.AltoContraste;
                if (IsKeyPressed(KeyboardKey.Equal) || IsKeyPressed(KeyboardKey.KpAdd)) configuracao.EscalaInterface = Math.Min(1.5f, configuracao.EscalaInterface + 0.1f);
                if (IsKeyPressed(KeyboardKey.Minus) || IsKeyPressed(KeyboardKey.KpSubtract)) configuracao.EscalaInterface = Math.Max(0.75f, configuracao.EscalaInterface - 0.1f);

                // T13.3: arrastar a imagem do disco para o launcher a qualquer momento.
                if (IsFileDropped())
                {
                    FilePathList arquivos = LoadDroppedFiles();
                    try
                    {
                        unsafe { if (arquivos.Count > 0) configuracao.Disco.Caminho = EditorDiscoRaylib.NormalizarEntrada(new string((sbyte*)arquivos.Paths[0])); }
                    }
                    finally { UnloadDroppedFiles(arquivos); }
                    selecionada = 1;
                }

                bool confirmar = IsKeyPressed(KeyboardKey.Enter)
                    || IsGamepadButtonPressed(0, GamepadButton.RightFaceDown)
                    || (CheckCollisionPointRec(mouse, AreaItem(selecionada, configuracao.EscalaInterface))
                        && IsMouseButtonPressed(MouseButton.Left));
                if (AvisoJogo != null && (confirmar || GetKeyPressed() != 0 || IsMouseButtonPressed(MouseButton.Left)))
                    AvisoJogo = null;
                if (confirmar)
                {
                    // O ENTER (ou clique/botão) que abre a seção ainda contava como "apertado" no primeiro
                    // quadro dela: VIDEO reaplicava o perfil MODERNO, DISCO fechava e ONLINE confirmava.
                    // Lê os eventos de novo para a seção começar sem esse toque.
                    PollInputEvents();
                    configuracao.UltimaSecao = NomePersistente(selecionada);
                    if (selecionada == 0)
                    {
                        ResultadoDisco estado = EstadoParaJogar(configuracao, _temDadosDesenvolvimento);
                        if (estado.PodeJogar)
                            return ResultadoLauncher.Jogar;
                        EditorDiscoRaylib.Executar(configuracao.Disco, estado.Mensagem);
                        guardaEscape.Bloquear();
                        continue;
                    }
                    if (selecionada == 1)
                    {
                        EditorDiscoRaylib.Executar(configuracao.Disco);
                        guardaEscape.Bloquear();
                        animacaoPainel = configuracao.ReduzirMovimento ? 0 : 1;
                        continue;
                    }
                    if (selecionada == 2)
                    {
                        EditorControlesRaylib.Executar(configuracao.Controles);
                        guardaEscape.Bloquear();
                        animacaoPainel = configuracao.ReduzirMovimento ? 0 : 1;
                        continue;
                    }
                    if (selecionada == 3)
                    {
                        EditorVideoRaylib.Executar(configuracao.Video);
                        guardaEscape.Bloquear();
                        animacaoPainel = configuracao.ReduzirMovimento ? 0 : 1;
                        continue;
                    }
                    if (selecionada == 4)
                    {
                        EditorSavesRaylib.Executar(configuracao.Saves);
                        guardaEscape.Bloquear();
                        animacaoPainel = configuracao.ReduzirMovimento ? 0 : 1;
                        continue;
                    }
                    if (selecionada == 5)
                    {
                        _sessaoOnline = EditorOnlineRaylib.Executar(configuracao.Online, () => IdentidadeParaOnline(configuracao), null, ContextoOnline(configuracao));
                        if (_sessaoOnline != null)
                            return ResultadoLauncher.JogarOnline;
                        guardaEscape.Bloquear();
                        animacaoPainel = configuracao.ReduzirMovimento ? 0 : 1;
                        continue;
                    }
                    if (selecionada == 6)
                    {
                        DiagnosticoRaylib.Executar(configuracao);
                        guardaEscape.Bloquear();
                        continue;
                    }
                    if (selecionada == Secoes.Length - 1)
                        return ResultadoLauncher.Sair;
                }
                if (guardaEscape.DeveSair(IsKeyPressed(KeyboardKey.Escape)))
                    return ResultadoLauncher.Sair;

                BeginDrawing();
                DesenharFundo(fundo, fundoCarregado, tempo, configuracao.ReduzirMovimento);
                DesenharEstrutura(selecionada, animacaoPainel, tempo, configuracao);
                if (AvisoJogo != null) DesenharAvisoJogo(AvisoJogo);
                EndDrawing();
                quadrosDesenhados++;

                if (captura != null && quadrosDesenhados >= 3)
                {
                    TakeScreenshot(captura);
                    return ResultadoLauncher.Sair;
                }
            }

            return ResultadoLauncher.Sair;
        }
        finally
        {
            if (fundoCarregado)
                UnloadTexture(fundo);
            TextoLauncher.Descarregar();
            EstadoJanela.LimparAntesDeFechar();
            CloseWindow();
        }
    }

    private static void DesenharFundo(Texture2D fundo, bool carregado, float tempo, bool reduzirMovimento)
    {
        ClearBackground(new Color(8, 10, 12, 255));
        if (!carregado)
            return;

        float escala = Math.Max((float)GetScreenWidth() / fundo.Width, (float)GetScreenHeight() / fundo.Height);
        float largura = fundo.Width * escala;
        float altura = fundo.Height * escala;
        float movimento = reduzirMovimento ? 0 : MathF.Sin(tempo * 0.25f) * 7;
        DrawTexturePro(fundo, new Rectangle(0, 0, fundo.Width, fundo.Height),
            new Rectangle((GetScreenWidth() - largura) / 2 + movimento,
                (GetScreenHeight() - altura) / 2, largura, altura), Vector2.Zero, 0, Color.White);
        DrawRectangle(0, 0, GetScreenWidth(), GetScreenHeight(), new Color(4, 6, 8, 48));
    }

    private static void DesenharEstrutura(int selecionada, float animacao, float tempo,
                                           ConfiguracaoUsuario configuracao)
    {
        int w = GetScreenWidth();
        int h = GetScreenHeight();
        float escala = EscalaLayout(configuracao.EscalaInterface);
        int margem = (int)(44 * escala);

        DrawRectangle(0, 0, Math.Min(w, (int)(430 * escala)), h, new Color(5, 7, 9, 218));
        DrawRectangle((int)(404 * escala), 0, (int)(7 * escala), h, new Color(154, 35, 25, 255));
        DrawRectangle((int)(414 * escala), 0, (int)(2 * escala), h, new Color(236, 104, 48, 180));

        TextoLauncher.Desenhar("FIGHTING", margem, (int)(38 * escala), (int)(44 * escala), Color.White);
        TextoLauncher.Desenhar("FORCE", margem, (int)(78 * escala), (int)(62 * escala), new Color(220, 58, 34, 255));
        DrawRectangle(margem, (int)(143 * escala), (int)(290 * escala), (int)(3 * escala),
            new Color(224, 91, 43, 255));
        TextoLauncher.Desenhar("PORTE PARA PC // SLUS-00433", margem, (int)(156 * escala),
            (int)(15 * escala), new Color(185, 192, 198, 255));

        for (int i = 0; i < Secoes.Length; i++)
            DesenharItem(i, i == selecionada, escala, configuracao.AltoContraste);

        int painelX = Math.Max((int)(470 * escala), (int)(w * 0.39f));
        int painelY = (int)(h * 0.61f + animacao * 28);
        int painelW = w - painelX - margem;
        int painelH = h - painelY - margem;
        DrawRectangle(painelX, painelY, painelW, painelH, new Color(6, 8, 10, 208));
        DrawRectangle(painelX, painelY, 6, painelH, new Color(213, 66, 35, 255));
        TextoLauncher.Desenhar(Secoes[selecionada], painelX + 28, painelY + 20, (int)(27 * escala), Color.White);
        TextoLauncher.Desenhar(Descricoes[selecionada], painelX + 28, painelY + (int)(60 * escala),
            (int)(16 * escala), new Color(232, 178, 139, 255));
        DesenharResumoSecao(selecionada, painelX + 28, painelY + (int)(91 * escala), escala, configuracao);

        int pulso = (int)(170 + (configuracao.ReduzirMovimento ? 0 : (MathF.Sin(tempo * 3) + 1) * 28));
        DrawCircle(w - margem - 8, margem, 5, new Color(224, 78, 40, pulso));
        string servidor = "SERVIDOR: " + ServidorCurto(configuracao.Online.Servidor);
        int tamanhoServidor = (int)(14 * escala);
        TextoLauncher.Desenhar(servidor, w - margem - 24 - TextoLauncher.Medir(servidor, tamanhoServidor), margem - 7,
            tamanhoServidor, new Color(208, 214, 218, 255));

        TextoLauncher.Desenhar("SETAS / ANALÓGICO  NAVEGAR", margem, h - (int)(48 * escala), (int)(15 * escala),
            new Color(181, 189, 197, 255));
        TextoLauncher.Desenhar("ENTER CONFIRMAR  ESC SAIR  F7 CONTRASTE  F8 MOVIMENTO  +/- ESCALA",
            painelX, h - (int)(48 * escala), (int)(15 * escala), new Color(210, 217, 222, 255));
    }

    private static void DesenharItem(int indice, bool ativo, float escala, bool altoContraste)
    {
        Rectangle area = new(44 * escala, (205 + indice * 55) * escala, 320 * escala, 43 * escala);
        if (ativo)
        {
            DrawRectangleRec(area, altoContraste ? new Color(238, 184, 0, 255) : new Color(158, 38, 27, 225));
            DrawTriangle(new Vector2(area.X + area.Width - 18, area.Y),
                new Vector2(area.X + area.Width, area.Y),
                new Vector2(area.X + area.Width, area.Y + area.Height), new Color(229, 92, 42, 255));
            DrawRectangle((int)area.X - 8, (int)area.Y, 4, (int)area.Height, new Color(239, 105, 50, 255));
        }
        else
            DrawRectangleRec(area, new Color(25, 29, 34, 195));

        TextoLauncher.Desenhar(Secoes[indice], (int)area.X + 18, (int)area.Y + (int)(13 * escala),
            (int)(20 * escala), ativo && altoContraste ? Color.Black : ativo ? Color.White : new Color(177, 184, 190, 255));
    }

    private static void DesenharResumoSecao(int secao, int x, int y, float escala, ConfiguracaoUsuario configuracao)
    {
        ResultadoDisco disco = EstadoParaJogar(configuracao, _temDadosDesenvolvimento);
        string[] linhas = secao switch
        {
            0 => disco.PodeJogar
                ? new[] { "MODO: NATIVO", "DISCO: " + (disco.Estado == EstadoDisco.ValidoSemMusica ? "OK, SEM MÚSICA" : "OK"), "PRONTO PARA INICIAR" }
                : new[] { "MODO: NATIVO", "DISCO: ESCOLHA A IMAGEM", "ENTER ABRE A SEÇÃO DISCO" },
            1 => new[] { disco.PodeJogar ? "IMAGEM RECONHECIDA" : "NENHUMA IMAGEM VÁLIDA", "ARRASTE O .CUE PARA ESTA JANELA", "OU CTRL+V NA SEÇÃO DISCO" },
            6 => new[] { "PORTE: MODO NATIVO", ".NET 8 + RAYLIB", "F8 ALTERNA MOVIMENTO REDUZIDO" },
            _ => ResumoConfiguracao(secao, configuracao)
        };
        foreach (string linha in linhas)
        {
            TextoLauncher.Desenhar("// " + linha, x, y, (int)(16 * escala), new Color(203, 210, 215, 255));
            y += (int)(25 * escala);
        }
    }

    /// <summary>Resumo do painel do menu principal, montado da configuração atual (antes era um texto fixo
    /// que não acompanhava o que o jogador escolhia). Sem Raylib: testável.</summary>
    internal static string[] ResumoConfiguracao(int secao, ConfiguracaoUsuario c) => secao switch
    {
        2 => new[] { "JOGADOR 1: " + ResumoJogador(c.Controles.Jogador1), "JOGADOR 2: " + ResumoJogador(c.Controles.Jogador2), "MAPEAMENTO CONFIGURÁVEL" },
        3 => new[]
        {
            $"SAÍDA: {c.Video.Largura} x {c.Video.Altura}, {NomeModoTela(c.Video.Modo)}",
            $"PERFIL: {c.Video.PerfilAtual.ToString().ToUpperInvariant()}, RESOLUÇÃO INTERNA {(c.Video.EscalaInterna == 1 ? "1x NATIVA" : c.Video.EscalaInterna + "x")}",
            $"FILTRO: {c.Video.Filtro.ToString().ToUpperInvariant()}, " +
                (c.Video.Widescreen ? "WIDESCREEN 16:9" : c.Video.Proporcao == ProporcaoVideo.Original4Por3 ? "PROPORÇÃO 4:3" : "ESTICADO")
        },
        4 => new[]
        {
            "PERFIL: " + c.Saves.PerfilAtivo.ToUpperInvariant(),
            $"CARTÃO 1: {(c.Saves.CartaoPorta1 ? "ATIVO" : "DESATIVADO")}, CARTÃO 2: {(c.Saves.CartaoPorta2 ? "ATIVO" : "DESATIVADO")}",
            "SAVE STATES: " + (c.Saves.EstadosAtivos ? "ATIVOS" : "DESATIVADOS")
        },
        5 => new[] { "CRIAR OU ABRIR A SALA, OU CONECTAR COM O CÓDIGO", "SAVES GUARDADOS NO SERVIDOR, SALA CLÁSSICA", "SERVIDOR: " + ServidorCurto(c.Online.Servidor) },
        _ => new[] { "A CONFIGURAÇÃO SERÁ SALVA", "NENHUM SAVE SERÁ ALTERADO" }
    };

    private static string ResumoJogador(ConfiguracaoJogador j) => j.Fonte switch
    {
        FonteEntrada.Teclado => "TECLADO",
        FonteEntrada.Gamepad => $"GAMEPAD {j.IndiceGamepad + 1}",
        _ => $"TECLADO + GAMEPAD {j.IndiceGamepad + 1}"
    };

    private static string NomeModoTela(ModoTela modo) => modo switch
    {
        ModoTela.TelaCheia => "TELA CHEIA",
        ModoTela.SemBorda => "SEM BORDA",
        _ => "JANELA"
    };

    private static string ServidorCurto(string endereco) =>
        Uri.TryCreate(endereco, UriKind.Absolute, out Uri? uri) ? uri.Host.ToUpperInvariant() : "PADRÃO";

    private static Rectangle AreaItem(int indice, float escalaUsuario)
    {
        float escala = EscalaLayout(escalaUsuario);
        return new Rectangle(44 * escala, (205 + indice * 55) * escala, 320 * escala, 43 * escala);
    }

    private static float EscalaLayout(float escalaUsuario) =>
        Math.Clamp(Math.Clamp(GetScreenHeight() / 720f, 0.75f, 1.35f) * escalaUsuario, 0.65f, GetScreenHeight() / 620f);

    private static string NomePersistente(int indice) => indice switch
    {
        0 => "Jogar",
        1 => "Disco",
        2 => "Controles",
        3 => "Video",
        4 => "Saves",
        5 => "Online",
        6 => "Diagnostico",
        _ => "Sair"
    };
}
