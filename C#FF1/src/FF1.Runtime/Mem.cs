// Memória emulada do PlayStation: 2 MB de RAM + 1 KB de scratchpad.
// Endereços 0x80xxxxxx, 0xA0xxxxxx e 0x00xxxxxx apontam para a MESMA RAM.
// Little-endian. Leituras/escritas desalinhadas são permitidas (montadas byte a byte).
namespace FF1.Runtime;

public static class Mem
{
    public const int TamanhoRam = 0x200000;       // 2 MB
    public const int TamanhoScratch = 0x400;      // 1 KB
    public const uint InicioScratch = 0x1F800000;

    public static readonly byte[] Ram = new byte[TamanhoRam];
    public static readonly byte[] Scratch = new byte[TamanhoScratch];

    /// <summary>T12.7: RAM extra do PC em 0x80200000 (512 KB), só com o widescreen (ver CamadaPc).</summary>
    public const int TamanhoRamExtra = 0x80000;
    public static readonly byte[] RamExtra = new byte[TamanhoRamExtra];
    /// <summary>Desligada: 0x200000-0x7FFFFF espelham a RAM de 2 MB, como no PS1.</summary>
    public static bool RamExtraAtiva { get; set; }

    /// <summary>Chamado ao LER um endereço que não é RAM nem scratchpad (registradores de hardware).
    /// Parâmetros: endereço, tamanho em bytes (1, 2 ou 4). Retorna o valor lido.</summary>
    public static Func<uint, int, uint> LerHardware = (end, tam) =>
    {
        Log.AvisoUmaVez("lerhw" + end.ToString("X8"),
            $"Leitura de hardware não tratada em 0x{end:X8} ({tam} bytes), PC=0x{Cpu.Pc:X8}");
        return 0;
    };

    /// <summary>Chamado ao ESCREVER num endereço que não é RAM nem scratchpad.</summary>
    public static Action<uint, int, uint> EscreverHardware = (end, tam, valor) =>
    {
        Log.AvisoUmaVez("escrhw" + end.ToString("X8"),
            $"Escrita de hardware não tratada em 0x{end:X8} ({tam} bytes) = 0x{valor:X}, PC=0x{Cpu.Pc:X8}");
    };

    /// <summary>Converte um endereço em (vetor, índice). Retorna null se for hardware.</summary>
    private static byte[] Local(uint end, out int indice)
    {
        uint fisico = end & 0x1FFFFFFF;               // remove KUSEG/KSEG0/KSEG1
        if (fisico < 0x00800000)                       // RAM e seus espelhos
        {
            if (RamExtraAtiva && fisico - TamanhoRam < TamanhoRamExtra)
            {
                indice = (int)(fisico - TamanhoRam);
                return RamExtra;
            }
            indice = (int)(fisico & (TamanhoRam - 1));
            return Ram;
        }
        if (fisico >= InicioScratch && fisico < InicioScratch + TamanhoScratch)
        {
            indice = (int)(fisico - InicioScratch);
            return Scratch;
        }
        indice = 0;
        return null;
    }

    // ---------------- Leitura ----------------
    public static byte U8(uint end)
    {
        var v = Local(end, out int i);
        return v != null ? v[i] : (byte)LerHardware(end, 1);
    }

    public static sbyte S8(uint end) => (sbyte)U8(end);

    public static ushort U16(uint end)
    {
        var v = Local(end, out int i);
        if (v == null) return (ushort)LerHardware(end, 2);
        if (i + 1 < v.Length) return (ushort)(v[i] | (v[i + 1] << 8));
        return (ushort)(U8(end) | (U8(end + 1) << 8));
    }

    public static short S16(uint end) => (short)U16(end);

    public static uint U32(uint end)
    {
        var v = Local(end, out int i);
        if (v == null) return LerHardware(end, 4);
        if (i + 3 < v.Length) return (uint)(v[i] | (v[i + 1] << 8) | (v[i + 2] << 16) | (v[i + 3] << 24));
        return (uint)(U16(end) | (U16(end + 2) << 16));
    }

    public static int S32(uint end) => (int)U32(end);

    // ---------------- Escrita ----------------
    public static void W8(uint end, uint valor)
    {
        var v = Local(end, out int i);
        if (v != null) v[i] = (byte)valor;
        else EscreverHardware(end, 1, valor & 0xFF);
    }

    public static void W16(uint end, uint valor)
    {
        var v = Local(end, out int i);
        if (v == null) { EscreverHardware(end, 2, valor & 0xFFFF); return; }
        if (i + 1 < v.Length) { v[i] = (byte)valor; v[i + 1] = (byte)(valor >> 8); return; }
        W8(end, valor); W8(end + 1, valor >> 8);
    }

    public static void W32(uint end, uint valor)
    {
        var v = Local(end, out int i);
        if (v == null) { EscreverHardware(end, 4, valor); return; }
        if (i + 3 < v.Length)
        {
            v[i] = (byte)valor; v[i + 1] = (byte)(valor >> 8);
            v[i + 2] = (byte)(valor >> 16); v[i + 3] = (byte)(valor >> 24);
            return;
        }
        W16(end, valor); W16(end + 2, valor >> 16);
    }

    // Sobrecargas com int: permitem W32(end, -1) e W16(end, algumShort) sem cast.
    public static void W8(uint end, int valor) => W8(end, (uint)valor);
    public static void W16(uint end, int valor) => W16(end, (uint)valor);
    public static void W32(uint end, int valor) => W32(end, (uint)valor);

    // ---------------- Blocos e textos ----------------
    /// <summary>Copia byte a byte, do início para o fim.</summary>
    public static void Copiar(uint destino, uint origem, int quantidade)
    {
        for (int k = 0; k < quantidade; k++) W8(destino + (uint)k, U8(origem + (uint)k));
    }

    public static void Preencher(uint destino, byte valor, int quantidade)
    {
        for (int k = 0; k < quantidade; k++) W8(destino + (uint)k, valor);
    }

    public static void CopiarParaRam(byte[] origem, int deslocamento, uint destino, int quantidade)
    {
        for (int k = 0; k < quantidade; k++) W8(destino + (uint)k, origem[deslocamento + k]);
    }

    public static void CopiarDaRam(uint origem, byte[] destino, int deslocamento, int quantidade)
    {
        for (int k = 0; k < quantidade; k++) destino[deslocamento + k] = U8(origem + (uint)k);
    }

    /// <summary>Lê um texto ASCII terminado em 0. Para em 'maximo' caracteres.</summary>
    public static string LerTexto(uint end, int maximo = 4096)
    {
        var sb = new System.Text.StringBuilder();
        for (int k = 0; k < maximo; k++)
        {
            byte b = U8(end + (uint)k);
            if (b == 0) break;
            sb.Append((char)b);
        }
        return sb.ToString();
    }

    /// <summary>Escreve um texto ASCII e o 0 final.</summary>
    public static void EscreverTexto(uint end, string texto)
    {
        for (int k = 0; k < texto.Length; k++) W8(end + (uint)k, (byte)texto[k]);
        W8(end + (uint)texto.Length, 0);
    }

    /// <summary>Zera RAM e scratchpad (testes e boot).</summary>
    public static void Zerar()
    {
        Array.Clear(Ram);
        Array.Clear(Scratch);
        Array.Clear(RamExtra);
    }
}
