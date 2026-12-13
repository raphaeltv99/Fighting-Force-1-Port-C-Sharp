#nullable enable
// T13.3 — Tela DISCO do launcher: arrastar o .cue/.bin para a janela, colar o caminho (CTRL+V) ou PROCURAR.
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public static class EditorDiscoRaylib
{
    public static void Executar(ConfiguracaoDisco disco, string? aviso = null) => ExecutarInterno(disco, aviso, null);

    public static void Capturar(ConfiguracaoDisco disco, string caminho, int largura, int altura)
    {
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        // O Raylib grava a captura na pasta de trabalho do momento em que a janela é criada.
        string anterior = Directory.GetCurrentDirectory();
        Directory.SetCurrentDirectory(Path.GetDirectoryName(completo)!);
        bool janelaPropria = !IsWindowReady();
        try
        {
            if (janelaPropria) { SetConfigFlags(ConfigFlags.VSyncHint); InitWindow(largura, altura, "Fighting Force 1 - Disco"); SetExitKey(KeyboardKey.Null); }
            ExecutarInterno(disco, null, Path.GetFileName(completo));
        }
        finally { if (janelaPropria) { TextoLauncher.Descarregar(); EstadoJanela.LimparAntesDeFechar(); CloseWindow(); } Directory.SetCurrentDirectory(anterior); }
    }

    private static void DesenharTela(ConfiguracaoDisco disco, string? aviso, bool esperando, bool sobreProcurar = false)
    {
        int x = 440, w = Math.Max(400, GetScreenWidth() - 490);
        var procurar = new Rectangle(x - 10 + w - 170, 136, 170, 46);
        var caixaCaminho = new Rectangle(x - 10, 136, w - 182, 46);
        ResultadoDisco r = ValidadorDisco.Validar(disco.Caminho);
        Color corEstado = r.Estado switch
        {
            EstadoDisco.Valido => new Color(92, 200, 110, 255),
            EstadoDisco.ValidoSemMusica => new Color(240, 190, 70, 255),
            EstadoDisco.Incompativel => new Color(235, 80, 60, 255),
            _ => new Color(185, 191, 196, 255),
        };
        string simbolo = r.Estado switch { EstadoDisco.Valido => "OK", EstadoDisco.ValidoSemMusica => "!", EstadoDisco.Incompativel => "X", _ => "?" };

        BeginDrawing(); ClearBackground(new Color(8, 10, 12, 255));
        DrawRectangle(0, 0, 390, GetScreenHeight(), new Color(19, 22, 25, 255));
        DrawRectangle(390, 0, 7, GetScreenHeight(), new Color(191, 48, 31, 255));
        TextoLauncher.Desenhar("DISCO", 48, 42, 48, Color.White); TextoLauncher.Desenhar("IMAGEM DO FIGHTING FORCE", 49, 98, 16, new Color(220, 92, 47, 255));
        TextoLauncher.Desenhar("O jogo roda a partir da", 49, 140, 15, Color.LightGray);
        TextoLauncher.Desenhar("imagem do SEU disco de PS1", 49, 162, 15, Color.LightGray);
        TextoLauncher.Desenhar("(Fighting Force, EUA,", 49, 184, 15, Color.LightGray);
        TextoLauncher.Desenhar("SLUS-00433).", 49, 206, 15, Color.LightGray);
        TextoLauncher.Desenhar("Nenhum arquivo do jogo", 49, 240, 15, Color.Gray);
        TextoLauncher.Desenhar("vem com o programa.", 49, 262, 15, Color.Gray);

        if (aviso != null) { DrawRectangle(x - 10, 40, w, 40, new Color(120, 32, 24, 230)); TextoLauncher.Desenhar(Ascii(aviso), x, 52, 18, Color.White); }
        TextoLauncher.Desenhar("IMAGEM ESCOLHIDA", x, 110, 18, new Color(160, 167, 173, 255));
        DrawRectangleRec(caixaCaminho, new Color(24, 28, 31, 255));
        TextoLauncher.Desenhar(Ascii(Encurtar(disco.Caminho.Length == 0 ? "(nenhuma)" : disco.Caminho, (int)caixaCaminho.Width - 30)), x, 150, 18, Color.White);
        DrawRectangleRec(procurar, sobreProcurar ? new Color(214, 64, 40, 255) : new Color(191, 48, 31, 255));
        TextoLauncher.Desenhar("PROCURAR...", (int)(procurar.X + (procurar.Width - TextoLauncher.Medir("PROCURAR...", 18)) / 2), 150, 18, Color.White);
        DrawCircle(x + 8, 222, 12, corEstado);
        TextoLauncher.Desenhar(simbolo, x + (simbolo.Length > 1 ? 0 : 5), 214, 16, Color.Black);
        int yMensagem = 213;
        foreach (string linha in Quebrar(Ascii(r.Mensagem), w - 60, 3))
        {
            TextoLauncher.Desenhar(linha, x + 32, yMensagem, 18, corEstado);
            yMensagem += 26;
        }

        int y = Math.Max(300, yMensagem + 40);
        int yTitulo = y;
        foreach (string linha in new[]
        {
            "COMO ESCOLHER:",
            "- clique em PROCURAR (ou CTRL+O) e escolha o arquivo .cue do disco;",
            "- ou arraste o arquivo .cue (ou o .bin) para esta janela;",
            "- ou copie o caminho do arquivo e aperte CTRL+V aqui.",
            "Formatos: .cue com .bin/.img (tambem .ecm) e .bin sozinho (sem musica).",
            ".iso nao serve: nao guarda os setores completos nem as musicas do CD.",
        })
        {
            TextoLauncher.Desenhar(linha, x, y, 17, y == yTitulo ? new Color(232, 178, 139, 255) : Color.LightGray);
            y += 30;
        }
        TextoLauncher.Desenhar("CTRL+O PROCURAR   DEL LIMPAR   ENTER / ESC VOLTAR", x, GetScreenHeight() - 50, 16, Color.LightGray);
        if (esperando)
        {
            DrawRectangle(0, 0, GetScreenWidth(), GetScreenHeight(), new Color(0, 0, 0, 170));
            const string texto = "Escolha o arquivo na janela que abriu.";
            TextoLauncher.Desenhar(texto, (GetScreenWidth() - TextoLauncher.Medir(texto, 24)) / 2, GetScreenHeight() / 2 - 12, 24, Color.White);
        }
        EndDrawing();
    }

    /// <summary>Aceita um caminho arrastado ou colado: tira aspas e espaços, e troca .bin com .cue ao lado pelo .cue.</summary>
    public static string NormalizarEntrada(string texto)
    {
        string caminho = texto.Trim().Trim('"').Trim();
        if (caminho.Length == 0) return string.Empty;
        caminho = Path.GetFullPath(caminho);
        string extensao = Path.GetExtension(caminho).ToLowerInvariant();
        if (extensao is ".bin" or ".img" or ".ecm")
        {
            // .img.ecm / .bin.ecm: o .cue tem o nome sem o .ecm.
            string semEcm = extensao == ".ecm" ? caminho[..^4] : caminho;
            string cue = Path.ChangeExtension(semEcm, ".cue");
            if (File.Exists(cue)) return cue;
        }
        return caminho;
    }

    private static void ExecutarInterno(ConfiguracaoDisco disco, string? aviso, string? captura)
    {
        int quadros = 0;
        Task<(string? Caminho, string? Erro)>? escolha = null;
        while (!WindowShouldClose())
        {
            // A janela PROCURAR roda à parte; enquanto ela está aberta esta tela só se desenha (sem ler teclas).
            bool esperandoEscolha = escolha != null;
            if (escolha is { IsCompleted: true })
            {
                var (escolhido, erroDialogo) = escolha.Result;
                escolha = null;
                if (escolhido != null) { disco.Caminho = NormalizarEntrada(escolhido); aviso = null; }
                else if (erroDialogo != null) aviso = erroDialogo;
            }
            if (esperandoEscolha) { DesenharTela(disco, aviso, true); continue; }

            if (IsFileDropped())
            {
                FilePathList arquivos = LoadDroppedFiles();
                try
                {
                    unsafe { if (arquivos.Count > 0) disco.Caminho = NormalizarEntrada(new string((sbyte*)arquivos.Paths[0])); }
                }
                finally { UnloadDroppedFiles(arquivos); }
                aviso = null;
            }
            bool ctrl = IsKeyDown(KeyboardKey.LeftControl) || IsKeyDown(KeyboardKey.RightControl);
            if (ctrl && IsKeyPressed(KeyboardKey.V))
            {
                string? colado = GetClipboardText_();
                if (!string.IsNullOrWhiteSpace(colado)) { disco.Caminho = NormalizarEntrada(colado); aviso = null; }
            }
            if (IsKeyPressed(KeyboardKey.Delete)) { disco.Caminho = string.Empty; aviso = null; }

            int x = 440, w = Math.Max(400, GetScreenWidth() - 490);
            var procurar = new Rectangle(x - 10 + w - 170, 136, 170, 46);
            var caixaCaminho = new Rectangle(x - 10, 136, w - 182, 46);
            bool sobreProcurar = CheckCollisionPointRec(GetMousePosition(), procurar);
            if (captura == null) SetMouseCursor(sobreProcurar ? MouseCursor.PointingHand : MouseCursor.Default);
            if ((sobreProcurar && IsMouseButtonPressed(MouseButton.Left)) || (ctrl && IsKeyPressed(KeyboardKey.O)))
            {
                string? pasta = disco.Caminho.Length > 0 ? Path.GetDirectoryName(disco.Caminho) : null;
                nint dona;
                unsafe { dona = (nint)GetWindowHandle(); }
                escolha = DialogoArquivo.IniciarEscolhaImagemDisco(pasta != null && Directory.Exists(pasta) ? pasta : null, dona);
                SetMouseCursor(MouseCursor.Default);
                DesenharTela(disco, aviso, true);
                continue;
            }
            if (IsKeyPressed(KeyboardKey.Escape) || IsKeyPressed(KeyboardKey.Enter)) break;

            DesenharTela(disco, aviso, false, sobreProcurar);
            if (captura != null && ++quadros >= 3) { TakeScreenshot(captura); break; }
        }
        if (captura == null) SetMouseCursor(MouseCursor.Default);
        disco.Normalizar();
    }

    /// <summary>Quebra o texto em linhas que cabem na largura (no máximo 'maximo' linhas).</summary>
    internal static List<string> Quebrar(string texto, int larguraMaxima, int maximo)
    {
        var linhas = new List<string>();
        string atual = "";
        foreach (string palavra in texto.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string tentativa = atual.Length == 0 ? palavra : atual + " " + palavra;
            if (atual.Length > 0 && TextoLauncher.Medir(tentativa, 18) > larguraMaxima)
            {
                linhas.Add(atual);
                atual = palavra;
            }
            else atual = tentativa;
        }
        if (atual.Length > 0) linhas.Add(atual);
        if (linhas.Count > maximo) { linhas = linhas.Take(maximo).ToList(); linhas[^1] += " ..."; }
        return linhas;
    }

    private static string Encurtar(string texto, int larguraMaxima)
    {
        if (TextoLauncher.Medir(Ascii(texto), 18) <= larguraMaxima) return texto;
        while (texto.Length > 8 && TextoLauncher.Medir(Ascii("..." + texto), 18) > larguraMaxima) texto = texto[1..];
        return "..." + texto;
    }

    /// <summary>A fonte padrão do Raylib só tem ASCII: tira os acentos.</summary>
    internal static string Ascii(string texto) => new(texto.Normalize(System.Text.NormalizationForm.FormD)
        .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
        .Select(c => c < 128 ? c : '?').ToArray());
}
