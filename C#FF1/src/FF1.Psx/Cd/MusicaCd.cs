using System.Buffers.Binary;

namespace FF1.Psx.Cd;

public static class MusicaCd
{
    private const int BytesSetor = 2352;
    private const int QuadrosPorSetor = 588;
    private const int BytesPorQuadro = 4;
    private static ImagemCd _imagem;
    private static Stream _stream;
    private static TrilhaCd _trilhaAberta;
    private static int _lbaAtual;
    private static int _quadroNoSetor;
    private static bool _tocando;
    private static bool _pausado;
    private static bool _mudo;

    public static int PosicaoLba => _lbaAtual;
    public static int QuadroNoSetor => _quadroNoSetor;
    public static bool Tocando => _tocando;
    public static bool Pausado => _pausado;
    public static bool Mudo => _mudo;

    public static void Configurar(ImagemCd imagem)
    {
        ArgumentNullException.ThrowIfNull(imagem);
        _stream?.Dispose();
        _stream = null;
        _trilhaAberta = null;
        _imagem = imagem;
        _lbaAtual = 0;
        _quadroNoSetor = 0;
        _tocando = false;
        _pausado = false;
        _mudo = false;
    }

    public static void DefinirPosicao(int lba)
    {
        if (lba < 0)
            throw new ArgumentOutOfRangeException(nameof(lba));
        _lbaAtual = lba;
        _quadroNoSetor = 0;
    }

    /// <summary>
    /// T13.2: faixas de música do disco original (o .cue da fase 1 tem 27 faixas: dados + 26 de áudio).
    /// Numa imagem só de dados, essas faixas existem só no sumário (TOC) e "tocam" em silêncio.
    /// </summary>
    public const int FaixasDeAudioDoOriginal = 26;

    /// <summary>A imagem não tem faixas de música (um .bin só de dados).</summary>
    public static bool SemMusica => _imagem != null && _imagem.FaixasDeAudio == 0;

    /// <summary>
    /// Imagem sem música: posição da faixa virtual 2..27. O GetTD do CD só devolve minuto e segundo,
    /// então cada faixa virtual começa num segundo inteiro, depois do fim da trilha de dados.
    /// </summary>
    public static int LbaFaixaVirtual(int numero)
    {
        if (numero < 2 || numero > FaixasDeAudioDoOriginal + 1)
            throw new ArgumentOutOfRangeException(nameof(numero));
        return (PrimeiroSegundoVirtual() + numero - 2) * 75 - 150;
    }

    /// <summary>Imagem sem música: número da faixa virtual que contém o LBA, ou 0 se nenhuma.</summary>
    public static int FaixaVirtual(int lba)
    {
        if (!SemMusica || lba < 0) return 0;
        int numero = (lba + 150) / 75 - PrimeiroSegundoVirtual() + 2;
        return numero >= 2 && numero <= FaixasDeAudioDoOriginal + 1 ? numero : 0;
    }

    private static int PrimeiroSegundoVirtual()
    {
        TrilhaCd dados = _imagem.Trilhas[0];
        return (dados.LbaArquivo + dados.Setores + 150 + 74) / 75;
    }

    public static void Tocar(int lba)
    {
        // T13.2: imagem sem as faixas de música (um .bin só de dados): o CD "toca" em silêncio, sem sair
        // do lugar. O estado de tocando importa: o jogo espera o bit de Play no Getstat (FUN_80067670).
        if (SemFaixa(lba)) { _lbaAtual = lba; _quadroNoSetor = 0; _tocando = true; _pausado = false; return; }
        TrilhaCd trilha = ObterTrilha(lba);
        if (trilha.Numero == 1)
            throw new ArgumentOutOfRangeException(nameof(lba), "A posição selecionada pertence à trilha de dados.");

        _lbaAtual = lba;
        _quadroNoSetor = 0;
        _tocando = true;
        _pausado = false;
    }

    public static void Retomar()
    {
        if (SemFaixa(_lbaAtual)) { _tocando = true; _pausado = false; return; }
        TrilhaCd trilha = ObterTrilha(_lbaAtual);
        if (trilha.Numero == 1)
            throw new InvalidOperationException("A posição selecionada pertence à trilha de dados.");
        _tocando = true;
        _pausado = false;
    }

    public static void Pausar()
    {
        if (_tocando)
        {
            _tocando = false;
            _pausado = true;
        }
    }

    public static void Parar()
    {
        _tocando = false;
        _pausado = false;
    }

    public static void DefinirMudo(bool mudo) => _mudo = mudo;

    public static void LerAmostras(short[] destino, int quadros)
    {
        ArgumentNullException.ThrowIfNull(destino);
        if (quadros < 0 || quadros > destino.Length / 2)
            throw new ArgumentOutOfRangeException(nameof(quadros));

        if (!_tocando || SemFaixa(_lbaAtual))
        {
            Array.Clear(destino, 0, quadros * 2);
            return;
        }

        int quadrosRestantes = quadros;
        int quadroDestino = 0;
        while (quadrosRestantes > 0 && _tocando)
        {
            TrilhaCd trilha = ObterTrilha(_lbaAtual);
            if (trilha.Numero == 1)
                throw new InvalidOperationException($"A música CD-DA alcançou a trilha de dados no LBA {_lbaAtual}.");
            if (_lbaAtual >= trilha.LbaArquivo + trilha.Setores)
            {
                AvancarTrilha(trilha);
                continue;
            }

            int quantidadeQuadros = Math.Min(quadrosRestantes, QuadrosPorSetor - _quadroNoSetor);
            byte[] bytes = new byte[quantidadeQuadros * BytesPorQuadro];
            int setorNaTrilha = _lbaAtual - trilha.LbaArquivo;
            if (setorNaTrilha >= trilha.PregapVirtual)
            {
                // Fora do pregap virtual: lê do arquivo. Dentro dele (não existe no arquivo) fica silêncio.
                AbrirTrilha(trilha);
                long deslocamento = (long)(setorNaTrilha - trilha.PregapVirtual + trilha.SetorNoArquivo) * BytesSetor
                    + (long)_quadroNoSetor * BytesPorQuadro;
                _stream.Position = deslocamento;
                _stream.ReadExactly(bytes);
            }

            Misturar(bytes, destino, quadroDestino, quantidadeQuadros);
            quadrosRestantes -= quantidadeQuadros;
            quadroDestino += quantidadeQuadros;
            _quadroNoSetor += quantidadeQuadros;
            if (_quadroNoSetor == QuadrosPorSetor)
            {
                _quadroNoSetor = 0;
                _lbaAtual++;
                if (_lbaAtual == trilha.LbaArquivo + trilha.Setores)
                    AvancarTrilha(trilha);
            }
        }

        if (quadrosRestantes > 0)
            Array.Clear(destino, quadroDestino * 2, quadrosRestantes * 2);
    }

    private static bool SemFaixa(int lba)
    {
        if (_imagem == null || _imagem.FaixasDeAudio > 0
            || _imagem.Trilhas.Any(t => lba >= t.LbaArquivo && lba < t.LbaArquivo + t.Setores))
            return false;
        FF1.Runtime.Log.AvisoUmaVez("cd-sem-musica", "A imagem do disco não tem as faixas de música; o jogo segue sem música.");
        return true;
    }

    private static TrilhaCd ObterTrilha(int lba)
    {
        if (_imagem == null)
            throw new InvalidOperationException("Imagem do CD não configurada.");
        return _imagem.Trilhas.LastOrDefault(trilha =>
                   lba >= trilha.LbaArquivo && lba < trilha.LbaArquivo + trilha.Setores)
            ?? throw new ArgumentOutOfRangeException(nameof(lba), $"LBA fora das trilhas do CD: {lba}.");
    }

    private static void AbrirTrilha(TrilhaCd trilha)
    {
        if (_stream != null && _trilhaAberta.Numero == trilha.Numero)
            return;

        _stream?.Dispose();
        _stream = ArquivoImagem.Abrir(trilha.Caminho);
        _trilhaAberta = trilha;
    }

    private static void AvancarTrilha(TrilhaCd trilha)
    {
        if ((PsyQ.ModoCd & 2) != 0)
        {
            _tocando = false;
            _pausado = true;
            return;
        }

        TrilhaCd proxima = _imagem.Trilhas.FirstOrDefault(item => item.Numero == trilha.Numero + 1);
        if (proxima == null || proxima.Numero == 1)
        {
            _tocando = false;
            _pausado = false;
            return;
        }

        _lbaAtual = proxima.LbaArquivo;
        _quadroNoSetor = 0;
    }

    private static void Misturar(byte[] bytes, short[] destino, int quadroDestino, int quadros)
    {
        var volumes = PsyQ.VolumesCd;
        for (int i = 0; i < quadros; i++)
        {
            short esquerdo = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(i * 4, 2));
            short direito = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(i * 4 + 2, 2));
            int saidaEsquerda = ((int)esquerdo * volumes.EsqParaEsq
                + (int)direito * volumes.DirParaEsq) >> 7;
            int saidaDireita = ((int)esquerdo * volumes.EsqParaDir
                + (int)direito * volumes.DirParaDir) >> 7;

            destino[(quadroDestino + i) * 2] = _mudo
                ? (short)0
                : (short)Math.Clamp(saidaEsquerda, short.MinValue, short.MaxValue);
            destino[(quadroDestino + i) * 2 + 1] = _mudo
                ? (short)0
                : (short)Math.Clamp(saidaDireita, short.MinValue, short.MaxValue);
        }
    }
}
