#nullable enable
// Imagens compactadas em ECM (Error Code Modeler, .img.ecm / .bin.ecm), comuns em downloads de discos de PS1.
// O ECM tira dos setores o que pode ser recalculado (sincronismo, EDC e ECC) e guarda o resto. Aqui a imagem é
// lida direto do .ecm, sem descompactar para outro arquivo: um índice dos blocos é montado uma vez e cada setor
// é reconstruído (com EDC/ECC recalculados) quando é lido. Formato: o do ecm/unecm de Neill Corlett.
namespace FF1.Psx.Cd;

/// <summary>Abre um arquivo de imagem (faixa) como fluxo de leitura: .ecm descompactado na hora, o resto direto.</summary>
public static class ArquivoImagem
{
    public static bool EhEcm(string caminho) => caminho.EndsWith(".ecm", StringComparison.OrdinalIgnoreCase);

    public static Stream Abrir(string caminho) =>
        EhEcm(caminho) ? new FluxoEcm(caminho) : new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.Read);

    /// <summary>Tamanho da imagem já descompactada.</summary>
    public static long Tamanho(string caminho) =>
        EhEcm(caminho) ? IndiceEcm.Obter(caminho).Tamanho : new FileInfo(caminho).Length;
}

/// <summary>Os blocos de um .ecm: onde cada um começa na imagem descompactada e no arquivo.</summary>
internal sealed class IndiceEcm
{
    private static readonly byte[] Assinatura = "ECM\0"u8.ToArray();
    private static readonly object Trava = new();
    private static readonly Dictionary<string, (DateTime Data, long Bytes, IndiceEcm Indice)> Cache = new(StringComparer.OrdinalIgnoreCase);

    // Tipo 0: n bytes crus. Tipo 1: setor Mode 1 (3 de endereço + 2048 → 2352).
    // Tipo 2: Mode 2 Form 1 (4 de subcabeçalho + 2048 → 2336). Tipo 3: Mode 2 Form 2 (4 + 2324 → 2336).
    internal static readonly int[] BytesEntrada = { 1, 3 + 2048, 4 + 2048, 4 + 2324 };
    internal static readonly int[] BytesSaida = { 1, 2352, 2336, 2336 };

    internal readonly List<long> InicioSaida = new();
    internal readonly List<long> InicioEcm = new();
    internal readonly List<byte> Tipo = new();
    internal readonly List<int> Quantidade = new();
    public long Tamanho { get; private set; }

    public static IndiceEcm Obter(string caminho)
    {
        string completo = Path.GetFullPath(caminho);
        var info = new FileInfo(completo);
        lock (Trava)
        {
            if (Cache.TryGetValue(completo, out var c) && c.Data == info.LastWriteTimeUtc && c.Bytes == info.Length)
                return c.Indice;
            IndiceEcm indice = Montar(completo);
            Cache[completo] = (info.LastWriteTimeUtc, info.Length, indice);
            return indice;
        }
    }

    private static IndiceEcm Montar(string caminho)
    {
        var indice = new IndiceEcm();
        using var f = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
        Span<byte> cabecalho = stackalloc byte[4];
        if (f.Read(cabecalho) != 4 || !cabecalho.SequenceEqual(Assinatura))
            throw new DiscoNaoSuportadoException($"{Path.GetFileName(caminho)} não é um arquivo ECM.");
        long saida = 0;
        while (true)
        {
            int c = f.ReadByte();
            if (c < 0) throw new DiscoNaoSuportadoException($"{Path.GetFileName(caminho)}: arquivo ECM incompleto.");
            int tipo = c & 3;
            long numero = (c >> 2) & 0x1F;
            int bits = 5;
            while ((c & 0x80) != 0)
            {
                c = f.ReadByte();
                if (c < 0 || bits > 31) throw new DiscoNaoSuportadoException($"{Path.GetFileName(caminho)}: arquivo ECM inválido.");
                numero |= (long)(c & 0x7F) << bits;
                bits += 7;
            }
            if (numero == 0xFFFFFFFF) break;   // fim (seguido do EDC do arquivo inteiro)
            numero++;
            if (numero > int.MaxValue) throw new DiscoNaoSuportadoException($"{Path.GetFileName(caminho)}: arquivo ECM inválido.");
            indice.InicioSaida.Add(saida);
            indice.InicioEcm.Add(f.Position);
            indice.Tipo.Add((byte)tipo);
            indice.Quantidade.Add((int)numero);
            saida += numero * BytesSaida[tipo];
            long proximo = f.Position + numero * BytesEntrada[tipo];
            if (proximo > f.Length) throw new DiscoNaoSuportadoException($"{Path.GetFileName(caminho)}: arquivo ECM incompleto.");
            f.Position = proximo;
        }
        indice.Tamanho = saida;
        return indice;
    }

    /// <summary>Bloco que contém a posição (busca binária).</summary>
    public int Bloco(long posicao)
    {
        int baixo = 0, alto = InicioSaida.Count - 1;
        while (baixo < alto)
        {
            int meio = (baixo + alto + 1) / 2;
            if (InicioSaida[meio] <= posicao) baixo = meio; else alto = meio - 1;
        }
        return baixo;
    }
}

/// <summary>Leitura com posicionamento livre da imagem descompactada de um .ecm.</summary>
public sealed class FluxoEcm : Stream
{
    private readonly FileStream _ecm;
    private readonly IndiceEcm _indice;
    private readonly byte[] _setor = new byte[2352];
    private readonly byte[] _entrada = new byte[4 + 2324];
    private long _posicao;
    private long _unidadeEmCache = -1;   // posição de saída do setor guardado em _setor

    public FluxoEcm(string caminho)
    {
        _indice = IndiceEcm.Obter(caminho);
        _ecm = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    public override bool CanRead => true;
    public override bool CanSeek => true;
    public override bool CanWrite => false;
    public override long Length => _indice.Tamanho;
    public override long Position
    {
        get => _posicao;
        set => _posicao = value < 0 ? throw new ArgumentOutOfRangeException(nameof(value)) : value;
    }

    public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public override int Read(Span<byte> destino)
    {
        int lidos = 0;
        while (destino.Length > 0 && _posicao < _indice.Tamanho)
        {
            int b = _indice.Bloco(_posicao);
            int tipo = _indice.Tipo[b];
            long dentro = _posicao - _indice.InicioSaida[b];
            int n;
            if (tipo == 0)
            {
                long restante = (long)_indice.Quantidade[b] - dentro;
                n = (int)Math.Min(destino.Length, restante);
                _ecm.Position = _indice.InicioEcm[b] + dentro;
                _ecm.ReadExactly(destino[..n]);
            }
            else
            {
                int saida = IndiceEcm.BytesSaida[tipo];
                long unidade = dentro / saida;
                int noSetor = (int)(dentro % saida);
                long inicioUnidade = _indice.InicioSaida[b] + unidade * saida;
                if (_unidadeEmCache != inicioUnidade)
                {
                    _ecm.Position = _indice.InicioEcm[b] + unidade * IndiceEcm.BytesEntrada[tipo];
                    _ecm.ReadExactly(_entrada.AsSpan(0, IndiceEcm.BytesEntrada[tipo]));
                    ReconstruirSetor(tipo, _entrada, _setor);
                    _unidadeEmCache = inicioUnidade;
                }
                // Mode 2 sai sem os 16 bytes de sincronismo e cabeçalho (eles vêm em blocos crus do tipo 0).
                int base0 = tipo == 1 ? 0 : 0x10;
                n = Math.Min(destino.Length, saida - noSetor);
                _setor.AsSpan(base0 + noSetor, n).CopyTo(destino);
            }
            destino = destino[n..];
            _posicao += n;
            lidos += n;
        }
        return lidos;
    }

    /// <summary>Monta o setor de 2352 bytes a partir do que o ECM guardou (como o unecm).</summary>
    internal static void ReconstruirSetor(int tipo, ReadOnlySpan<byte> entrada, byte[] setor)
    {
        Array.Clear(setor);
        switch (tipo)
        {
            case 1:
                setor[0] = 0; setor.AsSpan(1, 10).Fill(0xFF); setor[11] = 0;
                entrada[..3].CopyTo(setor.AsSpan(0x0C));
                setor[0x0F] = 1;
                entrada.Slice(3, 2048).CopyTo(setor.AsSpan(0x10));
                EccEdc.Gerar(setor, 1);
                break;
            case 2:
                entrada[..4].CopyTo(setor.AsSpan(0x14));
                entrada.Slice(4, 2048).CopyTo(setor.AsSpan(0x18));
                setor.AsSpan(0x14, 4).CopyTo(setor.AsSpan(0x10));
                EccEdc.Gerar(setor, 2);
                break;
            case 3:
                entrada[..4].CopyTo(setor.AsSpan(0x14));
                entrada.Slice(4, 2324).CopyTo(setor.AsSpan(0x18));
                setor.AsSpan(0x14, 4).CopyTo(setor.AsSpan(0x10));
                EccEdc.Gerar(setor, 3);
                break;
        }
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        Position = origin switch
        {
            SeekOrigin.Begin => offset,
            SeekOrigin.Current => _posicao + offset,
            _ => _indice.Tamanho + offset,
        };
        return _posicao;
    }

    public override void Flush() { }
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing) _ecm.Dispose();
        base.Dispose(disposing);
    }
}

/// <summary>EDC (CRC de 32 bits) e ECC (Reed-Solomon P e Q) dos setores de CD-ROM (ECMA-130).</summary>
public static class EccEdc
{
    private static readonly byte[] EccF = new byte[256];
    private static readonly byte[] EccB = new byte[256];
    private static readonly uint[] EdcTabela = new uint[256];

    static EccEdc()
    {
        for (int i = 0; i < 256; i++)
        {
            int j = (i << 1) ^ ((i & 0x80) != 0 ? 0x11D : 0);
            EccF[i] = (byte)j;
            EccB[i ^ j] = (byte)i;
            uint edc = (uint)i;
            for (int k = 0; k < 8; k++)
                edc = (edc >> 1) ^ ((edc & 1) != 0 ? 0xD8018001u : 0);
            EdcTabela[i] = edc;
        }
    }

    public static uint Edc(ReadOnlySpan<byte> dados)
    {
        uint edc = 0;
        foreach (byte b in dados)
            edc = (edc >> 8) ^ EdcTabela[(edc ^ b) & 0xFF];
        return edc;
    }

    private static void EscreverEdc(byte[] setor, int inicio, int tamanho, int destino)
    {
        uint edc = Edc(setor.AsSpan(inicio, tamanho));
        setor[destino] = (byte)edc;
        setor[destino + 1] = (byte)(edc >> 8);
        setor[destino + 2] = (byte)(edc >> 16);
        setor[destino + 3] = (byte)(edc >> 24);
    }

    private static void BlocoEcc(byte[] setor, int fonte, int maiores, int menores, int multMaior, int incMenor, int destino)
    {
        int tamanho = maiores * menores;
        for (int maior = 0; maior < maiores; maior++)
        {
            int indice = (maior >> 1) * multMaior + (maior & 1);
            byte a = 0, b = 0;
            for (int menor = 0; menor < menores; menor++)
            {
                byte valor = setor[fonte + indice];
                indice += incMenor;
                if (indice >= tamanho) indice -= tamanho;
                a ^= valor;
                b ^= valor;
                a = EccF[a];
            }
            a = EccB[EccF[a] ^ b];
            setor[destino + maior] = a;
            setor[destino + maior + maiores] = (byte)(a ^ b);
        }
    }

    private static void Ecc(byte[] setor, bool zerarEndereco)
    {
        Span<byte> endereco = stackalloc byte[4];
        setor.AsSpan(0x0C, 4).CopyTo(endereco);
        if (zerarEndereco) setor.AsSpan(0x0C, 4).Clear();
        BlocoEcc(setor, 0x0C, 86, 24, 2, 86, 0x81C);   // P
        BlocoEcc(setor, 0x0C, 52, 43, 86, 88, 0x8C8);  // Q
        endereco.CopyTo(setor.AsSpan(0x0C, 4));
    }

    /// <summary>Tipo 1: Mode 1. Tipo 2: Mode 2 Form 1. Tipo 3: Mode 2 Form 2.</summary>
    public static void Gerar(byte[] setor, int tipo)
    {
        switch (tipo)
        {
            case 1:
                EscreverEdc(setor, 0, 0x810, 0x810);
                setor.AsSpan(0x814, 8).Clear();
                Ecc(setor, false);
                break;
            case 2:
                EscreverEdc(setor, 0x10, 0x808, 0x818);
                Ecc(setor, true);
                break;
            case 3:
                EscreverEdc(setor, 0x10, 0x91C, 0x92C);
                break;
        }
    }
}
