using System.Buffers.Binary;
using System.Text;

namespace FF1.Psx.Cd;

public sealed class Iso9660
{
    private const int BytesSetor = 2048;
    private readonly ImagemCd _cd;
    private readonly Dictionary<string, (int Lba, int Tamanho)> _arquivos =
        new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, (int Lba, int Tamanho)> Arquivos => _arquivos;

    public Iso9660(ImagemCd cd)
    {
        ArgumentNullException.ThrowIfNull(cd);
        _cd = cd;

        byte[] pvd = _cd.LerSetor(16);
        if (pvd[0] != 1 || Encoding.ASCII.GetString(pvd, 1, 5) != "CD001")
            throw new InvalidDataException("O setor 16 não contém um Primary Volume Descriptor ISO9660.");

        ReadOnlySpan<byte> raiz = pvd.AsSpan(156, 34);
        int lbaRaiz = LerInt32(raiz.Slice(2, 4));
        int tamanhoRaiz = LerInt32(raiz.Slice(10, 4));
        PercorrerDiretorio(lbaRaiz, tamanhoRaiz, "\\");
    }

    private void PercorrerDiretorio(int lba, int tamanho, string prefixo)
    {
        byte[] dados = LerDados(lba, tamanho);
        int posicao = 0;
        while (posicao < dados.Length)
        {
            int tamanhoRegistro = dados[posicao];
            if (tamanhoRegistro == 0)
            {
                posicao = (posicao / BytesSetor + 1) * BytesSetor;
                continue;
            }
            if (tamanhoRegistro < 34 || posicao + tamanhoRegistro > dados.Length)
                throw new InvalidDataException($"Registro ISO9660 inválido no LBA {lba}.");

            ReadOnlySpan<byte> registro = dados.AsSpan(posicao, tamanhoRegistro);
            posicao += tamanhoRegistro;
            int lbaEntrada = LerInt32(registro.Slice(2, 4));
            int tamanhoEntrada = LerInt32(registro.Slice(10, 4));
            byte flags = registro[25];
            int tamanhoNome = registro[32];
            if (33 + tamanhoNome > registro.Length)
                throw new InvalidDataException($"Nome ISO9660 inválido no LBA {lba}.");

            if (tamanhoNome == 1 && registro[33] <= 1)
                continue;

            string nome = Encoding.ASCII.GetString(registro.Slice(33, tamanhoNome)).ToUpperInvariant();
            if ((flags & 2) != 0)
            {
                PercorrerDiretorio(lbaEntrada, tamanhoEntrada, prefixo + nome + "\\");
            }
            else
            {
                if (!nome.Contains(';'))
                    nome += ";1";
                string caminho = prefixo + nome;
                if (!_arquivos.TryAdd(caminho, (lbaEntrada, tamanhoEntrada)))
                    throw new InvalidDataException($"Arquivo ISO9660 duplicado: {caminho}");
            }
        }
    }

    /// <summary>Lê um arquivo do disco pelo caminho ISO9660 (ex.: "\GAME.EXE;1").</summary>
    public byte[] LerArquivo(string caminho)
    {
        if (!_arquivos.TryGetValue(caminho, out var entrada))
            throw new FileNotFoundException($"Arquivo não encontrado no disco: {caminho}");
        return LerDados(entrada.Lba, entrada.Tamanho);
    }

    private byte[] LerDados(int lba, int tamanho)
    {
        if (tamanho < 0)
            throw new InvalidDataException($"Tamanho de diretório ISO9660 inválido: {tamanho}.");

        byte[] resultado = new byte[tamanho];
        int copiados = 0;
        int setores = (int)(((long)tamanho + BytesSetor - 1) / BytesSetor);
        for (int i = 0; i < setores; i++)
        {
            byte[] setor = _cd.LerSetor(checked(lba + i));
            int quantidade = Math.Min(BytesSetor, tamanho - copiados);
            Buffer.BlockCopy(setor, 0, resultado, copiados, quantidade);
            copiados += quantidade;
        }
        return resultado;
    }

    private static int LerInt32(ReadOnlySpan<byte> bytes)
    {
        uint valor = BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        if (valor > int.MaxValue)
            throw new InvalidDataException($"Valor ISO9660 fora do intervalo suportado: {valor}.");
        return (int)valor;
    }
}
