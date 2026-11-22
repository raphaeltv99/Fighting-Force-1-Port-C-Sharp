#nullable enable
// T14.5 — Seção ONLINE do launcher: criar sala (Clássico ou Modificado) e entrar pelo código.
// FluxoOnline guarda o estado da tela sem Raylib (testável); EditorOnlineRaylib só lê teclas e desenha.
using FF1.Rede;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public enum ItemOnline { CriarSala, EntrarSala, Servidor, Voltar }

public sealed class FluxoOnline : IDisposable
{
    private readonly ConfiguracaoOnline _config;
    private readonly Func<Identidade> _identidade;
    private Task<ResultadoTesteServidor>? _teste;
    private CancellationTokenSource? _cancelarTeste;
    private DateTime? _pareadoEm;

    public FluxoOnline(ConfiguracaoOnline config, Func<Identidade> identidade, string? aviso = null)
    {
        _config = config;
        _identidade = identidade;
        Codigo = config.UltimoCodigo;
        Estado = aviso ?? "Crie uma sala e passe o código, ou digite o código que recebeu.";
        EstadoErro = aviso != null;
    }

    public ItemOnline Item { get; private set; }
    public ModoSala Modo => _config.UltimoModo;
    public string Codigo { get; private set; }
    public string Servidor => _config.Servidor;
    public string Estado { get; private set; }
    public bool EstadoErro { get; private set; }
    public bool Testando => _teste != null;
    public PreparacaoOnline? Preparacao { get; private set; }
    /// <summary>Tempo que a tela "pareado" fica visível antes de o jogo abrir.</summary>
    public TimeSpan PausaAoParear { get; set; } = TimeSpan.FromSeconds(1.2);

    public void Mover(int passo) { if (Preparacao == null) Item = (ItemOnline)(((int)Item + passo + 4) % 4); }

    public void Alternar(int passo)
    {
        if (Preparacao != null || Item != ItemOnline.CriarSala || passo == 0) return;
        _config.UltimoModo = _config.UltimoModo == ModoSala.Classico ? ModoSala.Modificado : ModoSala.Classico;
    }

    /// <summary>Letra digitada: vai para o código (ENTRAR) ou para o endereço (SERVIDOR).</summary>
    public void Teclar(char c)
    {
        if (Preparacao != null) return;
        if (Item == ItemOnline.EntrarSala)
        {
            c = char.ToUpperInvariant(c);
            if (CodigoSala.Alfabeto.Contains(c) && Codigo.Length < CodigoSala.Tamanho) Codigo += c;
        }
        else if (Item == ItemOnline.Servidor && c >= ' ' && c < 127 && _config.Servidor.Length < 200)
            _config.Servidor += c;
    }

    public void Apagar()
    {
        if (Preparacao != null) return;
        if (Item == ItemOnline.EntrarSala && Codigo.Length > 0) Codigo = Codigo[..^1];
        else if (Item == ItemOnline.Servidor && _config.Servidor.Length > 0) _config.Servidor = _config.Servidor[..^1];
    }

    /// <summary>Ctrl+V: o código (aceita espaços, traços e minúsculas) ou o endereço inteiro.</summary>
    public void Colar(string? texto)
    {
        if (Preparacao != null || string.IsNullOrWhiteSpace(texto)) return;
        if (Item == ItemOnline.Servidor) { _config.Servidor = texto.Trim(); return; }
        Item = ItemOnline.EntrarSala;
        string codigo = CodigoSala.Normalizar(texto);
        Codigo = new string(codigo.Where(c => CodigoSala.Alfabeto.Contains(c)).Take(CodigoSala.Tamanho).ToArray());
    }

    public void RestaurarServidor()
    {
        if (Preparacao == null && Item == ItemOnline.Servidor) _config.Servidor = Protocolo.EnderecoPadrao;
    }

    /// <summary>ENTER. Devolve true se é para voltar ao menu do launcher.</summary>
    public bool Confirmar()
    {
        if (Preparacao != null) return false;
        switch (Item)
        {
            case ItemOnline.CriarSala:
                if (!ServidorValido()) return false;
                Preparacao = PreparacaoOnline.Criar(_config.Servidor, _config.UltimoModo, _identidade);
                return false;
            case ItemOnline.EntrarSala:
                if (!ServidorValido()) return false;
                if (!CodigoSala.Valido(Codigo))
                {
                    Mostrar($"Digite o código de {CodigoSala.Tamanho} letras que o outro jogador recebeu.", true);
                    return false;
                }
                _config.UltimoCodigo = Codigo;
                Preparacao = PreparacaoOnline.Entrar(_config.Servidor, Codigo, _identidade);
                return false;
            case ItemOnline.Servidor:
                if (_teste != null) return false;
                _cancelarTeste = new CancellationTokenSource();
                _teste = EnderecoServidor.TestarAsync(_config.Servidor, TimeSpan.FromSeconds(5), _cancelarTeste.Token);
                Mostrar("Testando o servidor...", false);
                return false;
            default:
                return true;
        }
    }

    /// <summary>ESC. Devolve true se é para voltar ao menu do launcher.</summary>
    public bool Voltar()
    {
        if (Preparacao != null)
        {
            Preparacao.Dispose();
            Preparacao = null;
            _pareadoEm = null;
            Mostrar("Sala cancelada.", false);
            return false;
        }
        if (_teste != null) { _cancelarTeste?.Cancel(); return false; }
        return true;
    }

    /// <summary>Uma vez por quadro. Devolve a sessão quando pareou (e a pausa da tela "pareado" passou).</summary>
    public SessaoOnline? Atualizar()
    {
        if (_teste?.IsCompleted == true)
        {
            ResultadoTesteServidor r = _teste.Result;
            Mostrar(r.Mensagem + (r.LatenciaMs is long ms ? $" ({ms} ms)" : ""), !r.Sucesso);
            _teste = null;
            _cancelarTeste?.Dispose();
            _cancelarTeste = null;
        }
        if (Preparacao == null) return null;
        switch (Preparacao.Estado)
        {
            case EstadoPreparacao.Falhou:
            case EstadoPreparacao.Cancelado:
                Mostrar(Preparacao.Mensagem, true);
                Preparacao.Dispose();
                Preparacao = null;
                return null;
            case EstadoPreparacao.Pareado:
                _pareadoEm ??= DateTime.UtcNow;
                if (DateTime.UtcNow - _pareadoEm < PausaAoParear) return null;
                SessaoOnline? sessao = Preparacao.TomarSessao();
                Preparacao.Dispose();
                Preparacao = null;
                _pareadoEm = null;
                return sessao;
            default:
                return null;
        }
    }

    private bool ServidorValido()
    {
        if (EnderecoServidor.Valido(_config.Servidor)) return true;
        Mostrar("Endereço do servidor inválido: use wss://servidor/sala (DELETE volta ao padrão).", true);
        return false;
    }

    private void Mostrar(string texto, bool erro) { Estado = texto; EstadoErro = erro; }

    public void Dispose()
    {
        _cancelarTeste?.Cancel();
        Preparacao?.Dispose();
        Preparacao = null;
        _config.Normalizar();
    }
}

public static class EditorOnlineRaylib
{
    private static readonly Color Fundo = new(8, 10, 12, 255);
    private static readonly Color Coluna = new(19, 22, 25, 255);
    private static readonly Color Vermelho = new(191, 48, 31, 255);
    private static readonly Color Laranja = new(242, 105, 47, 255);
    private static readonly Color Valor = new(255, 194, 117, 255);
    private static readonly Color Selecao = new(142, 36, 27, 220);
    private static readonly Color Caixa = new(25, 29, 32, 255);
    private static readonly Color Cinza = new(170, 176, 182, 255);

    /// <summary>Abre a seção. Devolve a sessão pareada (o launcher inicia o jogo) ou null (voltar).</summary>
    public static SessaoOnline? Executar(ConfiguracaoOnline online, Func<Identidade> identidade, string? aviso = null)
    {
        using var fluxo = new FluxoOnline(online, identidade, aviso);
        while (!WindowShouldClose())
        {
            if (IsKeyPressed(KeyboardKey.Down) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceDown)) fluxo.Mover(1);
            if (IsKeyPressed(KeyboardKey.Up) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceUp)) fluxo.Mover(-1);
            if (IsKeyPressed(KeyboardKey.Left)) fluxo.Alternar(-1);
            if (IsKeyPressed(KeyboardKey.Right)) fluxo.Alternar(1);
            bool ctrl = IsKeyDown(KeyboardKey.LeftControl) || IsKeyDown(KeyboardKey.RightControl);
            if (ctrl && IsKeyPressed(KeyboardKey.V)) fluxo.Colar(GetClipboardText_());
            else if (ctrl && IsKeyPressed(KeyboardKey.C) && fluxo.Preparacao?.Codigo is string codigo) SetClipboardText(codigo);
            else
            {
                for (int c = GetCharPressed(); c > 0; c = GetCharPressed())
                {
                    // Na tela do código, C copia (sem precisar de Ctrl).
                    if (fluxo.Preparacao?.Codigo is string sala && (c == 'c' || c == 'C')) SetClipboardText(sala);
                    else fluxo.Teclar((char)c);
                }
            }
            if (IsKeyPressed(KeyboardKey.Backspace) || IsKeyPressedRepeat(KeyboardKey.Backspace)) fluxo.Apagar();
            if (IsKeyPressed(KeyboardKey.Delete)) fluxo.RestaurarServidor();
            if ((IsKeyPressed(KeyboardKey.Enter) || IsGamepadButtonPressed(0, GamepadButton.RightFaceDown)) && fluxo.Confirmar()) break;
            if ((IsKeyPressed(KeyboardKey.Escape) || IsGamepadButtonPressed(0, GamepadButton.RightFaceRight)) && fluxo.Voltar()) break;
            if (fluxo.Atualizar() is SessaoOnline sessao) return sessao;
            Desenhar(Tela.De(fluxo));
        }
        return null;
    }

    /// <summary>Capturas da T14.5 (sem servidor): menu, codigo, entrar, pareado, erro.</summary>
    public static void Capturar(string cena, string caminho, int largura, int altura)
    {
        Tela tela = cena switch
        {
            "menu" => new Tela(ItemOnline.CriarSala, ModoSala.Classico, "", Protocolo.EnderecoPadrao,
                "Crie uma sala e passe o código, ou digite o código que recebeu.", false, null),
            "entrar" => new Tela(ItemOnline.EntrarSala, ModoSala.Classico, "K7M", Protocolo.EnderecoPadrao,
                "Crie uma sala e passe o código, ou digite o código que recebeu.", false, null),
            "codigo" => new Tela(ItemOnline.CriarSala, ModoSala.Modificado, "", Protocolo.EnderecoPadrao, "", false,
                new Sala(EstadoPreparacao.AguardandoSegundo, "Aguardando o segundo jogador...", "K7M4Q", ModoSala.Modificado, 38)),
            "pareado" => new Tela(ItemOnline.CriarSala, ModoSala.Modificado, "", Protocolo.EnderecoPadrao, "", false,
                new Sala(EstadoPreparacao.Pareado, "Pareado! Você é o jogador 1.", "K7M4Q", ModoSala.Modificado, 41)),
            "erro" => new Tela(ItemOnline.EntrarSala, ModoSala.Classico, "K7M4Q", Protocolo.EnderecoPadrao,
                "A sala K7M4Q não existe (confira o código ou peça um novo).", true, null),
            "fim" => new Tela(ItemOnline.CriarSala, ModoSala.Classico, "", Protocolo.EnderecoPadrao,
                "O outro jogador não respondeu por 10 segundos. A partida foi encerrada.", true, null),
            _ => throw new ArgumentException($"Cena desconhecida: {cena} (menu, entrar, codigo, pareado, erro, fim)."),
        };
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        string anterior = Directory.GetCurrentDirectory();
        // O Raylib grava a captura na pasta de trabalho do momento do InitWindow.
        Directory.SetCurrentDirectory(Path.GetDirectoryName(completo)!);
        SetConfigFlags(ConfigFlags.VSyncHint);
        InitWindow(largura, altura, "Fighting Force 1 - Online");
        try
        {
            for (int i = 0; i < 3; i++) Desenhar(tela);
            TakeScreenshot(Path.GetFileName(completo));
        }
        finally { Directory.SetCurrentDirectory(anterior); CloseWindow(); }
    }

    private sealed record Sala(EstadoPreparacao Estado, string Mensagem, string? Codigo, ModoSala? Modo, double? Ping);

    private sealed record Tela(ItemOnline Item, ModoSala Modo, string Codigo, string Servidor, string Estado, bool Erro, Sala? Sala)
    {
        public static Tela De(FluxoOnline f) => new(f.Item, f.Modo, f.Codigo, f.Servidor, f.Estado, f.EstadoErro,
            f.Preparacao is PreparacaoOnline p ? new Sala(p.Estado, p.Mensagem, p.Codigo, p.Modo, p.PingMs) : null);
    }

    // Desenhado para 1280×720; em outras janelas tudo escala junto (o launcher aceita a partir de 960×540).
    private static float _escala = 1;
    private static int E(float valor) => (int)(valor * _escala);

    private static void Desenhar(Tela t)
    {
        int w = GetScreenWidth(), h = GetScreenHeight();
        _escala = Math.Clamp(Math.Min(w / 1280f, h / 720f), 0.5f, 3f);
        BeginDrawing();
        ClearBackground(Fundo);
        DrawRectangle(0, 0, E(390), h, Coluna);
        DrawRectangle(E(390), 0, Math.Max(3, E(7)), h, Vermelho);
        Texto("ONLINE", E(48), E(42), E(48), Color.White);
        Texto("SALAS PELO SERVIDOR", E(49), E(98), E(20), Laranja);
        string[] explicacao =
        {
            "Uma pessoa cria a sala e passa", "o código; a outra digita e o", "jogo começa nos dois PCs.", "",
            "Cada um joga com o próprio", "controle (jogador 1 da seção", "CONTROLES).",
        };
        for (int i = 0; i < explicacao.Length; i++) Texto(explicacao[i], E(49), E(150 + i * 26 + (i > 3 ? -6 : 0)), E(18), Cinza);

        if (t.Sala != null) DesenharSala(t.Sala, w, h);
        else DesenharMenu(t, w, h);
        EndDrawing();
    }

    private static void DesenharMenu(Tela t, int w, int h)
    {
        string modo = t.Modo == ModoSala.Classico ? "< CLASSICO >" : "< MODIFICADO >";
        string codigo = t.Codigo.PadRight(CodigoSala.Tamanho, '_');
        string[] nomes = { "CRIAR SALA", "ENTRAR NA SALA", "SERVIDOR", "VOLTAR" };
        string[] valores = { modo, string.Join(' ', codigo.ToCharArray()), Encurtar(t.Servidor, 36), "ESC" };
        int x = E(430), largura = w - x - E(50);
        for (int i = 0; i < nomes.Length; i++)
        {
            int y = E(60 + i * 74);
            if (i == (int)t.Item) DrawRectangle(x, y - E(14), largura, E(56), Selecao);
            Texto(nomes[i], x + E(22), y, E(22), Color.White);
            Texto(valores[i], x + E(300), y, E(i == 1 ? 26 : 22), Valor);
        }

        string[] ajuda = t.Item switch
        {
            ItemOnline.CriarSala => new[]
            {
                "ENTER cria a sala. ESQUERDA/DIREITA troca o modo.",
                t.Modo == ModoSala.Classico
                    ? "CLASSICO: o jogo como no PS1, sem opções que mudam a lógica."
                    : "MODIFICADO: widescreen 16:9 ligado igual nos dois PCs.",
                "Resolução, filtros, 60 FPS e texturas HD ficam livres para cada um.",
            },
            ItemOnline.EntrarSala => new[]
            {
                "Digite ou cole (CTRL+V) o código de 5 letras e aperte ENTER.",
                "Sem 0, O, 1, I ou L: não tem como confundir.",
            },
            ItemOnline.Servidor => new[]
            {
                "ENTER testa a conexão. Digite ou cole (CTRL+V) outro endereço.",
                "DELETE volta ao padrão: " + Protocolo.EnderecoPadrao,
            },
            _ => new[] { "Volta ao menu do launcher." },
        };
        for (int i = 0; i < ajuda.Length; i++) Texto(ajuda[i], x + E(4), E(360 + i * 30), E(18), Cinza);

        int caixaY = E(550), caixaH = E(84);
        DrawRectangle(x, caixaY, largura, caixaH, Caixa);
        DrawRectangle(x, caixaY, Math.Max(3, E(5)), caixaH, t.Erro ? Vermelho : Laranja);
        Texto("ESTADO", x + E(22), caixaY + E(12), E(16), Cinza);
        Color corEstado = t.Erro ? new Color(255, 130, 110, 255) : Color.White;
        (string linha1, string linha2) = Quebrar(t.Estado, largura - E(44), E(20));
        if (linha2.Length == 0) Texto(linha1, x + E(22), caixaY + E(42), E(20), corEstado);
        else { Texto(linha1, x + E(22), caixaY + E(34), E(20), corEstado); Texto(linha2, x + E(22), caixaY + E(58), E(20), corEstado); }
        Texto("CIMA/BAIXO NAVEGAR   ENTER CONFIRMAR   ESC VOLTAR", x, E(672), E(16), Cinza);
    }

    private static void DesenharSala(Sala s, int w, int h)
    {
        int x = E(430), largura = w - x - E(50);
        DrawRectangle(x, E(60), largura, E(560), Caixa);
        DrawRectangle(x, E(60), Math.Max(3, E(6)), E(560), s.Estado == EstadoPreparacao.Pareado ? new Color(70, 190, 90, 255) : Laranja);
        if (s.Codigo != null)
        {
            Texto("CÓDIGO DA SALA", x + E(40), E(96), E(22), Cinza);
            Texto(string.Join(' ', s.Codigo.ToCharArray()), x + E(40), E(132), E(120), Color.White);
            if (s.Estado != EstadoPreparacao.Pareado)
                Texto("C COPIA O CÓDIGO PARA COLAR NO CHAT", x + E(40), E(276), E(20), Valor);
            Texto(s.Mensagem, x + E(40), E(336), E(30), s.Estado == EstadoPreparacao.Pareado ? new Color(120, 230, 140, 255) : Color.White);
            string detalhes = (s.Modo == ModoSala.Modificado ? "MODO MODIFICADO (WIDESCREEN)" : "MODO CLÁSSICO")
                + (s.Ping is double ping ? $"   PING {ping:0} MS" : "");
            Texto(detalhes, x + E(40), E(386), E(20), Cinza);
        }
        else
        {
            Texto(s.Mensagem, x + E(40), E(120), E(30), Color.White);
        }
        Texto(s.Estado == EstadoPreparacao.Pareado ? "ABRINDO O JOGO..." : "ESC CANCELA", x, E(672), E(16), Cinza);
    }

    /// <summary>Quebra em duas linhas no último espaço que cabe (mensagens de erro do servidor podem ser longas).</summary>
    private static (string, string) Quebrar(string texto, int largura, int tamanho)
    {
        if (MeasureText(SemAcentos(texto), tamanho) <= largura) return (texto, "");
        int corte = texto.Length;
        while ((corte = texto.LastIndexOf(' ', corte - 1)) > 0)
            if (MeasureText(SemAcentos(texto[..corte]), tamanho) <= largura) return (texto[..corte], texto[(corte + 1)..]);
        return (texto, "");
    }

    private static string Encurtar(string texto, int maximo) => texto.Length <= maximo ? texto : "..." + texto[^(maximo - 3)..];

    /// <summary>A fonte padrão do Raylib só tem ASCII: tira os acentos antes de desenhar.</summary>
    private static void Texto(string texto, int x, int y, int tamanho, Color cor) => DrawText(SemAcentos(texto), x, y, tamanho, cor);

    private static string SemAcentos(string texto) =>
        new(texto.Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());
}
