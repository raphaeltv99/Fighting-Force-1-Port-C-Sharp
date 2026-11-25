// T12.1 — Geometria precisa (opcional, só apresentação).
// O GTE projeta cada vértice com fração e grava SXY em inteiros de 16 bits. Com a opção ligada, o RTPT
// também guarda aqui a posição de tela precisa e a profundidade, indexadas pela palavra SXY empacotada
// (x nos 16 bits baixos, y nos altos), que é a mesma palavra que o jogo copia para o pacote GP0.
// O rasterizador AMPLIADO procura o vértice por essa palavra; o canônico (1024×512), a RAM e a VRAM
// original não são tocados.
// Idade: o jogo monta o pacote e só o desenha depois de esperar um ou mais VBlanks (a lógica não roda a
// cada VBlank). Cada entrada vale por até VBlanksMantidos VBlanks. Projeções incompatíveis na mesma
// geração tornam a palavra ambígua até uma nova geração ou expiração.
namespace FF1.Runtime;

/// <param name="Id">T12.8: identidade do vértice no modelo (VX, VY, VZ de entrada do RTPT); 0 = desconhecida.</param>
public readonly record struct VerticePreciso(double X, double Y, double Z, ulong Id = 0);

public static class GeometriaPrecisa
{
    // Diferença máxima aceita entre o valor preciso e o inteiro do hardware. Acima disso (saturação,
    // divisão limitada, aproximação UNR muito distante) o vértice preciso é descartado.
    public const double ToleranciaPixels = 2.0;
    public const int VBlanksMantidos = 4;

    private static readonly Dictionary<uint, (VerticePreciso Vertice, long VBlank, bool Ambiguo)> _vertices = new(8192);
    private static long _vblank;

    public static bool Ativa { get; set; }
    /// <summary>T12.2: o rasterizador ampliado usa a profundidade (Z) para interpolar UV e cor em perspectiva.
    /// Só tem efeito com <see cref="Ativa"/>, que é quem fornece o Z.</summary>
    public static bool PerspectivaAtiva { get; set; }
    public static int Quantidade => _vertices.Count;
    /// <summary>Diagnóstico: consultas do rasterizador que acharam / não acharam vértice preciso.</summary>
    public static long Acertos { get; private set; }
    public static long Falhas { get; private set; }
    public static long Ambiguas { get; private set; }

    /// <summary>Registra o vértice preciso do SXY recém-produzido pelo RTPT.</summary>
    public static void Registrar(uint sxy, double x, double y, double z) => Registrar(sxy, x, y, z, 0);

    public static void Registrar(uint sxy, double x, double y, double z, ulong id)
    {
        if (!Ativa) return;
        short sx = (short)sxy, sy = (short)(sxy >> 16);
        bool mesmaGeracao = _vertices.TryGetValue(sxy, out var anterior) && anterior.VBlank == _vblank;
        bool ambiguo = mesmaGeracao && anterior.Ambiguo;
        if (double.IsNaN(x) || double.IsNaN(y) || z <= 0
            || Math.Abs(x - sx) > ToleranciaPixels || Math.Abs(y - sy) > ToleranciaPixels)
        {
            // Sem posição precisa, mas veio do GTE (T12.7 usa isso para separar o 3D do HUD).
            _vertices[sxy] = (new VerticePreciso(double.NaN, double.NaN, 0, id), _vblank, ambiguo);
            return;
        }
        var novo = new VerticePreciso(x, y, z, id);
        if (mesmaGeracao && !double.IsNaN(anterior.Vertice.X))
        {
            var p = anterior.Vertice;
            ambiguo |= p.X != x || p.Y != y || p.Z != z;
        }
        _vertices[sxy] = (novo, _vblank, ambiguo);
    }

    /// <summary>Procura o vértice preciso de uma palavra XY de pacote GP0.</summary>
    public static bool TentarObter(uint xy, out VerticePreciso vertice)
    {
        if (Ativa && _vertices.TryGetValue(xy, out var entrada) && _vblank - entrada.VBlank < VBlanksMantidos)
        {
            if (entrada.Ambiguo) Ambiguas++;
            else if (!double.IsNaN(entrada.Vertice.X))
            {
                vertice = entrada.Vertice;
                Acertos++;
                return true;
            }
        }
        vertice = default;
        if (Ativa) Falhas++;
        return false;
    }

    /// <summary>T12.8: identidade do vértice no modelo que produziu a palavra XY (0 se não veio do GTE).</summary>
    public static ulong Identidade(uint xy) =>
        Ativa && _vertices.TryGetValue(xy, out var entrada) && !entrada.Ambiguo
            && _vblank - entrada.VBlank < VBlanksMantidos ? entrada.Vertice.Id : 0;

    /// <summary>T12.7: a palavra XY saiu do GTE (RTPT) nos últimos VBlanks (com ou sem posição precisa).</summary>
    public static bool VeioDoGte(uint xy) =>
        Ativa && _vertices.TryGetValue(xy, out var entrada) && _vblank - entrada.VBlank < VBlanksMantidos;

    /// <summary>Fim de VBlank: envelhece as entradas e descarta as que passaram do limite.</summary>
    public static void NovoQuadro()
    {
        if (!Ativa) return;
        _vblank++;
        long limite = _vblank - VBlanksMantidos;
        foreach (var (chave, entrada) in _vertices)
            if (entrada.VBlank <= limite) _vertices.Remove(chave);
    }

    public static void Limpar()
    {
        _vertices.Clear();
        _vblank = 0;
        Acertos = 0;
        Falhas = 0;
        Ambiguas = 0;
    }
}
