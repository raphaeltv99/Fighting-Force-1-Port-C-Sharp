#nullable enable
// T14.5 — Seção ONLINE do launcher, em duas abas: CRIAR SALA (Clássico ou Modificado) e ENTRAR NA SALA (código).
// FluxoOnline guarda o estado da tela sem Raylib (testável); EditorOnlineRaylib lê teclado, mouse e gamepad e desenha.
using FF1.Rede;
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public enum AbaOnline { Criar, Entrar }

/// <summary>O que está com o foco do teclado/gamepad dentro da aba.</summary>
public enum FocoOnline { Abas, Opcao, Botao, Servidor, Testar }

public sealed class FluxoOnline : IDisposable
{
    private static readonly FocoOnline[] Ordem = { FocoOnline.Abas, FocoOnline.Opcao, FocoOnline.Botao, FocoOnline.Servidor, FocoOnline.Testar };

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
        Foco = FocoOnline.Botao;
        Estado = aviso ?? "Crie uma sala e passe o código, ou entre com o código que recebeu.";
        EstadoErro = aviso != null;
    }

    public AbaOnline Aba { get; private set; }
    public FocoOnline Foco { get; private set; }
    public ModoSala Modo => _config.UltimoModo;
    public string Codigo { get; private set; }
    public string Servidor => _config.Servidor;
    public string Estado { get; private set; }
    public bool EstadoErro { get; private set; }
    public bool Testando => _teste != null;
    public PreparacaoOnline? Preparacao { get; private set; }
    /// <summary>Tempo que a tela "pareado" fica visível antes de o jogo abrir.</summary>
    public TimeSpan PausaAoParear { get; set; } = TimeSpan.FromSeconds(1.2);

    public void TrocarAba(AbaOnline aba)
    {
        if (Preparacao != null) return;
        Aba = aba;
    }

    public void Focar(FocoOnline foco) { if (Preparacao == null) Foco = foco; }

    public void Mover(int passo)
    {
        if (Preparacao != null) return;
        int i = Array.IndexOf(Ordem, Foco);
        Foco = Ordem[(i + passo + Ordem.Length) % Ordem.Length];
    }

    /// <summary>Esquerda/direita: troca a aba (nas abas) ou o modo (na opção da aba CRIAR).</summary>
    public void Alternar(int passo)
    {
        if (Preparacao != null || passo == 0) return;
        if (Foco == FocoOnline.Abas) Aba = Aba == AbaOnline.Criar ? AbaOnline.Entrar : AbaOnline.Criar;
        else if (Foco == FocoOnline.Opcao && Aba == AbaOnline.Criar) Escolher(_config.UltimoModo == ModoSala.Classico ? ModoSala.Modificado : ModoSala.Classico);
    }

    public void Escolher(ModoSala modo) { if (Preparacao == null) _config.UltimoModo = modo; }

    /// <summary>Letra digitada: vai para o endereço (com o foco no SERVIDOR) ou, na aba ENTRAR, para o código.</summary>
    public void Teclar(char c)
    {
        if (Preparacao != null) return;
        if (Foco == FocoOnline.Servidor)
        {
            if (c >= ' ' && c < 127 && _config.Servidor.Length < 200) _config.Servidor += c;
            return;
        }
        if (Aba != AbaOnline.Entrar) return;
        c = char.ToUpperInvariant(c);
        if (CodigoSala.Alfabeto.Contains(c) && Codigo.Length < CodigoSala.Tamanho)
        {
            Codigo += c;
            Foco = Codigo.Length == CodigoSala.Tamanho ? FocoOnline.Botao : FocoOnline.Opcao;
        }
    }

    public void Apagar()
    {
        if (Preparacao != null) return;
        if (Foco == FocoOnline.Servidor) { if (_config.Servidor.Length > 0) _config.Servidor = _config.Servidor[..^1]; }
        else if (Aba == AbaOnline.Entrar && Codigo.Length > 0) { Codigo = Codigo[..^1]; Foco = FocoOnline.Opcao; }
    }

    /// <summary>Ctrl+V: o endereço inteiro (com o foco no SERVIDOR) ou o código (aceita espaços, traços e minúsculas).</summary>
    public void Colar(string? texto)
    {
        if (Preparacao != null || string.IsNullOrWhiteSpace(texto)) return;
        if (Foco == FocoOnline.Servidor) { _config.Servidor = texto.Trim(); return; }
        Aba = AbaOnline.Entrar;
        string codigo = CodigoSala.Normalizar(texto);
        Codigo = new string(codigo.Where(c => CodigoSala.Alfabeto.Contains(c)).Take(CodigoSala.Tamanho).ToArray());
        Foco = Codigo.Length == CodigoSala.Tamanho ? FocoOnline.Botao : FocoOnline.Opcao;
    }

    public void RestaurarServidor()
    {
        if (Preparacao == null && Foco == FocoOnline.Servidor) _config.Servidor = Protocolo.EnderecoPadrao;
    }

    /// <summary>ENTER: aciona o que está com o foco (nas abas e na opção, o botão principal da aba).</summary>
    public void Confirmar()
    {
        if (Preparacao != null) return;
        switch (Foco)
        {
            case FocoOnline.Servidor:
            case FocoOnline.Testar:
                TestarServidor();
                break;
            default:
                if (Aba == AbaOnline.Criar) CriarSala(); else Entrar();
                break;
        }
    }

    /// <summary>Botão CRIAR SALA.</summary>
    public void CriarSala()
    {
        if (Preparacao != null || !ServidorValido()) return;
        Aba = AbaOnline.Criar;
        Preparacao = PreparacaoOnline.Criar(_config.Servidor, _config.UltimoModo, _identidade);
    }

    /// <summary>Botão ENTRAR.</summary>
    public void Entrar()
    {
        if (Preparacao != null || !ServidorValido()) return;
        Aba = AbaOnline.Entrar;
        if (!CodigoSala.Valido(Codigo))
        {
            Foco = FocoOnline.Opcao;
            Mostrar($"Digite o código de {CodigoSala.Tamanho} letras que o outro jogador recebeu.", true);
            return;
        }
        _config.UltimoCodigo = Codigo;
        Preparacao = PreparacaoOnline.Entrar(_config.Servidor, Codigo, _identidade);
    }

    /// <summary>Botão TESTAR (pelo /saude do servidor).</summary>
    public void TestarServidor()
    {
        if (Preparacao != null || _teste != null) return;
        _cancelarTeste = new CancellationTokenSource();
        _teste = EnderecoServidor.TestarAsync(_config.Servidor, TimeSpan.FromSeconds(5), _cancelarTeste.Token);
        Mostrar("Testando o servidor...", false);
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
        Foco = FocoOnline.Servidor;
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
    private static readonly Color VermelhoClaro = new(214, 64, 40, 255);
    private static readonly Color Laranja = new(242, 105, 47, 255);
    private static readonly Color Valor = new(255, 194, 117, 255);
    private static readonly Color Selecao = new(142, 36, 27, 235);
    private static readonly Color Caixa = new(25, 29, 32, 255);
    private static readonly Color CaixaClara = new(36, 41, 46, 255);
    private static readonly Color Cinza = new(170, 176, 182, 255);
    private static readonly Color Verde = new(70, 190, 90, 255);

    /// <summary>Abre a seção. Devolve a sessão pareada (o launcher inicia o jogo) ou null (voltar).</summary>
    public static SessaoOnline? Executar(ConfiguracaoOnline online, Func<Identidade> identidade, string? aviso = null)
    {
        using var fluxo = new FluxoOnline(online, identidade, aviso);
        while (!WindowShouldClose())
        {
            bool sair = false;
            if (IsKeyPressed(KeyboardKey.Down) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceDown)) fluxo.Mover(1);
            if (IsKeyPressed(KeyboardKey.Up) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceUp)) fluxo.Mover(-1);
            if (IsKeyPressed(KeyboardKey.Left) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceLeft)) fluxo.Alternar(-1);
            if (IsKeyPressed(KeyboardKey.Right) || IsGamepadButtonPressed(0, GamepadButton.LeftFaceRight)) fluxo.Alternar(1);
            if (IsKeyPressed(KeyboardKey.Tab) || IsGamepadButtonPressed(0, GamepadButton.LeftTrigger1) || IsGamepadButtonPressed(0, GamepadButton.RightTrigger1))
                fluxo.TrocarAba(fluxo.Aba == AbaOnline.Criar ? AbaOnline.Entrar : AbaOnline.Criar);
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
            if (IsKeyPressed(KeyboardKey.Enter) || IsKeyPressed(KeyboardKey.KpEnter) || IsGamepadButtonPressed(0, GamepadButton.RightFaceDown)) fluxo.Confirmar();
            if ((IsKeyPressed(KeyboardKey.Escape) || IsGamepadButtonPressed(0, GamepadButton.RightFaceRight)) && fluxo.Voltar()) sair = true;
            if (IsMouseButtonPressed(MouseButton.Left) && Clicar(fluxo, GetMousePosition())) sair = true;
            if (sair) break;
            if (fluxo.Atualizar() is SessaoOnline sessao) return sessao;
            Tela tela = Tela.De(fluxo);
            SetMouseCursor(Sobre(tela, GetMousePosition()) ? MouseCursor.PointingHand : MouseCursor.Default);
            Desenhar(tela);
        }
        SetMouseCursor(MouseCursor.Default);
        return null;
    }

    /// <summary>Clique do mouse. Devolve true se é para voltar ao menu do launcher.</summary>
    private static bool Clicar(FluxoOnline f, Vector2 m)
    {
        Layout l = Layout.Calcular(GetScreenWidth(), GetScreenHeight());
        if (f.Preparacao != null)
        {
            if (CheckCollisionPointRec(m, l.Cancelar)) f.Voltar();
            else if (CheckCollisionPointRec(m, l.Copiar) && f.Preparacao.Codigo is string codigo) SetClipboardText(codigo);
            return false;
        }
        if (CheckCollisionPointRec(m, l.AbaCriar)) { f.TrocarAba(AbaOnline.Criar); f.Focar(FocoOnline.Abas); }
        else if (CheckCollisionPointRec(m, l.AbaEntrar)) { f.TrocarAba(AbaOnline.Entrar); f.Focar(FocoOnline.Abas); }
        else if (f.Aba == AbaOnline.Criar && CheckCollisionPointRec(m, l.OpcaoClassico)) { f.Escolher(ModoSala.Classico); f.Focar(FocoOnline.Opcao); }
        else if (f.Aba == AbaOnline.Criar && CheckCollisionPointRec(m, l.OpcaoModificado)) { f.Escolher(ModoSala.Modificado); f.Focar(FocoOnline.Opcao); }
        else if (f.Aba == AbaOnline.Entrar && CheckCollisionPointRec(m, l.CampoCodigo)) f.Focar(FocoOnline.Opcao);
        else if (CheckCollisionPointRec(m, l.Botao)) { f.Focar(FocoOnline.Botao); if (f.Aba == AbaOnline.Criar) f.CriarSala(); else f.Entrar(); }
        else if (CheckCollisionPointRec(m, l.CampoServidor)) f.Focar(FocoOnline.Servidor);
        else if (CheckCollisionPointRec(m, l.Testar)) { f.Focar(FocoOnline.Testar); f.TestarServidor(); }
        else if (CheckCollisionPointRec(m, l.Voltar)) return f.Voltar();
        return false;
    }

    private static bool Sobre(Tela t, Vector2 m)
    {
        Layout l = Layout.Calcular(GetScreenWidth(), GetScreenHeight());
        Rectangle[] alvos = t.Sala != null
            ? new[] { l.Cancelar, l.Copiar }
            : new[] { l.AbaCriar, l.AbaEntrar, l.Botao, l.CampoServidor, l.Testar, l.Voltar,
                t.Aba == AbaOnline.Criar ? l.OpcaoClassico : l.CampoCodigo, t.Aba == AbaOnline.Criar ? l.OpcaoModificado : default };
        return alvos.Any(r => r.Width > 0 && CheckCollisionPointRec(m, r));
    }

    /// <summary>Capturas da T14.5 (sem servidor): criar, entrar, codigo, pareado, erro, fim.</summary>
    public static void Capturar(string cena, string caminho, int largura, int altura)
    {
        const string Inicial = "Crie uma sala e passe o código, ou entre com o código que recebeu.";
        string padrao = Protocolo.EnderecoPadrao;
        Tela tela = cena switch
        {
            "menu" or "criar" => new Tela(AbaOnline.Criar, FocoOnline.Botao, ModoSala.Classico, "", padrao, Inicial, false, null),
            "entrar" => new Tela(AbaOnline.Entrar, FocoOnline.Opcao, ModoSala.Classico, "K7M", padrao, Inicial, false, null),
            "codigo" => new Tela(AbaOnline.Criar, FocoOnline.Botao, ModoSala.Modificado, "", padrao, "", false,
                new Sala(EstadoPreparacao.AguardandoSegundo, "Aguardando o segundo jogador...", "K7M4Q", ModoSala.Modificado, 38, TimeSpan.FromSeconds(521))),
            "pareado" => new Tela(AbaOnline.Criar, FocoOnline.Botao, ModoSala.Modificado, "", padrao, "", false,
                new Sala(EstadoPreparacao.Pareado, "Pareado! Você é o jogador 1.", "K7M4Q", ModoSala.Modificado, 41, null)),
            "erro" => new Tela(AbaOnline.Entrar, FocoOnline.Botao, ModoSala.Classico, "K7M4Q", padrao,
                "A sala K7M4Q não existe (confira o código ou peça um novo).", true, null),
            "fim" => new Tela(AbaOnline.Criar, FocoOnline.Botao, ModoSala.Classico, "", padrao,
                "O outro jogador não respondeu por 10 segundos. A partida foi encerrada.", true, null),
            _ => throw new ArgumentException($"Cena desconhecida: {cena} (criar, entrar, codigo, pareado, erro, fim)."),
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
        finally { Directory.SetCurrentDirectory(anterior); TextoLauncher.Descarregar(); CloseWindow(); }
    }

    private sealed record Sala(EstadoPreparacao Estado, string Mensagem, string? Codigo, ModoSala? Modo, double? Ping, TimeSpan? Restante);

    private sealed record Tela(AbaOnline Aba, FocoOnline Foco, ModoSala Modo, string Codigo, string Servidor, string Estado, bool Erro, Sala? Sala)
    {
        public static Tela De(FluxoOnline f) => new(f.Aba, f.Foco, f.Modo, f.Codigo, f.Servidor, f.Estado, f.EstadoErro,
            f.Preparacao is PreparacaoOnline p ? new Sala(p.Estado, p.Mensagem, p.Codigo, p.Modo, p.PingMs, p.TempoRestante) : null);
    }

    // Desenhado para 1280×720; em outras janelas tudo escala junto (o launcher aceita a partir de 960×540).
    private static float _escala = 1;
    private static int E(float valor) => (int)(valor * _escala);
    private static float Escala(int w, int h) => Math.Clamp(Math.Min(w / 1280f, h / 720f), 0.5f, 3f);

    /// <summary>Retângulos clicáveis, iguais para o desenho e para o mouse.</summary>
    private readonly record struct Layout(
        Rectangle AbaCriar, Rectangle AbaEntrar, Rectangle Painel,
        Rectangle OpcaoClassico, Rectangle OpcaoModificado, Rectangle CampoCodigo,
        Rectangle Botao, Rectangle CampoServidor, Rectangle Testar, Rectangle Estado, Rectangle Voltar,
        Rectangle Copiar, Rectangle Cancelar)
    {
        public static Layout Calcular(int w, int h)
        {
            float e = Escala(w, h);
            float x = 430 * e, direita = w - 50 * e, largura = direita - x;
            float meia = (largura - 4 * e) / 2;
            float opcaoL = (largura - 60 * e - 20 * e) / 2;
            return new Layout(
                AbaCriar: new(x, 36 * e, meia, 56 * e),
                AbaEntrar: new(x + meia + 4 * e, 36 * e, meia, 56 * e),
                Painel: new(x, 92 * e, largura, 430 * e),
                OpcaoClassico: new(x + 30 * e, 156 * e, opcaoL, 100 * e),
                OpcaoModificado: new(x + 30 * e + opcaoL + 20 * e, 156 * e, opcaoL, 100 * e),
                CampoCodigo: new(x + 30 * e, 156 * e, 5 * 84 * e - 12 * e, 100 * e),
                Botao: new(x + 30 * e, 318 * e, 300 * e, 64 * e),
                CampoServidor: new(x + 150 * e, 446 * e, largura - 150 * e - 30 * e - 150 * e, 46 * e),
                Testar: new(direita - 30 * e - 136 * e, 446 * e, 136 * e, 46 * e),
                Estado: new(x, 546 * e, largura, 84 * e),
                Voltar: new(48 * e, 640 * e, 200 * e, 48 * e),
                Copiar: new(x + 40 * e, 268 * e, 300 * e, 44 * e),
                Cancelar: new(x + 40 * e, 520 * e, 260 * e, 56 * e));
        }
    }

    private static void Desenhar(Tela t)
    {
        int w = GetScreenWidth(), h = GetScreenHeight();
        _escala = Escala(w, h);
        Layout l = Layout.Calcular(w, h);
        BeginDrawing();
        ClearBackground(Fundo);
        DrawRectangle(0, 0, E(390), h, Coluna);
        DrawRectangle(E(390), 0, Math.Max(3, E(7)), h, Vermelho);
        Texto("ONLINE", E(48), E(42), E(48), Color.White);
        Texto("SALAS PELO SERVIDOR", E(49), E(98), E(20), Laranja);
        string[] explicacao =
        {
            "Uma pessoa cria a sala e passa", "o código; a outra entra com ele", "e o jogo começa nos dois PCs.", "",
            "Cada um joga com o próprio", "controle (jogador 1 da seção", "CONTROLES).",
        };
        for (int i = 0; i < explicacao.Length; i++) Texto(explicacao[i], E(49), E(150 + i * 26 + (i > 3 ? -6 : 0)), E(18), Cinza);

        if (t.Sala != null) DesenharSala(t.Sala, l, h);
        else DesenharAbas(t, l);
        EndDrawing();
    }

    private static void DesenharAbas(Tela t, Layout l)
    {
        Aba(l.AbaCriar, "CRIAR SALA", t.Aba == AbaOnline.Criar, t.Foco == FocoOnline.Abas && t.Aba == AbaOnline.Criar);
        Aba(l.AbaEntrar, "ENTRAR NA SALA", t.Aba == AbaOnline.Entrar, t.Foco == FocoOnline.Abas && t.Aba == AbaOnline.Entrar);
        DrawRectangleRec(l.Painel, Caixa);
        DrawRectangle((int)l.Painel.X, (int)l.Painel.Y, (int)l.Painel.Width, Math.Max(2, E(3)), Vermelho);
        int x = (int)l.Painel.X + E(30);

        if (t.Aba == AbaOnline.Criar)
        {
            Texto("MODO DA SALA", x, E(122), E(18), Cinza);
            Opcao(l.OpcaoClassico, "CLÁSSICO", "O jogo como no PlayStation.", t.Modo == ModoSala.Classico, t.Foco == FocoOnline.Opcao);
            Opcao(l.OpcaoModificado, "MODIFICADO", "Widescreen 16:9 nos dois PCs.", t.Modo == ModoSala.Modificado, t.Foco == FocoOnline.Opcao);
            Texto("Resolução, filtros, 60 FPS e texturas HD ficam livres para cada um.", x, E(276), E(17), Cinza);
            Botao(l.Botao, "CRIAR SALA", t.Foco == FocoOnline.Botao);
            Texto("Você recebe um código para passar ao outro jogador.", (int)(l.Botao.X + l.Botao.Width) + E(24), (int)l.Botao.Y + E(22), E(16), Cinza);
        }
        else
        {
            Texto("CÓDIGO DA SALA", x, E(122), E(18), Cinza);
            for (int i = 0; i < CodigoSala.Tamanho; i++)
            {
                var caixa = new Rectangle(l.CampoCodigo.X + i * E(84), l.CampoCodigo.Y, E(72), l.CampoCodigo.Height);
                bool atual = t.Foco == FocoOnline.Opcao && i == Math.Min(t.Codigo.Length, CodigoSala.Tamanho - 1);
                DrawRectangleRec(caixa, CaixaClara);
                DrawRectangleLinesEx(caixa, Math.Max(2, E(atual ? 3 : 1)), atual ? Laranja : new Color(70, 76, 82, 255));
                if (i < t.Codigo.Length)
                {
                    string letra = t.Codigo[i].ToString();
                    int tamanho = E(60);
                    Texto(letra, (int)(caixa.X + (caixa.Width - TextoLauncher.Medir(letra, tamanho)) / 2), (int)caixa.Y + E(22), tamanho, Color.White);
                }
            }
            Texto("Digite ou cole (CTRL+V) o código que o outro jogador passou.", x, E(276), E(17), Cinza);
            Botao(l.Botao, "ENTRAR", t.Foco == FocoOnline.Botao);
        }

        // Servidor (nas duas abas).
        Texto("SERVIDOR", x, (int)l.CampoServidor.Y + E(13), E(18), Cinza);
        DrawRectangleRec(l.CampoServidor, CaixaClara);
        DrawRectangleLinesEx(l.CampoServidor, Math.Max(1, E(t.Foco == FocoOnline.Servidor ? 3 : 1)), t.Foco == FocoOnline.Servidor ? Laranja : new Color(70, 76, 82, 255));
        Texto(Encurtar(t.Servidor, (int)l.CampoServidor.Width - E(24), E(18)), (int)l.CampoServidor.X + E(12), (int)l.CampoServidor.Y + E(13), E(18), Valor);
        BotaoSecundario(l.Testar, "TESTAR", t.Foco == FocoOnline.Testar);

        DesenharEstado(t, l);
        BotaoSecundario(l.Voltar, "VOLTAR", false);
        Texto("TAB TROCA A ABA   CIMA/BAIXO NAVEGAR   ENTER CONFIRMAR   ESC VOLTAR", (int)l.Painel.X, E(672), E(16), Cinza);
    }

    private static void DesenharEstado(Tela t, Layout l)
    {
        Rectangle r = l.Estado;
        DrawRectangleRec(r, Caixa);
        DrawRectangle((int)r.X, (int)r.Y, Math.Max(3, E(5)), (int)r.Height, t.Erro ? Vermelho : Laranja);
        Texto("ESTADO", (int)r.X + E(22), (int)r.Y + E(12), E(16), Cinza);
        Color cor = t.Erro ? new Color(255, 130, 110, 255) : Color.White;
        (string linha1, string linha2) = Quebrar(t.Estado, (int)r.Width - E(44), E(20));
        if (linha2.Length == 0) Texto(linha1, (int)r.X + E(22), (int)r.Y + E(42), E(20), cor);
        else { Texto(linha1, (int)r.X + E(22), (int)r.Y + E(34), E(20), cor); Texto(linha2, (int)r.X + E(22), (int)r.Y + E(58), E(20), cor); }
    }

    private static void DesenharSala(Sala s, Layout l, int h)
    {
        int x = (int)l.Painel.X, largura = (int)l.Painel.Width;
        bool pareado = s.Estado == EstadoPreparacao.Pareado;
        DrawRectangle(x, E(36), largura, E(560), Caixa);
        DrawRectangle(x, E(36), Math.Max(3, E(6)), E(560), pareado ? Verde : Laranja);
        if (s.Codigo != null)
        {
            Texto("CÓDIGO DA SALA", x + E(40), E(66), E(22), Cinza);
            Texto(string.Join(' ', s.Codigo.ToCharArray()), x + E(40), E(102), E(120), Color.White);
            if (!pareado) BotaoSecundario(l.Copiar, "COPIAR CÓDIGO (C)", false);
            Texto(s.Mensagem, x + E(40), E(340), E(30), pareado ? new Color(120, 230, 140, 255) : Color.White);
            string detalhes = (s.Modo == ModoSala.Modificado ? "MODO MODIFICADO (WIDESCREEN)" : "MODO CLÁSSICO")
                + (s.Ping is double ping ? $"   PING {ping:0} MS" : "");
            Texto(detalhes, x + E(40), E(390), E(20), Cinza);
            if (!pareado && s.Restante is TimeSpan restante) DesenharContador(restante, x + E(40), E(438), largura - E(80));
        }
        else
        {
            Texto(s.Mensagem, x + E(40), E(100), E(30), Color.White);
        }
        if (pareado) Texto("ABRINDO O JOGO...", x + E(40), E(536), E(20), Cinza);
        else BotaoSecundario(l.Cancelar, "CANCELAR (ESC)", false);
    }

    /// <summary>Contador da expiração: tempo que falta e uma barra que esvazia (vermelha no último minuto).</summary>
    private static void DesenharContador(TimeSpan restante, int x, int y, int largura)
    {
        const double Total = 600;
        string texto = $"A SALA EXPIRA EM {(int)restante.TotalMinutes}:{restante.Seconds:00}";
        bool fim = restante.TotalSeconds <= 60;
        Texto(texto, x, y, E(20), fim ? new Color(255, 130, 110, 255) : Valor);
        int barraY = y + E(34);
        DrawRectangle(x, barraY, largura, E(10), CaixaClara);
        double fracao = Math.Clamp(restante.TotalSeconds / Total, 0, 1);
        DrawRectangle(x, barraY, (int)(largura * fracao), E(10), fim ? Vermelho : Laranja);
    }

    private static void Aba(Rectangle r, string texto, bool ativa, bool foco)
    {
        DrawRectangleRec(r, ativa ? Selecao : Caixa);
        if (foco) DrawRectangleLinesEx(r, Math.Max(2, E(3)), Laranja);
        int tamanho = E(22);
        Texto(texto, (int)(r.X + (r.Width - TextoLauncher.Medir(texto, tamanho)) / 2), (int)r.Y + E(18), tamanho, ativa ? Color.White : Cinza);
    }

    private static void Opcao(Rectangle r, string titulo, string descricao, bool escolhida, bool foco)
    {
        DrawRectangleRec(r, escolhida ? Selecao : CaixaClara);
        DrawRectangleLinesEx(r, Math.Max(2, E(escolhida || foco ? 3 : 1)), foco && escolhida ? Laranja : escolhida ? VermelhoClaro : new Color(70, 76, 82, 255));
        DrawCircle((int)r.X + E(28), (int)r.Y + E(32), E(9), escolhida ? Laranja : new Color(90, 96, 102, 255));
        if (escolhida) DrawCircle((int)r.X + E(28), (int)r.Y + E(32), E(4), Color.White);
        Texto(titulo, (int)r.X + E(48), (int)r.Y + E(20), E(24), Color.White);
        Texto(descricao, (int)r.X + E(48), (int)r.Y + E(58), E(16), escolhida ? Color.White : Cinza);
    }

    private static void Botao(Rectangle r, string texto, bool foco)
    {
        DrawRectangleRec(r, VermelhoClaro);
        if (foco) DrawRectangleLinesEx(r, Math.Max(2, E(3)), Valor);
        int tamanho = E(26);
        Texto(texto, (int)(r.X + (r.Width - TextoLauncher.Medir(texto, tamanho)) / 2), (int)(r.Y + (r.Height - tamanho * 0.8f) / 2) - E(2), tamanho, Color.White);
    }

    private static void BotaoSecundario(Rectangle r, string texto, bool foco)
    {
        DrawRectangleRec(r, CaixaClara);
        DrawRectangleLinesEx(r, Math.Max(1, E(foco ? 3 : 1)), foco ? Laranja : new Color(90, 96, 102, 255));
        int tamanho = E(18);
        Texto(texto, (int)(r.X + (r.Width - TextoLauncher.Medir(texto, tamanho)) / 2), (int)(r.Y + (r.Height - tamanho * 0.8f) / 2) - E(1), tamanho, Color.White);
    }

    /// <summary>Quebra em duas linhas no último espaço que cabe (mensagens de erro do servidor podem ser longas).</summary>
    private static (string, string) Quebrar(string texto, int largura, int tamanho)
    {
        if (TextoLauncher.Medir(texto, tamanho) <= largura) return (texto, "");
        int corte = texto.Length;
        while ((corte = texto.LastIndexOf(' ', corte - 1)) > 0)
            if (TextoLauncher.Medir(texto[..corte], tamanho) <= largura) return (texto[..corte], texto[(corte + 1)..]);
        return (texto, "");
    }

    private static string Encurtar(string texto, int largura, int tamanho)
    {
        if (TextoLauncher.Medir(texto, tamanho) <= largura) return texto;
        while (texto.Length > 4 && TextoLauncher.Medir("..." + texto, tamanho) > largura) texto = texto[1..];
        return "..." + texto;
    }

    /// <summary>Texto com a fonte do launcher (Barlow, com acentos).</summary>
    private static void Texto(string texto, int x, int y, int tamanho, Color cor) => TextoLauncher.Desenhar(texto, x, y, tamanho, cor);
}
