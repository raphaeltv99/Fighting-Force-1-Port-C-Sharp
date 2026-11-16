using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

public enum ResultadoLauncher
{
    Jogar,
    Sair
}

public static class LauncherRaylib
{
    public static ResultadoLauncher Executar(ConfiguracaoUsuario configuracao)
    {
        ArgumentNullException.ThrowIfNull(configuracao);
        SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
        InitWindow(960, 540, "Fighting Force 1 — Configuração");
        SetTargetFPS(60);

        try
        {
            while (!WindowShouldClose())
            {
                Rectangle jogar = BotaoCentral(0);
                Rectangle sair = BotaoCentral(1);
                Vector2 mouse = GetMousePosition();

                if (IsKeyPressed(KeyboardKey.Enter)
                    || (CheckCollisionPointRec(mouse, jogar) && IsMouseButtonPressed(MouseButton.Left)))
                {
                    configuracao.UltimaSecao = "Jogar";
                    return ResultadoLauncher.Jogar;
                }
                if (IsKeyPressed(KeyboardKey.Escape)
                    || (CheckCollisionPointRec(mouse, sair) && IsMouseButtonPressed(MouseButton.Left)))
                    return ResultadoLauncher.Sair;

                BeginDrawing();
                ClearBackground(new Color(15, 18, 22, 255));
                DrawText("FIGHTING FORCE", 48, 42, 42, new Color(230, 88, 45, 255));
                DrawText("CONFIGURAÇÃO DE PC", 51, 91, 18, new Color(188, 194, 201, 255));
                DesenharBotao(jogar, "JOGAR", CheckCollisionPointRec(mouse, jogar));
                DesenharBotao(sair, "SAIR", CheckCollisionPointRec(mouse, sair));
                DrawText("ENTER confirma  •  ESC sai", 48, GetScreenHeight() - 42, 18,
                    new Color(132, 140, 150, 255));
                EndDrawing();
            }

            return ResultadoLauncher.Sair;
        }
        finally
        {
            CloseWindow();
        }
    }

    private static Rectangle BotaoCentral(int indice) =>
        new(Math.Max(48, GetScreenWidth() / 2f - 220), 190 + indice * 82, 440, 58);

    private static void DesenharBotao(Rectangle area, string texto, bool ativo)
    {
        Color fundo = ativo ? new Color(178, 48, 28, 255) : new Color(40, 46, 54, 255);
        DrawRectangleRec(area, fundo);
        DrawRectangleLinesEx(area, 2, new Color(220, 95, 53, 255));
        int largura = MeasureText(texto, 24);
        DrawText(texto, (int)(area.X + (area.Width - largura) / 2), (int)area.Y + 16, 24, Color.White);
    }
}
