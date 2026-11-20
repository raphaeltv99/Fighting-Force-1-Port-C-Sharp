// Lê um executável PS-X EXE e copia o código/dados para a RAM emulada, como o PS1 faz.
// Cabeçalho: pc0 em 0x10, gp0 em 0x14, endereço de carga em 0x18, tamanho em 0x1C, pilha em 0x30.
// O código começa no byte 0x800 do arquivo.
namespace FF1.Runtime;

public static class CarregadorExe
{
    public sealed record InfoExe(uint Pc0, uint Gp0, uint EnderecoCarga, uint TamanhoCodigo, uint Pilha);

    public static InfoExe Carregar(string caminho) => Carregar(File.ReadAllBytes(caminho), Path.GetFileName(caminho));

    /// <summary>Carrega um PS-X EXE já lido (por exemplo, de dentro da imagem do disco).</summary>
    public static InfoExe Carregar(byte[] d, string nome)
    {
        ArgumentNullException.ThrowIfNull(d);
        string caminho = nome;
        if (d.Length < 0x800 || System.Text.Encoding.ASCII.GetString(d, 0, 8) != "PS-X EXE")
            throw new InvalidDataException($"{caminho} não é um PS-X EXE");
        uint pc0 = BitConverter.ToUInt32(d, 0x10);
        uint gp0 = BitConverter.ToUInt32(d, 0x14);
        uint tAddr = BitConverter.ToUInt32(d, 0x18);
        uint tSize = BitConverter.ToUInt32(d, 0x1C);
        uint sAddr = BitConverter.ToUInt32(d, 0x30);
        int n = (int)Math.Min(tSize, (uint)(d.Length - 0x800));
        Mem.CopiarParaRam(d, 0x800, tAddr, n);
        Log.Info($"EXE carregado: {Path.GetFileName(caminho)} pc0=0x{pc0:X8} carga=0x{tAddr:X8} tamanho=0x{tSize:X}");
        return new InfoExe(pc0, gp0, tAddr, tSize, sAddr);
    }
}
