#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using FF1.Psx;
using FF1.Runtime;

namespace FF1.App;

internal readonly record struct RecorteUvHd(int U0, int V0, int U1, int V1)
{
    public static RecorteUvHd Pagina { get; } = new(0, 0, 255, 255);
    public bool Valido => U0 >= 0 && V0 >= 0 && U0 <= U1 && V0 <= V1 && U1 <= 255 && V1 <= 255;
    public int Largura => U1 - U0 + 1;
    public int Altura => V1 - V0 + 1;
    public bool Contem(LimitesUvHd uv) => uv.U0 >= U0 && uv.V0 >= V0 && uv.U1 <= U1 && uv.V1 <= V1;
}

internal sealed record EntradaRecorteHd(string Hash, [property: JsonRequired] int Texpage,
    [property: JsonRequired] int ClutX, [property: JsonRequired] int ClutY,
    [property: JsonRequired] RecorteUvHd Recorte, string Arquivo, int Largura, int Altura,
    string Material, string Autor, string Licenca, string Modo = "substituir")
{
    internal string ChaveCache { get; } = $"{Arquivo}|{Recorte}|{Largura}x{Altura}|{Modo}";
    internal bool Detalhe => Modo == "detalhe";
}

internal readonly record struct EstadoRecorteGpu(RecorteUvHd Recorte, bool Detalhe);

/// <summary>Recortes de atlas declarados por página física, profundidade e coordenadas da CLUT.</summary>
internal sealed class RecortesTexturasHd
{
    private readonly Dictionary<(string Hash, int Pagina, int X, int Y), List<EntradaRecorteHd>> _grupos = new();

    public RecortesTexturasHd(IEnumerable<EntradaRecorteHd> entradas)
    {
        foreach (EntradaRecorteHd entrada in entradas)
        {
            Validar(entrada);
            var chave = (entrada.Hash.ToLowerInvariant(), entrada.Texpage & 0x19F, entrada.ClutX, entrada.ClutY);
            if (!_grupos.TryGetValue(chave, out var grupo))
                _grupos.Add(chave, grupo = new());
            grupo.Add(entrada);
        }
    }

    public static RecortesTexturasHd Carregar(string pasta)
    {
        string caminho = Path.Combine(pasta, "recortes.json");
        if (!File.Exists(caminho)) return new([]);
        try
        {
            using var arquivo = File.OpenRead(caminho);
            var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return new(JsonSerializer.Deserialize<EntradaRecorteHd[]>(arquivo, opcoes)
                ?? throw new InvalidDataException("Lista de recortes ausente."));
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            Log.AvisoUmaVez("manifesto-recortes-" + caminho, $"Manifesto de recortes HD inválido: {ex.Message}");
            return new([]);
        }
    }

    public bool Procurar(string hash, int texpage, int clutX, int clutY, LimitesUvHd? uv,
        out EntradaRecorteHd? entrada)
    {
        entrada = null;
        if (!_grupos.TryGetValue((hash, texpage & 0x19F, clutX, clutY), out var grupo)) return false;
        if (uv is not { } limites || !RecorteUvHd.Pagina.Contem(limites)) return true;
        foreach (EntradaRecorteHd candidato in grupo)
        {
            var r = candidato.Recorte;
            if (limites.U1 < r.U0 || limites.U0 > r.U1 || limites.V1 < r.V0 || limites.V0 > r.V1)
                continue;
            if (!r.Contem(limites) || entrada != null)
            {
                entrada = null;
                return true;
            }
            entrada = candidato;
        }
        return true;
    }

    private static void Validar(EntradaRecorteHd entrada)
    {
        if (entrada is null || entrada.Hash is not { Length: 64 } || !entrada.Hash.All(Uri.IsHexDigit)
            || entrada.Texpage is < 0 or > 511 || ((entrada.Texpage >> 7) & 3) > 2
            || entrada.ClutX is < 0 or > 1008 || entrada.ClutX % 16 != 0 || entrada.ClutY is < 0 or > 511
            || !entrada.Recorte.Valido || entrada.Largura is < 1 or > 8192 || entrada.Altura is < 1 or > 8192
            || string.IsNullOrWhiteSpace(entrada.Arquivo) || entrada.Arquivo.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            || !entrada.Arquivo.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(entrada.Material) || string.IsNullOrWhiteSpace(entrada.Autor)
            || string.IsNullOrWhiteSpace(entrada.Licenca) || entrada.Modo is not ("substituir" or "detalhe"))
            throw new InvalidDataException("Entrada com hash, recorte, arquivo, dimensões ou autoria inválidos.");
    }
}
