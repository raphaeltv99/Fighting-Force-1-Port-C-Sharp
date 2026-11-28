#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public readonly record struct MetricasCapturas(
    int Largura, int Altura, double PixelsDiferentes, double DiferencaMedia,
    int DiferencaMaxima, double PixelsAcima24)
{
    public override string ToString() =>
        $"{Largura}x{Altura}; diferentes={PixelsDiferentes:F2}%; média={DiferencaMedia:F2}/255; "
        + $"máxima={DiferencaMaxima}/255; acima24={PixelsAcima24:F2}%";
}

/// <summary>T15.2: compara duas capturas do mesmo quadro. A primeira é ampliada por nearest até o tamanho
/// da segunda. A saída contém, lado a lado, primeira, segunda e diferença RGB ampliada quatro vezes.</summary>
public static class ComparadorCapturas
{
    public static unsafe MetricasCapturas Comparar(string primeira, string segunda, string saida)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(primeira);
        ArgumentException.ThrowIfNullOrWhiteSpace(segunda);
        ArgumentException.ThrowIfNullOrWhiteSpace(saida);

        Image a = LoadImage(Path.GetFullPath(primeira));
        Image b = LoadImage(Path.GetFullPath(segunda));
        try
        {
            if (!IsImageValid(a)) throw new InvalidDataException($"Captura inválida: {primeira}");
            if (!IsImageValid(b)) throw new InvalidDataException($"Captura inválida: {segunda}");
            if (a.Width != b.Width || a.Height != b.Height)
                ImageResizeNN(ref a, b.Width, b.Height);

            Color* coresA = LoadImageColors(a);
            Color* coresB = LoadImageColors(b);
            if (coresA == null || coresB == null)
            {
                if (coresA != null) UnloadImageColors(coresA);
                if (coresB != null) UnloadImageColors(coresB);
                throw new InvalidOperationException("Não foi possível ler os pixels das capturas.");
            }

            try
            {
                int largura = b.Width, altura = b.Height;
                var rgba = new byte[checked(largura * 3 * altura * 4)];
                long diferentes = 0, acima24 = 0, soma = 0;
                int maxima = 0;
                for (int y = 0; y < altura; y++)
                for (int x = 0; x < largura; x++)
                {
                    int indice = y * largura + x;
                    Color ca = coresA[indice], cb = coresB[indice];
                    Escrever(rgba, largura * 3, x, y, ca);
                    Escrever(rgba, largura * 3, x + largura, y, cb);
                    int dr = Math.Abs(ca.R - cb.R), dg = Math.Abs(ca.G - cb.G), db = Math.Abs(ca.B - cb.B);
                    bool diferente = dr != 0 || dg != 0 || db != 0;
                    bool forte = dr > 24 || dg > 24 || db > 24;
                    if (diferente) diferentes++;
                    if (forte) acima24++;
                    soma += dr + dg + db;
                    maxima = Math.Max(maxima, Math.Max(dr, Math.Max(dg, db)));
                    Escrever(rgba, largura * 3, x + largura * 2, y, new Color(
                        (byte)Math.Min(255, dr * 4), (byte)Math.Min(255, dg * 4),
                        (byte)Math.Min(255, db * 4), (byte)255));
                }

                string caminhoSaida = Path.GetFullPath(saida);
                Directory.CreateDirectory(Path.GetDirectoryName(caminhoSaida)!);
                PngRgba.Salvar(caminhoSaida, largura * 3, altura, rgba);
                long pixels = (long)largura * altura;
                return new MetricasCapturas(largura, altura,
                    100.0 * diferentes / pixels, (double)soma / (pixels * 3), maxima,
                    100.0 * acima24 / pixels);
            }
            finally
            {
                UnloadImageColors(coresA);
                UnloadImageColors(coresB);
            }
        }
        finally
        {
            if (IsImageValid(a)) UnloadImage(a);
            if (IsImageValid(b)) UnloadImage(b);
        }
    }

    private static void Escrever(byte[] destino, int largura, int x, int y, Color cor)
    {
        int i = (y * largura + x) * 4;
        destino[i] = cor.R;
        destino[i + 1] = cor.G;
        destino[i + 2] = cor.B;
        destino[i + 3] = 255;
    }
}
