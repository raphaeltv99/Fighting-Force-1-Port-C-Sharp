using FF1.Psx;

namespace FF1.App;

/// <summary>Pareia primitivas inteiras pelas entradas do RTPT e pelo material do pacote GP0.</summary>
internal sealed class Pareamento60
{
    private const float SaltoMaximo = 120f;
    private const float CorteDeCamera = 48f;

    private readonly record struct Vertice(ulong Id, float U, float V)
    {
        public Vertice(in VerticeGpuPc v) : this(v.Id, v.U, v.V) { }
    }

    private readonly record struct Chave(Vertice A, Vertice B, Vertice C, bool Texturizado,
        bool Crua, int Texpage, int Clut, int Janela, uint Hd);

    private readonly Dictionary<Chave, TrianguloGpu?> _anterior = new();
    private readonly Dictionary<Chave, TrianguloGpu?> _novo = new();

    public void Limpar()
    {
        _anterior.Clear();
        _novo.Clear();
    }

    public void RegistrarAnterior(in TrianguloGpu t, uint hd) => Registrar(_anterior, t, hd);
    public void RegistrarNovo(in TrianguloGpu t, uint hd) => Registrar(_novo, t, hd);

    private static void Registrar(Dictionary<Chave, TrianguloGpu?> quadro, in TrianguloGpu t, uint hd)
    {
        if (!TentarChave(t, hd, out var chave)) return;
        if (!quadro.TryAdd(chave, t)) quadro[chave] = null;
    }

    private static bool TentarChave(in TrianguloGpu t, uint hd, out Chave chave)
    {
        chave = default;
        if (!t.TresD || t.Semitransparente || t.V0.Id == 0 || t.V1.Id == 0 || t.V2.Id == 0)
            return false;
        chave = new(new(t.V0), new(t.V1), new(t.V2), t.Texturizado, t.Crua,
            t.Texpage, t.Clut, t.JanelaTextura, hd);
        return true;
    }

    private bool TentarAnterior(in Chave chave, out TrianguloGpu anterior)
    {
        anterior = default;
        if (!_anterior.TryGetValue(chave, out var entrada) || entrada is not { } par) return false;
        anterior = par;
        return true;
    }

    /// <summary>Mede o deslocamento completo, inclusive pares distantes que podem indicar um corte.</summary>
    public (int Unicos, int Pares, bool Corte) Avaliar((int X, int Y) origemAnterior, (int X, int Y) origemNova)
    {
        double soma = 0;
        int unicos = 0, pares = 0;
        foreach (var (chave, entrada) in _novo)
        {
            if (entrada is not { } novo) continue;
            unicos++;
            if (!TentarAnterior(chave, out var anterior)) continue;
            soma += Distancia(novo.V0, anterior.V0, origemAnterior, origemNova)
                  + Distancia(novo.V1, anterior.V1, origemAnterior, origemNova)
                  + Distancia(novo.V2, anterior.V2, origemAnterior, origemNova);
            pares++;
        }
        return (unicos, pares, pares == 0 || soma / (3 * pares) > CorteDeCamera);
    }

    public bool TentarInterpolar(in TrianguloGpu novo, uint hd, (int X, int Y) origemAnterior,
        (int X, int Y) origemNova, out TrianguloGpu meio)
    {
        meio = novo;
        if (!TentarChave(novo, hd, out var chave) || !_novo.TryGetValue(chave, out var unico) || unico == null
            || !TentarAnterior(chave, out var anterior))
            return false;

        float d0 = Distancia(novo.V0, anterior.V0, origemAnterior, origemNova);
        float d1 = Distancia(novo.V1, anterior.V1, origemAnterior, origemNova);
        float d2 = Distancia(novo.V2, anterior.V2, origemAnterior, origemNova);
        if (Math.Max(d0, Math.Max(d1, d2)) > SaltoMaximo || d0 + d1 + d2 == 0) return false;

        var candidato = novo with
        {
            V0 = Media(novo.V0, anterior.V0, origemAnterior, origemNova),
            V1 = Media(novo.V1, anterior.V1, origemAnterior, origemNova),
            V2 = Media(novo.V2, anterior.V2, origemAnterior, origemNova),
        };
        float area = Area(novo);
        if (area * Area(anterior) <= 0 || area * Area(candidato) <= 0) return false;
        meio = candidato;
        return true;
    }

    private static float Area(in TrianguloGpu t) =>
        (t.V1.X - t.V0.X) * (t.V2.Y - t.V0.Y) - (t.V1.Y - t.V0.Y) * (t.V2.X - t.V0.X);

    private static float Distancia(in VerticeGpuPc novo, in VerticeGpuPc anterior,
        (int X, int Y) origemAnterior, (int X, int Y) origemNova)
    {
        float dx = (novo.X - origemNova.X) - (anterior.X - origemAnterior.X);
        float dy = (novo.Y - origemNova.Y) - (anterior.Y - origemAnterior.Y);
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    private static VerticeGpuPc Media(in VerticeGpuPc novo, in VerticeGpuPc anterior,
        (int X, int Y) origemAnterior, (int X, int Y) origemNova) => novo with
    {
        X = (novo.X + anterior.X - origemAnterior.X + origemNova.X) * 0.5f,
        Y = (novo.Y + anterior.Y - origemAnterior.Y + origemNova.Y) * 0.5f,
        W = (novo.W + anterior.W) * 0.5f,
    };
}
