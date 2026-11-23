#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;
using Vector2 = System.Numerics.Vector2;

namespace FF1.App;

/// <summary>
/// Texto das telas do launcher com a fonte Barlow (SIL OFL 1.1, em Assets/Fontes) no lugar da fonte
/// padrão do Raylib, que é um bitmap de 10 px ampliado e fica difícil de ler em tamanhos pequenos.
/// </summary>
/// <remarks>
/// <para>Cada tamanho é rasterizado à parte, no tamanho exato em pixels, e desenhado em posição
/// inteira com filtro <see cref="TextureFilter.Point"/>: um texel por pixel, sem borrar.</para>
/// <para>As chamadas aceitam os mesmos argumentos de <c>DrawText</c>/<c>MeasureText</c>. O tamanho
/// continua sendo o "tamanho da fonte padrão": a Barlow é ampliada para ter a mesma altura de
/// maiúsculas e a mesma linha de base, então o layout que existia continua alinhado.</para>
/// <para>Sem os arquivos da fonte (ou se falhar ao carregar) volta para a fonte padrão.</para>
/// <para>As texturas pertencem à janela atual: chame <see cref="Descarregar"/> antes de
/// <c>CloseWindow</c>.</para>
/// </remarks>
public static class TextoLauncher
{
    // Métricas da Barlow (unidades por em = 1000): ascendente 1000, descendente -200, maiúsculas 700.
    // O stb_truetype dimensiona por (ascendente - descendente), então "tamanho" = 1200 unidades.
    private const float AlturaMaiusculasBarlow = 700f / 1200f;
    private const float AscendenteBarlow = 1000f / 1200f;

    // Na fonte padrão do Raylib (10 px) as maiúsculas têm 7 px e a linha de base fica em 8 px.
    private const float AlturaMaiusculasPadrao = 0.7f;
    private const float LinhaBasePadrao = 0.8f;

    /// <summary>A partir deste tamanho (títulos) usa a Barlow Bold; abaixo, a Medium.</summary>
    private const int TamanhoTitulo = 26;

    private const int MaximoEmCache = 48;

    private static readonly Dictionary<(bool Negrito, int Pixels), Font> Cache = new();
    private static int[]? _codepoints;
    private static bool _arquivosAusentes;

    public static void Desenhar(string texto, int x, int y, int tamanho, Color cor)
    {
        if (!Obter(tamanho, out Font fonte, out int pixels))
        {
            DrawText(texto, x, y, tamanho, cor);
            return;
        }
        int deslocamentoY = (int)MathF.Round(tamanho * LinhaBasePadrao - pixels * AscendenteBarlow);
        DrawTextEx(fonte, texto, new Vector2(x, y + deslocamentoY), pixels, Espacamento(pixels), cor);
    }

    public static int Medir(string texto, int tamanho)
    {
        if (!Obter(tamanho, out Font fonte, out int pixels))
            return MeasureText(texto, tamanho);
        return (int)MathF.Ceiling(MeasureTextEx(fonte, texto, pixels, Espacamento(pixels)).X);
    }

    /// <summary>Libera as texturas da fonte. Precisa ser chamado com a janela ainda aberta.</summary>
    public static void Descarregar()
    {
        if (IsWindowReady())
            foreach (Font fonte in Cache.Values)
                UnloadFont(fonte);
        Cache.Clear();
    }

    // Um pouco de espaço entre letras ajuda a ler textos em maiúsculas pequenos.
    private static float Espacamento(int pixels) => MathF.Max(1, MathF.Round(pixels * 0.04f));

    private static bool Obter(int tamanho, out Font fonte, out int pixels)
    {
        fonte = default;
        pixels = Math.Max(1, (int)MathF.Round(tamanho * AlturaMaiusculasPadrao / AlturaMaiusculasBarlow));
        if (_arquivosAusentes || tamanho <= 0 || !IsWindowReady())
            return false;

        bool negrito = tamanho >= TamanhoTitulo;
        if (Cache.TryGetValue((negrito, pixels), out fonte))
            return true;

        string caminho = Path.Combine(AppContext.BaseDirectory, "Assets", "Fontes",
            negrito ? "Barlow-Bold.ttf" : "Barlow-Medium.ttf");
        if (!File.Exists(caminho))
        {
            _arquivosAusentes = true;
            return false;
        }

        // Redimensionar a janela gera tamanhos novos; sem limite o cache cresceria sem parar.
        if (Cache.Count >= MaximoEmCache)
            Descarregar();

        _codepoints ??= Codepoints();
        fonte = LoadFontEx(caminho, pixels, _codepoints, _codepoints.Length);
        if (!IsFontValid(fonte))
        {
            _arquivosAusentes = true;
            return false;
        }
        SetTextureFilter(fonte.Texture, TextureFilter.Point);
        Cache[(negrito, pixels)] = fonte;
        return true;
    }

    /// <summary>ASCII, Latin-1 (acentos do português) e alguns símbolos usados nas telas.</summary>
    private static int[] Codepoints()
    {
        var lista = new List<int>();
        for (int c = 0x20; c <= 0x7E; c++) lista.Add(c);
        for (int c = 0xA0; c <= 0xFF; c++) lista.Add(c);
        lista.AddRange(new[] { 0x2013, 0x2014, 0x2026 });
        return lista.ToArray();
    }
}
