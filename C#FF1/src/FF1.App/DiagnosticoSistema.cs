#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public sealed record ItemDiagnostico(string Nome, bool Ok, string Detalhe);

public static class DiagnosticoSistema
{
    public static IReadOnlyList<ItemDiagnostico> Coletar(ConfiguracaoUsuario config, string? pastaDados = null)
    {
        var itens = new List<ItemDiagnostico>();
        if (pastaDados != null)
        {
            string exe = Path.Combine(pastaDados, "iso", "GAME.EXE");
            string disco = Path.Combine(pastaDados, "DISC01.bin");
            itens.Add(new("GAME.EXE", File.Exists(exe), File.Exists(exe) ? exe : "Ausente: informe --dados CAMINHO."));
            itens.Add(new("DISC01.bin", File.Exists(disco), File.Exists(disco) ? disco : "Imagem do disco ausente."));
        }
        try { Directory.CreateDirectory(config.Saves.PastaPerfilAtivo); string teste = Path.Combine(config.Saves.PastaPerfilAtivo, ".acesso"); File.WriteAllText(teste, "ok"); File.Delete(teste); itens.Add(new("Saves", true, config.Saves.PastaPerfilAtivo)); }
        catch (Exception ex) { itens.Add(new("Saves", false, "Sem acesso: " + ex.Message)); }
        itens.Add(new("Configuração", true, $"Schema {config.Versao}; perfil {config.Saves.PerfilAtivo}"));
        itens.Add(new("Online", true, "Experimental; conexão somente sob comando."));
        return itens;
    }
}

public static class DiagnosticoRaylib
{
    public static void Executar(ConfiguracaoUsuario config)
    {
        IReadOnlyList<ItemDiagnostico> itens = DiagnosticoSistema.Coletar(config);
        while (!WindowShouldClose())
        {
            if (IsKeyPressed(KeyboardKey.Escape) || IsKeyPressed(KeyboardKey.Enter)) break;
            BeginDrawing(); ClearBackground(new Color(8, 10, 12, 255)); DrawRectangle(0, 0, 390, GetScreenHeight(), new Color(19, 22, 25, 255)); DrawRectangle(390, 0, 7, GetScreenHeight(), new Color(191, 48, 31, 255));
            DrawText("DIAGNOSTICO", 48, 42, 35, Color.White); DrawText("ESTADO DA PLATAFORMA", 49, 98, 16, new Color(220, 92, 47, 255));
            for (int i = 0; i < itens.Count; i++) { int y = 130 + i * 82; ItemDiagnostico x = itens[i]; DrawRectangle(430, y, GetScreenWidth() - 480, 64, new Color(24, 28, 31, 255)); DrawCircle(456, y + 22, 7, x.Ok ? Color.Green : Color.Red); DrawText(x.Nome, 476, y + 11, 19, Color.White); DrawText(x.Detalhe.Length > 75 ? x.Detalhe[..75] : x.Detalhe, 452, y + 38, 14, Color.Gray); }
            DrawText("ENTER / ESC VOLTAR", 440, GetScreenHeight() - 48, 14, Color.Gray); EndDrawing();
        }
    }
}
