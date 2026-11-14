#nullable enable
// Verificador por função (T8.8): roda a função ORIGINAL (MIPS) e a versão C# a partir do mesmo
// estado e compara RAM, scratchpad, GTE e retorno. O jogo continua com o resultado ORIGINAL.
// Só vale para funções puras (SIM no PUREZA.tsv): o estado de hardware não é copiado.
using System.Globalization;
using System.Text;

namespace FF1.Runtime;

public static class Verificador
{
    public const string ArquivoLog = "verificacao.log";
    public const string ArquivoResultado = "verificacao_resultado.tsv";
    private const int MaxBytesNoLog = 20;

    private sealed class Contagem
    {
        public string Nome = "";
        public int Verificadas;
        public int Iguais;
        public int Diferentes;
    }

    private static readonly Dictionary<uint, Contagem> Alvos = new();
    private static int MaxPorFuncao;
    private static StreamWriter? Log_;
    private static string PastaSaida = ".";

    /// <summary>Quantas funções estão sendo verificadas.</summary>
    public static int Quantidade => Alvos.Count;

    /// <summary>Guarda os endereços marcados SIM no PUREZA.tsv e instala o interceptador.</summary>
    public static void Configurar(IEnumerable<uint> enderecos, int maxPorFuncao, string arquivoPureza)
    {
        Configurar(enderecos, maxPorFuncao, arquivoPureza, ".");
    }

    public static void Configurar(IEnumerable<uint> enderecos, int maxPorFuncao, string arquivoPureza,
        string pastaSaida)
    {
        Alvos.Clear();
        MaxPorFuncao = maxPorFuncao;
        PastaSaida = pastaSaida;

        var pureza = LerPureza(arquivoPureza);
        foreach (uint bruto in enderecos)
        {
            uint e = Despacho.Normalizar(bruto);
            if (!pureza.TryGetValue(e, out var linha))
            {
                Log.Aviso($"Verificador: 0x{e:X8} não está no {Path.GetFileName(arquivoPureza)}; ignorado.");
                continue;
            }
            if (linha.Pura != "SIM")
            {
                Log.Aviso($"Verificador: 0x{e:X8} {linha.Nome} não é pura ({linha.Pura}); ignorado.");
                continue;
            }
            if (!Despacho.Tem(e))
            {
                Log.Aviso($"Verificador: 0x{e:X8} {linha.Nome} não tem versão C# ligada; ignorado.");
                continue;
            }
            Alvos[e] = new Contagem { Nome = linha.Nome };
        }

        Directory.CreateDirectory(PastaSaida);
        Log_?.Dispose();
        Log_ = new StreamWriter(Path.Combine(PastaSaida, ArquivoLog), false, new UTF8Encoding(false))
        {
            AutoFlush = true
        };
        Log_.WriteLine($"# Verificador: {Alvos.Count} função(ões), até {maxPorFuncao} chamada(s) cada");
        GravarResultado();

        Mips.ChamarCSharp = Interceptar;
        Log.Info($"Verificador: {Alvos.Count} função(ões) pura(s) a verificar.");
    }

    /// <summary>Volta ao despacho normal e fecha os arquivos.</summary>
    public static void Desinstalar()
    {
        if (Log_ != null)
        {
            GravarResultado();
            Log_.Dispose();
            Log_ = null;
        }
        Alvos.Clear();
        Mips.ChamarCSharp = Despacho.ChamarCSharp;
    }

    public static uint Interceptar(uint pc, uint[] args)
    {
        uint e = Despacho.Normalizar(pc);
        if (!Alvos.TryGetValue(e, out var contagem) || contagem.Verificadas >= MaxPorFuncao)
            return Despacho.ChamarCSharp(pc, args);

        // S0: estado de entrada.
        byte[] ram0 = (byte[])Mem.Ram.Clone();
        byte[] scratch0 = (byte[])Mem.Scratch.Clone();
        uint[] r0 = (uint[])Cpu.R.Clone();
        uint hi0 = Cpu.Hi, lo0 = Cpu.Lo;
        Gte.Estado gte0 = Gte.Salvar();
        uint spEntrada = Cpu.R[Cpu.SP];

        // A: função original (MIPS).
        uint rA;
        Despacho.Desligar(e);
        try
        {
            rA = Mips.Chamar(e, args);
        }
        finally
        {
            Despacho.Ligar(e);
        }
        byte[] ramA = (byte[])Mem.Ram.Clone();
        byte[] scratchA = (byte[])Mem.Scratch.Clone();
        uint[] rA_ = (uint[])Cpu.R.Clone();
        uint hiA = Cpu.Hi, loA = Cpu.Lo;
        Gte.Estado gteA = Gte.Salvar();

        // Restaura S0 e roda a versão C#.
        Restaurar(ram0, scratch0, r0, hi0, lo0, gte0);
        uint rB = Despacho.ChamarCSharp(e, args);
        byte[] ramB = (byte[])Mem.Ram.Clone();
        byte[] scratchB = (byte[])Mem.Scratch.Clone();
        Gte.Estado gteB = Gte.Salvar();

        // Compara A × B.
        var diferencas = new List<string>();
        int bytesDiferentes = 0;
        uint ignorarDe = (spEntrada - 0x10000u) & 0x1FFFFF;
        uint ignorarAte = (spEntrada + 0x10u) & 0x1FFFFF;
        for (int i = 0; i < ramA.Length; i++)
        {
            if (ramA[i] == ramB[i]) continue;
            if ((uint)i >= ignorarDe && (uint)i < ignorarAte) continue;
            if (bytesDiferentes++ < MaxBytesNoLog)
                diferencas.Add($"  RAM 0x{0x80000000u | (uint)i:X8}: original={ramA[i]:X2} C#={ramB[i]:X2}");
        }
        for (int i = 0; i < scratchA.Length; i++)
        {
            if (scratchA[i] == scratchB[i]) continue;
            if (bytesDiferentes++ < MaxBytesNoLog)
                diferencas.Add($"  SCRATCH 0x{0x1F800000u + (uint)i:X8}: original={scratchA[i]:X2} C#={scratchB[i]:X2}");
        }
        if (bytesDiferentes > MaxBytesNoLog)
            diferencas.Add($"  ... {bytesDiferentes} bytes diferentes no total");
        foreach (string campo in gteA.Diferencas(gteB))
            diferencas.Add($"  GTE {campo} diferente");
        if (Despacho.RetornaValor(e) && rA != rB)
            diferencas.Add($"  retorno: original=0x{rA:X8} C#=0x{rB:X8}");

        contagem.Verificadas++;
        string argumentos = string.Join(",", args.Select(a => "0x" + a.ToString("X8", CultureInfo.InvariantCulture)));
        if (diferencas.Count == 0)
        {
            contagem.Iguais++;
            Log_?.WriteLine($"0x{e:X8} {contagem.Nome} chamada {contagem.Verificadas} ({argumentos}): IGUAL");
        }
        else
        {
            contagem.Diferentes++;
            Log_?.WriteLine($"0x{e:X8} {contagem.Nome} chamada {contagem.Verificadas} ({argumentos}): DIFERENTE");
            foreach (string linha in diferencas)
                Log_?.WriteLine(linha);
        }
        GravarResultado();

        // O jogo continua com o resultado ORIGINAL.
        Restaurar(ramA, scratchA, rA_, hiA, loA, gteA);
        return rA;
    }

    private static void Restaurar(byte[] ram, byte[] scratch, uint[] r, uint hi, uint lo, Gte.Estado gte)
    {
        Buffer.BlockCopy(ram, 0, Mem.Ram, 0, ram.Length);
        Buffer.BlockCopy(scratch, 0, Mem.Scratch, 0, scratch.Length);
        Array.Copy(r, Cpu.R, r.Length);
        Cpu.Hi = hi;
        Cpu.Lo = lo;
        Gte.Restaurar(gte);
    }

    private static void GravarResultado()
    {
        var sb = new StringBuilder();
        sb.Append("endereco\tnome\tverificadas\tiguais\tdiferentes\n");
        foreach (var (e, c) in Alvos.OrderBy(p => p.Key))
            sb.Append(CultureInfo.InvariantCulture, $"{e:X8}\t{c.Nome}\t{c.Verificadas}\t{c.Iguais}\t{c.Diferentes}\n");
        File.WriteAllText(Path.Combine(PastaSaida, ArquivoResultado), sb.ToString(), new UTF8Encoding(false));
    }

    private readonly record struct LinhaPureza(string Nome, string Pura);

    private static Dictionary<uint, LinhaPureza> LerPureza(string arquivo)
    {
        var resultado = new Dictionary<uint, LinhaPureza>();
        foreach (string linha in File.ReadLines(arquivo).Skip(1))
        {
            string[] c = linha.Split('\t');
            if (c.Length < 3) continue;
            if (!uint.TryParse(c[0], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint e))
                continue;
            resultado[Despacho.Normalizar(e)] = new LinhaPureza(c[1], c[2].Trim());
        }
        return resultado;
    }
}
