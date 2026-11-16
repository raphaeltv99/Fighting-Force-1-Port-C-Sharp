#nullable enable

namespace FF1.App;

public sealed class ConfiguracaoSaves
{
    public string PastaRaiz { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FightingForce1", "saves");
    public string PerfilAtivo { get; set; } = "Padrao";
    public bool CartaoPorta1 { get; set; } = true;
    public bool CartaoPorta2 { get; set; } = true;
    public string PastaPerfilAtivo => Path.Combine(PastaRaiz, PerfilAtivo);

    public void Normalizar()
    {
        if (string.IsNullOrWhiteSpace(PastaRaiz)) PastaRaiz = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FightingForce1", "saves");
        PastaRaiz = Path.GetFullPath(PastaRaiz);
        if (!GerenciadorSaves.NomeValido(PerfilAtivo)) PerfilAtivo = "Padrao";
    }
}

public static class GerenciadorSaves
{
    public static bool NomeValido(string? nome) => !string.IsNullOrWhiteSpace(nome)
        && nome is not "." and not ".." && nome.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
        && !nome.Contains('/') && !nome.Contains('\\');

    public static string CriarPerfil(ConfiguracaoSaves c, string nome)
    {
        string pasta = PastaSegura(c, nome); Directory.CreateDirectory(Path.Combine(pasta, "bu00")); Directory.CreateDirectory(Path.Combine(pasta, "bu10")); return pasta;
    }

    public static void DuplicarPerfil(ConfiguracaoSaves c, string origem, string destino)
    {
        string de = PastaSegura(c, origem), para = PastaSegura(c, destino);
        if (!Directory.Exists(de)) throw new DirectoryNotFoundException(de);
        if (Directory.Exists(para)) throw new IOException("O perfil de destino já existe.");
        CopiarDiretorio(de, para, false);
    }

    public static string ExportarPerfil(ConfiguracaoSaves c, string nome, string destino)
    {
        string origem = PastaSegura(c, nome); string arquivo = Path.GetFullPath(destino);
        if (File.Exists(arquivo)) throw new IOException("O arquivo de exportação já existe.");
        Directory.CreateDirectory(Path.GetDirectoryName(arquivo)!);
        System.IO.Compression.ZipFile.CreateFromDirectory(origem, arquivo);
        return arquivo;
    }

    public static void ImportarPerfil(ConfiguracaoSaves c, string arquivo, string nome, bool confirmarSobrescrita)
    {
        string destino = PastaSegura(c, nome);
        if (Directory.Exists(destino))
        {
            if (!confirmarSobrescrita) throw new IOException("Confirmação explícita necessária para sobrescrever o perfil.");
            string backup = destino + ".backup-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            Directory.Move(destino, backup);
        }
        Directory.CreateDirectory(destino);
        try { System.IO.Compression.ZipFile.ExtractToDirectory(Path.GetFullPath(arquivo), destino); ValidarConteudo(destino); }
        catch { if (Directory.Exists(destino)) Directory.Delete(destino, true); throw; }
    }

    public static IReadOnlyList<string> Listar(ConfiguracaoSaves c)
    {
        c.Normalizar(); if (!Directory.Exists(c.PastaRaiz)) return Array.Empty<string>();
        return Directory.GetDirectories(c.PastaRaiz).Select(Path.GetFileName).Where(n => n != null && !n.Contains(".backup-")).Cast<string>().Order().ToArray();
    }

    private static string PastaSegura(ConfiguracaoSaves c, string nome)
    {
        c.Normalizar(); if (!NomeValido(nome)) throw new ArgumentException("Nome de perfil inválido.", nameof(nome));
        string raiz = Path.GetFullPath(c.PastaRaiz) + Path.DirectorySeparatorChar;
        string resultado = Path.GetFullPath(Path.Combine(c.PastaRaiz, nome));
        if (!resultado.StartsWith(raiz, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("O caminho sai da raiz de saves.");
        return resultado;
    }

    private static void CopiarDiretorio(string origem, string destino, bool sobrescrever)
    {
        Directory.CreateDirectory(destino);
        foreach (string arquivo in Directory.GetFiles(origem)) File.Copy(arquivo, Path.Combine(destino, Path.GetFileName(arquivo)), sobrescrever);
        foreach (string pasta in Directory.GetDirectories(origem)) CopiarDiretorio(pasta, Path.Combine(destino, Path.GetFileName(pasta)), sobrescrever);
    }

    private static void ValidarConteudo(string pasta)
    {
        foreach (string item in Directory.GetFiles(pasta, "*", SearchOption.AllDirectories))
            if (!Path.GetFullPath(item).StartsWith(Path.GetFullPath(pasta) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Conteúdo fora do perfil.");
    }
}
