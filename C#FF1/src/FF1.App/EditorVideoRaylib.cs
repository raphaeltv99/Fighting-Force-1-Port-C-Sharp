#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public static class EditorVideoRaylib
{
    private static readonly (int W, int H)[] Resolucoes = { (960, 720), (1280, 720), (1600, 900), (1920, 1080), (2560, 1440), (3840, 2160) };

    public static void Executar(ConfiguracaoVideo video) => ExecutarInterno(video, null, 1280, 720);
    public static void Capturar(ConfiguracaoVideo video, string caminho, int largura, int altura)
    {
        string completo = Path.GetFullPath(caminho);
        Directory.CreateDirectory(Path.GetDirectoryName(completo)!);
        string anterior = Directory.GetCurrentDirectory();
        try { Directory.SetCurrentDirectory(Path.GetDirectoryName(completo)!); ExecutarInterno(video, Path.GetFileName(completo), largura, altura); }
        finally { Directory.SetCurrentDirectory(anterior); }
    }

    private static void ExecutarInterno(ConfiguracaoVideo video, string? captura, int largura, int altura)
    {
        bool possuiJanela = IsWindowReady();
        if (!possuiJanela) { SetConfigFlags(ConfigFlags.VSyncHint); InitWindow(largura, altura, "Fighting Force 1 - Video"); SetExitKey(KeyboardKey.Null); }
        int item = 0, quadros = 0;
        try
        {
            while (!WindowShouldClose())
            {
                if (IsKeyPressed(KeyboardKey.Down)) item = (item + 1) % 17;
                if (IsKeyPressed(KeyboardKey.Up)) item = (item + 16) % 17;
                int delta = IsKeyPressed(KeyboardKey.Right) || IsKeyPressed(KeyboardKey.Enter) ? 1 : IsKeyPressed(KeyboardKey.Left) ? -1 : 0;
                if (delta != 0) Alterar(video, item, delta);
                if (IsKeyPressed(KeyboardKey.Escape)) break;
                Desenhar(video, item);
                if (captura != null && ++quadros >= 3) { TakeScreenshot(captura); break; }
            }
        }
        finally { video.Normalizar(); if (!possuiJanela) { TextoLauncher.Descarregar(); EstadoJanela.LimparAntesDeFechar(); CloseWindow(); } }
    }

    private static void Alterar(ConfiguracaoVideo v, int item, int d)
    {
        if (item == 0) v.AplicarPerfil(d < 0 ? PerfilGrafico.Fiel : PerfilGrafico.Moderno);
        else if (item == 1) v.Modo = (ModoTela)(((int)v.Modo + d + 3) % 3);
        else if (item == 2) v.Monitor = Math.Max(0, v.Monitor + d);
        else if (item == 3) { int i = Array.FindIndex(Resolucoes, r => r.W == v.Largura && r.H == v.Altura); i = (Math.Max(0, i) + d + Resolucoes.Length) % Resolucoes.Length; (v.Largura, v.Altura) = Resolucoes[i]; }
        else if (item == 4) { int[] fps = { 30, 60, 120, 144, 240 }; int i = Array.IndexOf(fps, v.LimiteFps); v.LimiteFps = fps[(Math.Max(0, i) + d + fps.Length) % fps.Length]; }
        else if (item == 5) v.VSync = !v.VSync;
        else if (item == 6) v.EscalaInteira = !v.EscalaInteira;
        else if (item == 7) v.Proporcao = v.Proporcao == ProporcaoVideo.Original4Por3 ? ProporcaoVideo.Esticar : ProporcaoVideo.Original4Por3;
        else if (item == 8) { v.EscalaInterna = Math.Clamp(v.EscalaInterna + d, 1, ConfiguracaoVideo.EscalaMaxima(v.RenderizadorModerno)); if (v.EscalaInterna == 1) { v.GeometriaPrecisa = false; v.TexturasPerspectiva = false; v.Widescreen = false; v.Interpolar60 = false; } }
        else if (item == 9) { v.RenderizadorModerno = !v.RenderizadorModerno; v.EscalaInterna = Math.Min(v.EscalaInterna, ConfiguracaoVideo.EscalaMaxima(v.RenderizadorModerno)); if (!v.RenderizadorModerno) { v.Widescreen = false; v.Interpolar60 = false; } }
        else if (item == 10) { v.TexturasHd = !v.TexturasHd; if (v.TexturasHd && v.EscalaInterna == 1) v.EscalaInterna = 2; }
        else if (item == 11) { v.GeometriaPrecisa = !v.GeometriaPrecisa; if (v.GeometriaPrecisa && v.EscalaInterna == 1) v.EscalaInterna = 2; if (!v.GeometriaPrecisa) { v.TexturasPerspectiva = false; v.Widescreen = false; v.Interpolar60 = false; } }
        else if (item == 12) { v.TexturasPerspectiva = !v.TexturasPerspectiva; if (v.TexturasPerspectiva) { v.GeometriaPrecisa = true; if (v.EscalaInterna == 1) v.EscalaInterna = 2; } }
        else if (item == 13) { v.Widescreen = !v.Widescreen; if (v.Widescreen) { v.RenderizadorModerno = true; v.GeometriaPrecisa = true; if (v.EscalaInterna == 1) v.EscalaInterna = 2; } }
        else if (item == 14) { v.Interpolar60 = !v.Interpolar60; if (v.Interpolar60) { v.RenderizadorModerno = true; v.GeometriaPrecisa = true; if (v.EscalaInterna == 1) v.EscalaInterna = 2; } }
        else if (item == 15) v.Filtro = (FiltroVideo)(((int)v.Filtro + d + 4) % 4);
    }

    private static void Desenhar(ConfiguracaoVideo v, int item)
    {
        string[] nomes = { "PERFIL GRÁFICO", "MODO DE TELA", "MONITOR", "RESOLUÇÃO DE SAÍDA", "LIMITE DE FPS", "VSYNC", "ESCALA INTEIRA", "PROPORÇÃO", "RESOLUÇÃO INTERNA", "RENDERIZADOR", "TEXTURAS HD", "GEOMETRIA PRECISA", "TEXTURAS EM PERSPECTIVA", "WIDESCREEN 16:9", "60 FPS (INTERPOLADO)", "FILTRO", "VOLTAR" };
        string[] valores = { v.PerfilAtual.ToString().ToUpperInvariant(), v.Modo.ToString(), (v.Monitor + 1).ToString(), $"{v.Largura} x {v.Altura}", v.LimiteFps.ToString(), SimNao(v.VSync), SimNao(v.EscalaInteira), v.Proporcao == ProporcaoVideo.Original4Por3 ? "ORIGINAL 4:3" : "ESTICAR", v.EscalaInterna == 1 ? "1x NATIVA" : $"{v.EscalaInterna}x", v.RenderizadorModerno ? "GPU (PLACA DE VÍDEO)" : "CPU", v.TexturasHd ? "LIGADAS" : "DESLIGADAS", v.GeometriaPrecisa ? "LIGADA" : "DESLIGADA", v.TexturasPerspectiva ? "LIGADAS" : "DESLIGADAS", v.Widescreen ? "LIGADO" : "DESLIGADO", v.Interpolar60 ? "LIGADO" : "DESLIGADO", v.Filtro.ToString(), "ESC" };
        BeginDrawing(); ClearBackground(new Color(8, 10, 12, 255));
        DrawRectangle(0, 0, 390, GetScreenHeight(), new Color(19, 22, 25, 255));
        DrawRectangle(390, 0, 7, GetScreenHeight(), new Color(191, 48, 31, 255));
        TextoLauncher.Desenhar("VÍDEO", 48, 42, 48, Color.White); TextoLauncher.Desenhar("APRESENTAÇÃO DO PS1", 49, 98, 16, new Color(220, 92, 47, 255));
        TextoLauncher.Desenhar(Descricoes[item], 440, 46, 18, new Color(185, 191, 196, 255));
        for (int i = 0; i < nomes.Length; i++)
        {
            int y = 126 + i * 30; bool ativo = i == item;
            if (ativo) DrawRectangle(430, y - 8, Math.Max(400, GetScreenWidth() - 480), 31, new Color(142, 36, 27, 220));
            TextoLauncher.Desenhar(nomes[i], 452, y, 18, ativo ? Color.White : new Color(160, 167, 173, 255));
            TextoLauncher.Desenhar(valores[i], Math.Max(760, GetScreenWidth() - 360), y, 18, ativo ? new Color(255, 194, 117, 255) : Color.LightGray);
        }
        TextoLauncher.Desenhar("CIMA/BAIXO SELECIONAR   ESQ/DIR ALTERAR   ESC VOLTAR", 440, GetScreenHeight() - 50, 16, Color.LightGray);
        EndDrawing();
    }

    /// <summary>O que cada opção faz, mostrado no topo para o item selecionado (fonte Barlow: ASCII e Latin-1).</summary>
    internal static readonly string[] Descricoes =
    {
        "FIEL restaura a apresentação do PS1. MODERNO liga 4x, geometria,\nperspectiva e FXAA. Ajustes manuais viram PERSONALIZADO.",
        "Janela, tela cheia ou janela sem borda do tamanho do monitor.",
        "Em qual monitor o jogo abre.",
        "Tamanho da janela/tela no PC. Não muda o detalhe do jogo:\npara isso use RESOLUÇÃO INTERNA.",
        "Limite de atualização da janela. A lógica do jogo continua\na 60 quadros por segundo, como no PS1.",
        "Sincroniza com o monitor para evitar cortes na imagem (tearing).",
        "Amplia só por múltiplos inteiros: pixels todos iguais,\npode sobrar borda preta.",
        "ORIGINAL 4:3 mantém a proporção do PS1 com bordas laterais.\nESTICAR preenche a tela e distorce a imagem.",
        "Desenha o jogo de 2x a 8x a resolução do PS1 (acima de 4x só com a GPU):\nbordas e modelos mais nítidos. Acima da tela, a imagem é reduzida sem serrilhar.",
        "GPU: a placa de vídeo desenha o jogo ampliado (rápido, recomendado, até 8x).\nCPU: desenho pelo processador (até 4x).",
        "Troca texturas do jogo por imagens em alta resolução da pasta\nde texturas HD (com GPU ou CPU, a partir de 2x).",
        "Usa a posição exata dos vértices: tira o tremido dos polígonos\ndo PS1. Exige resolução interna 2x ou mais.",
        "Corrige a distorção das texturas de chão e paredes vistas\nde lado. Liga a GEOMETRIA PRECISA.",
        "Mostra mais cenário nas laterais em telas 16:9, sem esticar; o HUD fica 4:3.\nExige o renderizador GPU e liga a GEOMETRIA PRECISA.",
        "Desenha um quadro intermediário entre os quadros do jogo (30 por segundo).\nExperimental e opcional. Exige renderizador GPU e geometria precisa.",
        "Suavização da imagem final: NEAREST (pixels nítidos), BILINEAR,\nBICÚBICO (melhor em 1080p e 4K) ou FXAA (serrilhado).",
        "Volta ao launcher. As opções ficam salvas.",
    };

    private static string SimNao(bool valor) => valor ? "SIM" : "NÃO";
}
