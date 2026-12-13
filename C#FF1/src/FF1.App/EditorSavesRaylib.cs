#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public static class EditorSavesRaylib
{
    public static void Executar(ConfiguracaoSaves saves)
    {
        GerenciadorSaves.CriarPerfil(saves, saves.PerfilAtivo);
        int item = 0;
        while (!WindowShouldClose())
        {
            if (IsKeyPressed(KeyboardKey.Down)) item = (item + 1) % 5;
            if (IsKeyPressed(KeyboardKey.Up)) item = (item + 4) % 5;
            // PERFIL ATIVO: ENTER/DIREITA próximo perfil, ESQUERDA anterior, N cria um perfil novo e o ativa.
            if (item == 0 && (IsKeyPressed(KeyboardKey.Enter) || IsKeyPressed(KeyboardKey.Right) || IsKeyPressed(KeyboardKey.Left)))
                TrocarPerfil(saves, GerenciadorSaves.PerfilVizinho(saves, IsKeyPressed(KeyboardKey.Left) ? -1 : 1));
            if (item == 0 && IsKeyPressed(KeyboardKey.N))
                TrocarPerfil(saves, GerenciadorSaves.NomeNovoPerfil(saves));
            if (IsKeyPressed(KeyboardKey.Enter) && item == 1) saves.CartaoPorta1 = !saves.CartaoPorta1;
            if (IsKeyPressed(KeyboardKey.Enter) && item == 2) saves.CartaoPorta2 = !saves.CartaoPorta2;
            if (IsKeyPressed(KeyboardKey.Enter) && item == 3) saves.EstadosAtivos = !saves.EstadosAtivos; // T12.4
            if (IsKeyPressed(KeyboardKey.Escape) || (IsKeyPressed(KeyboardKey.Enter) && item == 4)) break;
            BeginDrawing(); ClearBackground(new Color(8, 10, 12, 255));
            DrawRectangle(0, 0, 390, GetScreenHeight(), new Color(19, 22, 25, 255)); DrawRectangle(390, 0, 7, GetScreenHeight(), new Color(191, 48, 31, 255));
            TextoLauncher.Desenhar("SAVES", 48, 42, 48, Color.White); TextoLauncher.Desenhar("CARTÕES VIRTUAIS", 49, 98, 16, new Color(220, 92, 47, 255));
            string[] nomes = { "PERFIL ATIVO", "CARTÃO PORTA 1", "CARTÃO PORTA 2", "SAVE STATES", "VOLTAR" };
            string[] valores = { saves.PerfilAtivo, saves.CartaoPorta1 ? "ATIVO" : "DESATIVADO", saves.CartaoPorta2 ? "ATIVO" : "DESATIVADO", saves.EstadosAtivos ? "ATIVOS" : "DESATIVADOS", "ESC" };
            for (int i = 0; i < nomes.Length; i++) { int y = 160 + i * 58; if (i == item) DrawRectangle(430, y - 12, GetScreenWidth() - 480, 44, new Color(142, 36, 27, 220)); TextoLauncher.Desenhar(nomes[i], 452, y, 18, Color.White); TextoLauncher.Desenhar(valores[i], 820, y, 18, new Color(255, 194, 117, 255)); }
            TextoLauncher.Desenhar(saves.PastaRaiz, 440, 470, 16, Color.Gray); TextoLauncher.Desenhar("Perfis podem ser criados, duplicados, importados e exportados com segurança.", 440, 505, 16, Color.LightGray);
            TextoLauncher.Desenhar($"Save states (só durante as fases): {saves.TeclaSalvarEstado} salvar, {saves.TeclaCarregarEstado} carregar, {saves.TeclaEspacoAnterior}/{saves.TeclaProximoEspaco} espaço {saves.EspacoEstado} de {ConfiguracaoSaves.EspacosEstado}.", 440, 540, 16, Color.LightGray);
            TextoLauncher.Desenhar("Teclas configuráveis no arquivo de configuração (Saves.Tecla...).", 440, 568, 16, Color.Gray);
            if (item == 0) TextoLauncher.Desenhar($"Perfis: {string.Join(", ", GerenciadorSaves.Listar(saves))}   (N cria um perfil novo)", 440, 440, 16, Color.LightGray);
            TextoLauncher.Desenhar("CIMA/BAIXO SELECIONAR   ENTER/ESQ/DIR ALTERAR   ESC VOLTAR", 440, GetScreenHeight() - 48, 14, Color.Gray); EndDrawing();
        }
        saves.Normalizar();
    }

    private static void TrocarPerfil(ConfiguracaoSaves saves, string nome)
    {
        GerenciadorSaves.CriarPerfil(saves, nome);
        saves.PerfilAtivo = nome;
    }
}
