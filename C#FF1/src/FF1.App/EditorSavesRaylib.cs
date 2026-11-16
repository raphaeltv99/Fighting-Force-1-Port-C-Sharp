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
            if (IsKeyPressed(KeyboardKey.Down)) item = (item + 1) % 4;
            if (IsKeyPressed(KeyboardKey.Up)) item = (item + 3) % 4;
            if (IsKeyPressed(KeyboardKey.Enter) && item == 1) saves.CartaoPorta1 = !saves.CartaoPorta1;
            if (IsKeyPressed(KeyboardKey.Enter) && item == 2) saves.CartaoPorta2 = !saves.CartaoPorta2;
            if (IsKeyPressed(KeyboardKey.Escape) || (IsKeyPressed(KeyboardKey.Enter) && item == 3)) break;
            BeginDrawing(); ClearBackground(new Color(8, 10, 12, 255));
            DrawRectangle(0, 0, 390, GetScreenHeight(), new Color(19, 22, 25, 255)); DrawRectangle(390, 0, 7, GetScreenHeight(), new Color(191, 48, 31, 255));
            DrawText("SAVES", 48, 42, 48, Color.White); DrawText("CARTOES VIRTUAIS", 49, 98, 16, new Color(220, 92, 47, 255));
            string[] nomes = { "PERFIL ATIVO", "CARTAO PORTA 1", "CARTAO PORTA 2", "VOLTAR" };
            string[] valores = { saves.PerfilAtivo, saves.CartaoPorta1 ? "ATIVO" : "DESATIVADO", saves.CartaoPorta2 ? "ATIVO" : "DESATIVADO", "ESC" };
            for (int i = 0; i < nomes.Length; i++) { int y = 160 + i * 58; if (i == item) DrawRectangle(430, y - 12, GetScreenWidth() - 480, 44, new Color(142, 36, 27, 220)); DrawText(nomes[i], 452, y, 18, Color.White); DrawText(valores[i], 820, y, 18, new Color(255, 194, 117, 255)); }
            DrawText(saves.PastaRaiz, 440, 450, 16, Color.Gray); DrawText("Perfis podem ser criados, duplicados, importados e exportados com seguranca.", 440, 500, 16, Color.LightGray);
            DrawText("UP/DOWN SELECIONAR   ENTER ALTERAR   ESC VOLTAR", 440, GetScreenHeight() - 48, 14, Color.Gray); EndDrawing();
        }
        saves.Normalizar();
    }
}
