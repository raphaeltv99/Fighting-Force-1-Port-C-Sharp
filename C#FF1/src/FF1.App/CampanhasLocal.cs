#nullable enable
// Fase 18 — O que o launcher guarda e lê no PC para as campanhas online.
using System.Globalization;
using System.Text;
using FF1.Rede;

namespace FF1.App;

/// <summary>salas.txt: uma linha por sala criada, aberta ou conectada, nos dois PCs. Nunca é apagado pelo jogo; é a
/// lista de recurso se alguém perder o código. Colunas separadas por TAB: data, código, modo, papel e apelido
/// (opcional: a pessoa pode escrever um no fim da linha).</summary>
public static class RegistroSalas
{
    public static string CaminhoPadrao() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FightingForce1", "salas.txt");

    public static void Anotar(string arquivo, string codigo, string papel, DateTime agora)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(arquivo))!);
            if (!File.Exists(arquivo))
                File.WriteAllText(arquivo, "# Salas do Fighting Force online (data, código, modo, papel, apelido). Guarde este arquivo." + Environment.NewLine, Encoding.UTF8);
            File.AppendAllText(arquivo, string.Join('\t', agora.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                CodigoSala.Formatar(codigo), "Classico", papel) + Environment.NewLine, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            FF1.Runtime.Log.Aviso($"Não foi possível anotar a sala em {arquivo}: {ex.Message}");
        }
    }

    /// <summary>Códigos mais recentes primeiro, sem repetir, com o apelido se a linha tiver um.</summary>
    public static IReadOnlyList<(string Codigo, string? Apelido)> Recentes(string arquivo, int maximo)
    {
        if (!File.Exists(arquivo)) return Array.Empty<(string, string?)>();
        var vistos = new HashSet<string>();
        var lista = new List<(string, string?)>();
        string[] linhas;
        try { linhas = File.ReadAllLines(arquivo, Encoding.UTF8); }
        catch (IOException) { return lista; }
        for (int i = linhas.Length - 1; i >= 0 && lista.Count < maximo; i--)
        {
            string[] c = linhas[i].Split('\t');
            if (c.Length < 2 || linhas[i].StartsWith('#')) continue;
            string codigo = CodigoSala.Normalizar(c[1]);
            if (!CodigoSala.Valido(codigo) || !vistos.Add(codigo)) continue;
            lista.Add((codigo, c.Length > 4 && c[4].Trim().Length > 0 ? c[4].Trim() : null));
        }
        return lista;
    }
}

/// <summary>Nomes das fases lidos do GAME.EXE do próprio jogador: a tabela de ponteiros em 0x8007F79C, indexada pelo
/// byte +0 do save (FUN_8006ba58; 01_FATOS_VERIFICADOS, T18.6). Nada é escrito fixo aqui.</summary>
public static class NomesFases
{
    private const uint Carga = 0x80010000;
    private const int Cabecalho = 0x800;
    private const uint Tabela = 0x8007F79C;
    private const int Entradas = 26;

    public static string[] Ler(byte[] gameExe)
    {
        var nomes = new string[Entradas];
        for (int i = 0; i < Entradas; i++)
        {
            long posicao = Tabela + 4L * i - Carga + Cabecalho;
            if (posicao + 4 > gameExe.Length) return nomes[..i];
            uint ponteiro = BitConverter.ToUInt32(gameExe, (int)posicao);
            long texto = (long)ponteiro - Carga + Cabecalho;
            if (texto < Cabecalho || texto >= gameExe.Length) return nomes[..i];
            int fim = (int)texto;
            while (fim < gameExe.Length && gameExe[fim] != 0 && fim - texto < 40) fim++;
            nomes[i] = Encoding.ASCII.GetString(gameExe, (int)texto, fim - (int)texto);
        }
        return nomes;
    }

    /// <summary>"HIGH STREET LEVEL" → "High Street" (para a lista de saves).</summary>
    public static string Curto(IReadOnlyList<string>? nomes, int fase)
    {
        if (nomes == null || fase < 0 || fase >= nomes.Count || string.IsNullOrEmpty(nomes[fase])) return $"FASE {fase}";
        string nome = nomes[fase].EndsWith(" LEVEL", StringComparison.Ordinal) ? nomes[fase][..^6] : nomes[fase];
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(nome.ToLowerInvariant());
    }
}

/// <summary>O que a tela ONLINE usa do PC: os saves do perfil, o salas.txt e os nomes das fases.</summary>
public sealed class ContextoOnlineLocal(ConfiguracaoSaves saves, string arquivoSalas, Func<IReadOnlyList<string>?> nomesFases)
{
    public ConfiguracaoSaves Saves { get; } = saves;
    public string ArquivoSalas { get; } = arquivoSalas;
    private IReadOnlyList<string>? _nomes;
    private bool _nomesLidos;

    public IReadOnlyList<string>? Nomes
    {
        get
        {
            if (_nomesLidos) return _nomes;
            _nomesLidos = true;
            try { _nomes = nomesFases(); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or FF1.Psx.Cd.DiscoNaoSuportadoException or UnauthorizedAccessException) { }
            return _nomes;
        }
    }

    /// <summary>O save do cartão 1 do perfil ativo (o que "Enviar save deste PC" manda).</summary>
    public string CaminhoSaveDoPc => Path.Combine(Saves.PastaPerfilAtivo, "bu00", ArquivoSave.Nome);

    /// <summary>Perfil onde "Baixar cópia" grava: Online-CODIGO, com o save no cartão 1 (escolhível na seção SAVES).</summary>
    public string PerfilDaCopia(string codigo) => "Online-" + codigo;

    public string GravarCopia(string codigo, byte[] dados)
    {
        string pasta = GerenciadorSaves.CriarPerfil(Saves, PerfilDaCopia(codigo));
        File.WriteAllBytes(Path.Combine(pasta, "bu00", ArquivoSave.Nome), dados);
        return PerfilDaCopia(codigo);
    }
}
