#nullable enable
using System.Text.Json;

namespace FF1.App;

public static class ArmazenamentoConfiguracao
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string CaminhoPadrao()
    {
        string raiz = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(raiz))
            raiz = AppContext.BaseDirectory;
        return Path.Combine(raiz, "FightingForce1", "configuracao.json");
    }

    public static ConfiguracaoUsuario Carregar(string caminho)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        if (!File.Exists(caminho))
            return new ConfiguracaoUsuario();

        try
        {
            ConfiguracaoUsuario configuracao = JsonSerializer.Deserialize<ConfiguracaoUsuario>(
                File.ReadAllText(caminho), OpcoesJson) ?? new ConfiguracaoUsuario();
            configuracao.Normalizar();
            return configuracao;
        }
        catch (JsonException)
        {
            PreservarCorrompido(caminho);
            return new ConfiguracaoUsuario();
        }
    }

    public static void Salvar(string caminho, ConfiguracaoUsuario configuracao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        ArgumentNullException.ThrowIfNull(configuracao);
        configuracao.Normalizar();

        string caminhoCompleto = Path.GetFullPath(caminho);
        string pasta = Path.GetDirectoryName(caminhoCompleto)
            ?? throw new ArgumentException("O caminho da configuração não possui uma pasta.", nameof(caminho));
        Directory.CreateDirectory(pasta);

        string temporario = caminhoCompleto + ".tmp";
        try
        {
            File.WriteAllText(temporario, JsonSerializer.Serialize(configuracao, OpcoesJson));
            File.Move(temporario, caminhoCompleto, true);
        }
        finally
        {
            if (File.Exists(temporario))
                File.Delete(temporario);
        }
    }

    private static void PreservarCorrompido(string caminho)
    {
        string destino = caminho + ".corrompido";
        int sufixo = 1;
        while (File.Exists(destino))
            destino = caminho + $".corrompido.{sufixo++}";
        File.Move(caminho, destino);
    }
}
