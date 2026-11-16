#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public static class EditorOnlineRaylib
{
    public static void Executar(ConfiguracaoOnline online)
    {
        int item = 0; Task<ResultadoDiagnostico>? teste = null; CancellationTokenSource? cancelamento = null;
        string estado = "Nenhuma conexão aberta.";
        try
        {
            while (!WindowShouldClose())
            {
                if (teste?.IsCompleted == true) { estado = teste.GetAwaiter().GetResult().Mensagem + (teste.Result.LatenciaMs is long ms ? $"  {ms} ms" : ""); teste = null; cancelamento?.Dispose(); cancelamento = null; }
                if (IsKeyPressed(KeyboardKey.Down)) item = (item + 1) % 6;
                if (IsKeyPressed(KeyboardKey.Up)) item = (item + 5) % 6;
                if (IsKeyPressed(KeyboardKey.Left) || IsKeyPressed(KeyboardKey.Right) || IsKeyPressed(KeyboardKey.Enter))
                {
                    int d = IsKeyPressed(KeyboardKey.Left) ? -1 : 1;
                    if (item == 1) online.Papel = online.Papel == PapelOnline.Hospedar ? PapelOnline.Entrar : PapelOnline.Hospedar;
                    if (item == 3) online.Porta = Math.Clamp(online.Porta + d, 1, 65535);
                    if (item == 4) online.AtrasoEntrada = Math.Clamp(online.AtrasoEntrada + d, 0, 12);
                    if (item == 5 && teste == null) { cancelamento = new CancellationTokenSource(); teste = DiagnosticoRede.TestarAsync(online.Endereco, online.Porta, TimeSpan.FromSeconds(3), cancelamento.Token); estado = "Testando somente após comando explícito..."; }
                }
                if (IsKeyPressed(KeyboardKey.C) && teste != null) cancelamento?.Cancel();
                if (IsKeyPressed(KeyboardKey.Escape)) break;
                Desenhar(online, item, estado, teste != null);
            }
        }
        finally { cancelamento?.Cancel(); cancelamento?.Dispose(); online.Normalizar(); }
    }

    private static void Desenhar(ConfiguracaoOnline o, int item, string estado, bool testando)
    {
        BeginDrawing(); ClearBackground(new Color(8, 10, 12, 255)); DrawRectangle(0, 0, 390, GetScreenHeight(), new Color(19, 22, 25, 255)); DrawRectangle(390, 0, 7, GetScreenHeight(), new Color(191, 48, 31, 255));
        DrawText("ONLINE", 48, 42, 48, Color.White); DrawText("EXPERIMENTAL", 49, 98, 20, new Color(242, 105, 47, 255));
        DrawText("Sem matchmaking publico ou relay.", 440, 52, 18, Color.LightGray);
        string[] n = { "NOME", "PAPEL", "ENDERECO", "PORTA", "ATRASO DE ENTRADA", "TESTAR CONECTIVIDADE" };
        string[] v = { o.NomeJogador, o.Papel.ToString(), o.Endereco, o.Porta.ToString(), $"{o.AtrasoEntrada} quadros", testando ? "CANCELAR: C" : "ENTER" };
        for (int i = 0; i < n.Length; i++) { int y = 150 + i * 56; if (i == item) DrawRectangle(430, y - 12, GetScreenWidth() - 480, 44, new Color(142, 36, 27, 220)); DrawText(n[i], 452, y, 18, Color.White); DrawText(v[i], 820, y, 18, new Color(255, 194, 117, 255)); }
        DrawRectangle(430, 510, GetScreenWidth() - 480, 70, new Color(25, 29, 32, 255)); DrawText("ESTADO", 452, 526, 15, Color.Gray); DrawText(estado, 452, 550, 16, Color.White);
        DrawText("Visitar esta tela nunca inicia uma conexao.", 440, GetScreenHeight() - 48, 14, Color.Gray); EndDrawing();
    }
}
