using System.Globalization;

namespace FF1.Psx.Cd;

/// <param name="SetorNoArquivo">Setor do arquivo onde a trilha começa (diferente de 0 quando várias trilhas
/// dividem um .bin único, T13.2).</param>
/// <param name="PregapVirtual">Setores de silêncio no começo da trilha que não existem no arquivo: o pregap
/// (INDEX 00) de 2 s que a imagem do jogador não traz. <see cref="Setores"/> já os inclui.</param>
public sealed record TrilhaCd(int Numero, string Caminho, int LbaArquivo, int LbaInicio, int Setores, int SetorNoArquivo = 0,
    int PregapVirtual = 0);

public sealed partial class ImagemCd : IDisposable
{
    private const int BytesSetor = 2352;
    private const int BytesDados = 2048;
    private const int DeslocamentoDados = 24;
    private readonly Stream _dados;
    private readonly int _setoresDados;
    private bool _disposed;

    public IReadOnlyList<TrilhaCd> Trilhas { get; }

    public ImagemCd(string caminhoDisc01)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminhoDisc01);
        string caminhoCompleto = Path.GetFullPath(caminhoDisc01);
        _dados = new FileStream(caminhoCompleto, FileMode.Open, FileAccess.Read, FileShare.Read);

        try
        {
            if (_dados.Length % BytesSetor != 0)
                throw new InvalidDataException($"A trilha de dados não contém setores completos: {_dados.Length} bytes.");

            long setores = _dados.Length / BytesSetor;
            if (setores > int.MaxValue)
                throw new InvalidDataException("A trilha de dados excede a quantidade de setores suportada.");
            _setoresDados = (int)setores;

            string diretorio = Path.GetDirectoryName(caminhoCompleto)
                ?? throw new InvalidOperationException("Não foi possível determinar a pasta dos dados do CD.");
            Trilhas = Array.AsReadOnly(CriarTabelaTrilhas(caminhoCompleto, diretorio, _setoresDados));
        }
        catch
        {
            _dados.Dispose();
            throw;
        }
    }

    public byte[] LerSetor(int lba)
    {
        byte[] setorBruto = LerSetorBruto(lba);
        return setorBruto.AsSpan(DeslocamentoDados, BytesDados).ToArray();
    }

    public byte[] LerSetorBruto(int lba)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if ((uint)lba >= (uint)_setoresDados)
            throw new ArgumentOutOfRangeException(nameof(lba), lba, "LBA fora da trilha de dados.");

        byte[] setor = new byte[BytesSetor];
        lock (_dados)
        {
            _dados.Position = (long)lba * BytesSetor;
            _dados.ReadExactly(setor);
        }
        return setor;
    }

    public static (int m, int s, int f) LbaParaMsf(int lba)
    {
        int quadros = checked(lba + 150);
        if (quadros < 0)
            throw new ArgumentOutOfRangeException(nameof(lba));
        return (quadros / 4500, (quadros / 75) % 60, quadros % 75);
    }

    public static int MsfParaLba(int m, int s, int f)
    {
        if (m < 0)
            throw new ArgumentOutOfRangeException(nameof(m));
        if ((uint)s >= 60)
            throw new ArgumentOutOfRangeException(nameof(s));
        if ((uint)f >= 75)
            throw new ArgumentOutOfRangeException(nameof(f));
        return checked((m * 60 + s) * 75 + f - 150);
    }

    public static byte ParaBcd(int valor)
    {
        if ((uint)valor > 99)
            throw new ArgumentOutOfRangeException(nameof(valor));
        return (byte)((valor / 10 << 4) | (valor % 10));
    }

    public static int DeBcd(byte valor)
    {
        int dezenas = valor >> 4;
        int unidades = valor & 0x0F;
        if (dezenas > 9 || unidades > 9)
            throw new ArgumentOutOfRangeException(nameof(valor));
        return dezenas * 10 + unidades;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _dados.Dispose();
        _disposed = true;
    }

    private static TrilhaCd[] CriarTabelaTrilhas(string caminhoDisc01, string diretorio, int setoresDados)
    {
        string caminhoCue = Path.Combine(diretorio, "DISC.cue");
        List<DefinicaoTrilha> definicoes = LerCue(caminhoCue);
        if (definicoes.Count != 27)
            throw new InvalidDataException($"Esperadas 27 trilhas no cue, encontradas {definicoes.Count}.");

        var trilhas = new TrilhaCd[definicoes.Count];
        long proximoLbaArquivo = 0;
        for (int i = 0; i < definicoes.Count; i++)
        {
            DefinicaoTrilha definicao = definicoes[i];
            int numeroEsperado = i + 1;
            if (definicao.Numero != numeroEsperado)
                throw new InvalidDataException($"Trilha fora de ordem no cue: esperada {numeroEsperado}, encontrada {definicao.Numero}.");

            string caminho;
            int setores;
            if (definicao.Numero == 1)
            {
                if (definicao.Tipo != "MODE2/2352" || definicao.Indice01 != 0)
                    throw new InvalidDataException("A trilha 1 deve ser MODE2/2352 com INDEX 01 em 00:00:00.");
                caminho = caminhoDisc01;
                setores = setoresDados;
            }
            else
            {
                if (definicao.Tipo != "AUDIO")
                    throw new InvalidDataException($"A trilha {definicao.Numero} não está marcada como AUDIO.");

                caminho = Path.Combine(diretorio, "audio", $"TRACK{definicao.Numero:D2}.raw");
                long tamanho = new FileInfo(caminho).Length;
                if (tamanho % BytesSetor != 0)
                    throw new InvalidDataException($"A trilha {definicao.Numero} não contém setores completos: {tamanho} bytes.");

                long setoresArquivo = tamanho / BytesSetor;
                if (setoresArquivo > int.MaxValue)
                    throw new InvalidDataException($"A trilha {definicao.Numero} excede a quantidade de setores suportada.");
                setores = (int)setoresArquivo;
            }

            if (proximoLbaArquivo > int.MaxValue)
                throw new InvalidDataException("A imagem excede a faixa de LBA suportada.");
            int lbaArquivo = (int)proximoLbaArquivo;
            int lbaInicio = checked(lbaArquivo + definicao.Indice01);
            trilhas[i] = new TrilhaCd(definicao.Numero, caminho, lbaArquivo, lbaInicio, setores);
            proximoLbaArquivo = checked(proximoLbaArquivo + setores);
        }

        return trilhas;
    }

    private static List<DefinicaoTrilha> LerCue(string caminhoCue)
    {
        var trilhas = new List<DefinicaoTrilha>();
        DefinicaoTrilha atual = null;
        foreach (string linha in File.ReadLines(caminhoCue))
        {
            string texto = linha.Trim();
            if (texto.StartsWith("TRACK ", StringComparison.OrdinalIgnoreCase))
            {
                string[] partes = texto.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length != 3 ||
                    !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out int numero))
                    throw new InvalidDataException($"Linha TRACK inválida no cue: {linha}");

                atual = new DefinicaoTrilha(numero, partes[2].ToUpperInvariant(), -1);
                trilhas.Add(atual);
            }
            else if (texto.StartsWith("INDEX 01 ", StringComparison.OrdinalIgnoreCase))
            {
                if (atual == null)
                    throw new InvalidDataException("INDEX 01 encontrado antes de qualquer TRACK.");
                if (atual.Indice01 >= 0)
                    throw new InvalidDataException($"INDEX 01 duplicado na trilha {atual.Numero}.");

                string[] partes = texto.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length != 3)
                    throw new InvalidDataException($"Linha INDEX 01 inválida no cue: {linha}");
                atual.Indice01 = TempoCueParaSetores(partes[2]);
            }
        }

        if (trilhas.Any(trilha => trilha.Indice01 < 0))
            throw new InvalidDataException("Uma ou mais trilhas não possuem INDEX 01.");
        return trilhas;
    }

    private static int TempoCueParaSetores(string tempo)
    {
        string[] partes = tempo.Split(':');
        if (partes.Length != 3 ||
            !int.TryParse(partes[0], NumberStyles.None, CultureInfo.InvariantCulture, out int minutos) ||
            !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out int segundos) ||
            !int.TryParse(partes[2], NumberStyles.None, CultureInfo.InvariantCulture, out int quadros) ||
            minutos < 0 || (uint)segundos >= 60 || (uint)quadros >= 75)
            throw new InvalidDataException($"Tempo INDEX inválido no cue: {tempo}");

        return checked((minutos * 60 + segundos) * 75 + quadros);
    }

    private sealed class DefinicaoTrilha(int numero, string tipo, int indice01)
    {
        public int Numero { get; } = numero;
        public string Tipo { get; } = tipo;
        public int Indice01 { get; set; } = indice01;
    }
}
