#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public static class EditorControlesRaylib
{
    public static void Executar(ConfiguracaoControles controles) => ExecutarInterno(controles, null);

    public static void Capturar(ConfiguracaoControles controles, string caminho, int largura, int altura)
    {
        string completo = Path.GetFullPath(caminho);
        string pasta = Path.GetDirectoryName(completo)!;
        Directory.CreateDirectory(pasta);
        string anterior = Directory.GetCurrentDirectory();
        try
        {
            Directory.SetCurrentDirectory(pasta);
            SetConfigFlags(ConfigFlags.VSyncHint);
            InitWindow(largura, altura, "Fighting Force 1 — Controles");
            ExecutarInterno(controles, Path.GetFileName(completo));
        }
        finally
        {
            TextoLauncher.Descarregar();
            EstadoJanela.LimparAntesDeFechar();
            CloseWindow();
            Directory.SetCurrentDirectory(anterior);
        }
    }

    private static void ExecutarInterno(ConfiguracaoControles controles, string? captura)
    {
        ArgumentNullException.ThrowIfNull(controles);
        controles.Normalizar();
        int porta = 0;
        int selecionado = 0;
        bool capturando = false;
        double inicioCaptura = 0;
        int quadrosDesenhados = 0;

        while (!WindowShouldClose())
        {
            ConfiguracaoJogador jogador = controles.Obter(porta);
            if (capturando)
            {
                if (IsKeyPressed(KeyboardKey.Escape))
                    capturando = false;
                else if (GetTime() - inicioCaptura > 0.2)
                    capturando = Capturar(jogador, (BotaoPs1)selecionado);
            }
            else
            {
                if (IsKeyPressed(KeyboardKey.Escape))
                    return;
                if (IsKeyPressed(KeyboardKey.Up)) selecionado = (selecionado + 15) % 16;
                if (IsKeyPressed(KeyboardKey.Down)) selecionado = (selecionado + 1) % 16;
                if (IsKeyPressed(KeyboardKey.Left) || IsKeyPressed(KeyboardKey.Right)
                    || IsKeyPressed(KeyboardKey.Tab))
                    porta = 1 - porta;
                if (IsKeyPressed(KeyboardKey.T))
                    jogador.Fonte = (FonteEntrada)(((int)jogador.Fonte + 1) % 3);
                if (IsKeyPressed(KeyboardKey.G))
                    jogador.IndiceGamepad = (jogador.IndiceGamepad + 1) % 8;
                if (IsKeyPressed(KeyboardKey.R))
                    jogador.RestaurarPadrao(porta);
                if (IsKeyPressed(KeyboardKey.Comma))
                    jogador.ZonaMorta = Math.Max(0.05f, jogador.ZonaMorta - 0.05f);
                if (IsKeyPressed(KeyboardKey.Period))
                    jogador.ZonaMorta = Math.Min(0.95f, jogador.ZonaMorta + 0.05f);
                if (IsKeyPressed(KeyboardKey.Enter)
                    || IsGamepadButtonPressed(jogador.IndiceGamepad, GamepadButton.RightFaceDown))
                {
                    capturando = true;
                    inicioCaptura = GetTime();
                }
            }

            BeginDrawing();
            Desenhar(controles, porta, selecionado, capturando);
            EndDrawing();
            quadrosDesenhados++;
            if (captura != null && quadrosDesenhados >= 3)
            {
                TakeScreenshot(captura);
                return;
            }
        }
    }

    private static bool Capturar(ConfiguracaoJogador jogador, BotaoPs1 botao)
    {
        if (jogador.Fonte is FonteEntrada.Automatico or FonteEntrada.Teclado)
        {
            int tecla = (int)GetKeyPressed();
            if (tecla > 0 && tecla != (int)KeyboardKey.Enter)
            {
                jogador.Teclas[botao] = tecla;
                return false;
            }
        }
        if (jogador.Fonte is FonteEntrada.Automatico or FonteEntrada.Gamepad)
        {
            int fisico = (int)GetGamepadButtonPressed();
            if (fisico > 0)
            {
                jogador.BotoesGamepad[botao] = fisico;
                return false;
            }
        }
        return true;
    }

    private static void Desenhar(ConfiguracaoControles controles, int porta, int selecionado, bool capturando)
    {
        int w = GetScreenWidth();
        int h = GetScreenHeight();
        ConfiguracaoJogador jogador = controles.Obter(porta);
        IReadOnlySet<BotaoPs1> conflitos = jogador.Fonte == FonteEntrada.Gamepad
            ? jogador.ConflitosGamepad()
            : jogador.ConflitosTeclado();

        ClearBackground(new Color(8, 10, 13, 255));
        DrawRectangle(0, 0, w, 118, new Color(18, 21, 26, 255));
        DrawRectangle(0, 112, w, 6, new Color(211, 61, 34, 255));
        TextoLauncher.Desenhar("CONTROLES", 44, 26, 38, Color.White);
        TextoLauncher.Desenhar($"JOGADOR {porta + 1}  //  {jogador.Fonte.ToString().ToUpperInvariant()}  //  GAMEPAD {jogador.IndiceGamepad}",
            46, 76, 18, new Color(221, 115, 64, 255));

        for (int i = 0; i < 16; i++)
        {
            int coluna = i / 8;
            int linha = i % 8;
            int x = 44 + coluna * 340;
            int y = 146 + linha * 52;
            const int largura = 310;
            bool ativo = i == selecionado;
            BotaoPs1 botao = (BotaoPs1)i;
            Color fundo = ativo ? new Color(142, 37, 27, 255) : new Color(28, 33, 39, 255);
            if (conflitos.Contains(botao))
                fundo = ativo ? new Color(170, 82, 18, 255) : new Color(102, 58, 20, 255);
            DrawRectangle(x, y, largura, 42, fundo);
            if (ativo) DrawRectangle(x - 6, y, 4, 42, new Color(238, 101, 47, 255));
            TextoLauncher.Desenhar(botao.ToString().ToUpperInvariant(), x + 12, y + 11, 18, Color.White);
            string valor = NomeEntrada(jogador, botao);
            int tw = TextoLauncher.Medir(valor, 15);
            TextoLauncher.Desenhar(valor, x + largura - tw - 12, y + 13, 15,
                conflitos.Contains(botao) ? new Color(255, 198, 91, 255) : new Color(174, 182, 190, 255));
        }

        int painelX = Math.Max(870, w - 360);
        if (painelX + 320 <= w)
        {
            bool conectado = IsGamepadAvailable(jogador.IndiceGamepad);
            ushort mascara = MapeadorControles.Ler(jogador, conectado,
                tecla => IsKeyDown((KeyboardKey)tecla),
                fisico => IsGamepadButtonDown(jogador.IndiceGamepad, (GamepadButton)fisico),
                GetGamepadAxisMovement(jogador.IndiceGamepad, GamepadAxis.LeftX),
                GetGamepadAxisMovement(jogador.IndiceGamepad, GamepadAxis.LeftY));
            DrawRectangle(painelX, 146, 310, 280, new Color(20, 24, 29, 240));
            TextoLauncher.Desenhar("TESTE EM TEMPO REAL", painelX + 18, 164, 19, Color.White);
            TextoLauncher.Desenhar($"MASCARA PS1  0x{mascara:X4}", painelX + 18, 204, 18, new Color(228, 106, 54, 255));
            TextoLauncher.Desenhar(conectado ? "GAMEPAD CONECTADO" : "GAMEPAD DESCONECTADO", painelX + 18, 240, 15,
                conectado ? new Color(100, 220, 140, 255) : new Color(224, 102, 76, 255));
            TextoLauncher.Desenhar($"ZONA MORTA  {jogador.ZonaMorta:0.00}", painelX + 18, 273, 15,
                new Color(181, 189, 196, 255));
            TextoLauncher.Desenhar(conflitos.Count == 0 ? "SEM CONFLITOS" : $"CONFLITOS: {conflitos.Count}",
                painelX + 18, 306, 15, conflitos.Count == 0
                    ? new Color(100, 220, 140, 255) : new Color(255, 190, 72, 255));
        }

        if (capturando)
        {
            DrawRectangle(0, h - 112, w, 112, new Color(133, 30, 23, 248));
            TextoLauncher.Desenhar("PRESSIONE A NOVA TECLA OU BOTÃO", 44, h - 82, 25, Color.White);
            TextoLauncher.Desenhar("ESC CANCELA", 44, h - 45, 15, new Color(236, 193, 175, 255));
        }
        else
        {
            DrawRectangle(0, h - 82, w, 82, new Color(15, 18, 22, 248));
            TextoLauncher.Desenhar("CIMA/BAIXO SELECIONA   ESQ/DIR JOGADOR   ENTER REMAPEAR   T FONTE   G GAMEPAD",
                44, h - 57, 14, new Color(201, 207, 212, 255));
            TextoLauncher.Desenhar(",/. ZONA MORTA   R RESTAURAR PADRÃO   ESC VOLTAR", 44, h - 31, 14,
                new Color(151, 160, 168, 255));
        }
    }

    private static string NomeEntrada(ConfiguracaoJogador jogador, BotaoPs1 botao)
    {
        if (jogador.Fonte == FonteEntrada.Gamepad)
            return ((GamepadButton)jogador.BotoesGamepad[botao]).ToString().ToUpperInvariant();
        string tecla = ((KeyboardKey)jogador.Teclas[botao]).ToString().ToUpperInvariant();
        return jogador.Fonte == FonteEntrada.Automatico ? "KEY " + tecla : tecla;
    }
}
