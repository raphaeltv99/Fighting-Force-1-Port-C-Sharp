// Log do porte: grava no console e no arquivo ff1.log (na pasta onde o programa roda).
namespace FF1.Runtime;

public static class Log
{
    private static readonly object Trava = new();
    private static readonly HashSet<string> JaAvisados = new();
    private static StreamWriter _arquivo;

    /// <summary>Se false, não escreve no console (só no arquivo).</summary>
    public static bool NoConsole = true;

    public static void Info(string msg) => Escrever("INFO ", msg);
    public static void Aviso(string msg) => Escrever("AVISO", msg);
    public static void Erro(string msg) => Escrever("ERRO ", msg);

    /// <summary>Escreve o aviso só na primeira vez que a chave aparece (evita encher o log).</summary>
    public static void AvisoUmaVez(string chave, string msg)
    {
        lock (Trava)
        {
            if (!JaAvisados.Add(chave)) return;
        }
        Aviso(msg);
    }

    private static void Escrever(string nivel, string msg)
    {
        string linha = $"{DateTime.Now:HH:mm:ss.fff} {nivel} {msg}";
        lock (Trava)
        {
            _arquivo ??= new StreamWriter("ff1.log", append: false) { AutoFlush = true };
            _arquivo.WriteLine(linha);
            if (NoConsole) Console.WriteLine(linha);
        }
    }
}
