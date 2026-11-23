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
            string disco = Path.Combine(pastaDados, "DISC01.bin");
            itens.Add(new("Imagem do disco", File.Exists(disco), File.Exists(disco) ? disco : "Ausente: informe --dados CAMINHO."));
            if (File.Exists(disco))
            {
                // T13.1: o GAME.EXE é lido e conferido dentro da imagem.
                try { using var imagem = new FF1.Psx.Cd.ImagemCd(disco); FF1.Psx.Cd.DiscoJogo.LerGameExe(imagem); itens.Add(new("GAME.EXE (no disco)", true, "Fighting Force EUA, SLUS-00433")); }
                catch (Exception ex) { itens.Add(new("GAME.EXE (no disco)", false, ex.Message)); }
            }
        }
        ResultadoDisco imagemJogador = ValidadorDisco.Validar(config.Disco.Caminho);
        itens.Add(new("Imagem do jogador", imagemJogador.PodeJogar, config.Disco.Caminho.Length == 0 ? imagemJogador.Mensagem : $"{config.Disco.Caminho} - {imagemJogador.Mensagem}"));
        try { Directory.CreateDirectory(config.Saves.PastaPerfilAtivo); string teste = Path.Combine(config.Saves.PastaPerfilAtivo, ".acesso"); File.WriteAllText(teste, "ok"); File.Delete(teste); itens.Add(new("Saves", true, config.Saves.PastaPerfilAtivo)); }
        catch (Exception ex) { itens.Add(new("Saves", false, "Sem acesso: " + ex.Message)); }
        itens.Add(new("Configuração", true, $"Schema {config.Versao}; perfil {config.Saves.PerfilAtivo}"));
        itens.Add(new("Online", true, $"Servidor {config.Online.Servidor} (conexão só ao criar ou entrar numa sala)."));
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
            TextoLauncher.Desenhar("DIAGNOSTICO", 48, 42, 35, Color.White); TextoLauncher.Desenhar("ESTADO DA PLATAFORMA", 49, 98, 16, new Color(220, 92, 47, 255));
            for (int i = 0; i < itens.Count; i++) { int y = 130 + i * 82; ItemDiagnostico x = itens[i]; DrawRectangle(430, y, GetScreenWidth() - 480, 64, new Color(24, 28, 31, 255)); DrawCircle(456, y + 22, 7, x.Ok ? Color.Green : Color.Red); TextoLauncher.Desenhar(x.Nome, 476, y + 11, 19, Color.White); TextoLauncher.Desenhar(x.Detalhe.Length > 75 ? x.Detalhe[..75] : x.Detalhe, 452, y + 38, 14, Color.Gray); }
            TextoLauncher.Desenhar("ENTER / ESC VOLTAR", 440, GetScreenHeight() - 48, 14, Color.Gray); EndDrawing();
        }
    }
}
