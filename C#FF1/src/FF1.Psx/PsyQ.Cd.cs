using System.Text;
using FF1.Psx.Cd;

namespace FF1.Psx;

public static partial class PsyQ
{
    private static ImagemCd _imagemCd;
    private static Iso9660 _iso9660;
    private static byte _modoCd;
    private static int _nivelDebugCd;
    private static int _posicaoCdDados;

    public static (byte EsqParaEsq, byte EsqParaDir, byte DirParaDir, byte DirParaEsq) VolumesCd { get; private set; }
    public static int PosicaoCd => MusicaCd.PosicaoLba;
    public static bool CdAudioTocando => MusicaCd.Tocando;
    public static bool CdAudioPausado => MusicaCd.Pausado;
    public static bool CdAudioMudo => MusicaCd.Mudo;
    public static byte ModoCd => _modoCd;

    public static void ConfigurarCd(ImagemCd imagem)
    {
        ArgumentNullException.ThrowIfNull(imagem);
        _imagemCd = imagem;
        _iso9660 = new Iso9660(imagem);
        MusicaCd.Configurar(imagem);
        _modoCd = 0;
        _posicaoCdDados = 0;
    }

    [Ps1(0x800729DC)]
    public static int CdInit()
    {
        _ = ObterImagem();
        _ = ObterIso();
        _posicaoCdDados = 0;
        MusicaCd.DefinirPosicao(0);
        MusicaCd.Parar();
        MusicaCd.DefinirMudo(false);
        _modoCd = 0;
        Log.Info("CdInit: unidade de CD inicializada.");
        return 1;
    }

    [Ps1(0x80072CB0)]
    public static int CdControl(byte comando, uint parametro, uint resultado)
    {
        bool sucesso = true;
        switch (comando)
        {
            case 0x01:
                break;
            case 0x02:
                _posicaoCdDados = LerLbaLoc(parametro);
                break;
            case 0x03:
                if (parametro != 0)
                    MusicaCd.Tocar(LerLbaLoc(parametro));
                else if (MusicaCd.Pausado)
                    MusicaCd.Retomar();
                else
                    MusicaCd.Tocar(MusicaCd.PosicaoLba);
                RegistrarComandoMusica(comando, parametro);
                break;
            case 0x06:
            case 0x1B:
                break;
            case 0x08:
                MusicaCd.Parar();
                RegistrarComandoMusica(comando, parametro);
                break;
            case 0x09:
                MusicaCd.Pausar();
                RegistrarComandoMusica(comando, parametro);
                break;
            case 0x0B:
                MusicaCd.DefinirMudo(true);
                break;
            case 0x0C:
                MusicaCd.DefinirMudo(false);
                break;
            case 0x0E:
                _modoCd = parametro == 0 ? (byte)0 : Mem.U8(parametro);
                break;
            case 0x11:
                EscreverLocalizacaoAtual(parametro, resultado);
                break;
            case 0x13:
                EscreverByteSeValido(resultado, 0, StatusCd());
                EscreverByteSeValido(resultado, 1, ImagemCd.ParaBcd(1));
                EscreverByteSeValido(resultado, 2, ImagemCd.ParaBcd(UltimaFaixa()));
                break;
            case 0x14:
                EscreverPosicaoTrilha(parametro, resultado);
                break;
            case 0x15:
            case 0x16:
                break;
            default:
                Log.Aviso($"CdControl: comando não suportado 0x{comando:X2}.");
                sucesso = false;
                break;
        }

        if (comando != 0x11)
            EscreverByteSeValido(resultado, 0, StatusCd());
        return sucesso ? 1 : 0;
    }

    [Ps1(0x80072F14)]
    public static bool CdControlB(byte comando, uint parametro, uint resultado) =>
        CdControl(comando, parametro, resultado) != 0;

    [Ps1(0x80072C40)]
    public static int CdSync(int modo, uint resultado)
    {
        EscreverByteSeValido(resultado, 0, StatusCd());
        return 2;
    }

    [Ps1(0x80072794)]
    public static int CdGetToc(uint localizacao)
    {
        IReadOnlyList<TrilhaCd> trilhas = ObterImagem().Trilhas;
        // loc[0]: o original faz GetTN e depois GetTD(0) no MESMO buffer de resposta, então o que
        // fica em loc[0] é a posição do FIM do disco (lead-out), em minuto/segundo, setor 0.
        var (minFim, segFim, _) = ImagemCd.LbaParaMsf(FimDoDisco());
        Mem.W8(localizacao, ImagemCd.ParaBcd(minFim));
        Mem.W8(unchecked(localizacao + 1), ImagemCd.ParaBcd(segFim));
        Mem.W8(unchecked(localizacao + 2), 0);

        // Igual ao CdGetToc2 original (referencia/GAME/800727B8_CdGetToc2.c): o comando GetTD do CD
        // devolve só minuto e segundo; o original grava o setor como 0 e não mexe no 4º byte.
        foreach (TrilhaCd trilha in trilhas)
        {
            uint entrada = unchecked(localizacao + (uint)(trilha.Numero * 4));
            var (minuto, segundo, _) = ImagemCd.LbaParaMsf(trilha.LbaInicio);
            Mem.W8(entrada, ImagemCd.ParaBcd(minuto));
            Mem.W8(unchecked(entrada + 1), ImagemCd.ParaBcd(segundo));
            Mem.W8(unchecked(entrada + 2), 0);
        }

        // T13.2: imagem sem música: as faixas 2..27 do original entram no sumário como faixas virtuais
        // (silenciosas), para o jogo pedir e conferir cada música como no disco de verdade.
        if (MusicaCd.SemMusica)
        {
            for (int numero = 2; numero <= MusicaCd.FaixasDeAudioDoOriginal + 1; numero++)
            {
                uint entrada = unchecked(localizacao + (uint)(numero * 4));
                var (minuto, segundo, _) = ImagemCd.LbaParaMsf(MusicaCd.LbaFaixaVirtual(numero));
                Mem.W8(entrada, ImagemCd.ParaBcd(minuto));
                Mem.W8(unchecked(entrada + 1), ImagemCd.ParaBcd(segundo));
                Mem.W8(unchecked(entrada + 2), 0);
            }
            return MusicaCd.FaixasDeAudioDoOriginal + 1;
        }

        return trilhas.Count;
    }

    private static int FimDoDisco()
    {
        if (MusicaCd.SemMusica)
            return MusicaCd.LbaFaixaVirtual(MusicaCd.FaixasDeAudioDoOriginal + 1) + 75;
        TrilhaCd ultima = ObterImagem().Trilhas[^1];
        return ultima.LbaArquivo + ultima.Setores;
    }

    private static int UltimaFaixa() =>
        MusicaCd.SemMusica ? MusicaCd.FaixasDeAudioDoOriginal + 1 : ObterImagem().Trilhas.Count;

    [Ps1(0x80073058)]
    public static int CdMix(uint atv)
    {
        VolumesCd = (
            Mem.U8(atv),
            Mem.U8(unchecked(atv + 1)),
            Mem.U8(unchecked(atv + 2)),
            Mem.U8(unchecked(atv + 3)));
        return 1;
    }

    [Ps1(0x80075834)]
    public static bool CdRead(int setores, uint buffer, int modo)
    {
        if (setores < 0)
            throw new ArgumentOutOfRangeException(nameof(setores));

        ImagemCd imagem = ObterImagem();
        int bytesPorSetor = (modo & 0x20) != 0 ? 2340 : 2048;
        for (int setor = 0; setor < setores; setor++)
        {
            int lba = checked(_posicaoCdDados + setor);
            byte[] dados = (modo & 0x20) != 0
                ? imagem.LerSetorBruto(lba).AsSpan(12, bytesPorSetor).ToArray()
                : imagem.LerSetor(lba);
            for (int i = 0; i < dados.Length; i++)
                Mem.W8(unchecked(buffer + (uint)(setor * bytesPorSetor + i)), dados[i]);
        }
        _posicaoCdDados = checked(_posicaoCdDados + setores);
        return true;
    }

    [Ps1(0x8007593C)]
    public static int CdReadSync(int modo, uint resultado)
    {
        EscreverByteSeValido(resultado, 0, StatusCd());
        return 0;
    }

    [Ps1(0x80074988)]
    public static uint CdSearchFile(uint arquivo, uint nome)
    {
        string caminho = Mem.LerTexto(nome).ToUpperInvariant();
        if (ObterIso().Arquivos.TryGetValue(caminho, out (int Lba, int Tamanho) entrada))
        {
            if (arquivo == 0)
                throw new ArgumentOutOfRangeException(nameof(arquivo));

            EscreverLoc(arquivo, entrada.Lba, 1);
            Mem.W32(unchecked(arquivo + 4), (uint)entrada.Tamanho);
            string nomeArquivo = caminho[(caminho.LastIndexOf('\\') + 1)..];
            byte[] nomeBytes = Encoding.ASCII.GetBytes(nomeArquivo);
            for (int i = 0; i < 16; i++)
                Mem.W8(unchecked(arquivo + 8 + (uint)i), i < nomeBytes.Length ? nomeBytes[i] : 0u);

            Log.Info($"CdSearchFile nome={caminho} lba={entrada.Lba} tamanho={entrada.Tamanho}");
            return arquivo;
        }

        Log.Info($"CdSearchFile nome={caminho} resultado=não encontrado");
        Log.Aviso($"CdSearchFile: arquivo não encontrado: {caminho}");
        return 0;
    }

    [Ps1(0x80072BC0)]
    public static int CdSetDebug(int nivel)
    {
        int anterior = _nivelDebugCd;
        _nivelDebugCd = nivel;
        return anterior;
    }

    private static ImagemCd ObterImagem() =>
        _imagemCd ?? throw new InvalidOperationException("Imagem do CD não configurada.");

    private static Iso9660 ObterIso() =>
        _iso9660 ?? throw new InvalidOperationException("Índice ISO9660 não configurado.");

    private static int LerLbaLoc(uint endereco)
    {
        if (endereco == 0)
            throw new ArgumentOutOfRangeException(nameof(endereco));

        int minuto = ImagemCd.DeBcd(Mem.U8(endereco));
        int segundo = ImagemCd.DeBcd(Mem.U8(unchecked(endereco + 1)));
        int setor = ImagemCd.DeBcd(Mem.U8(unchecked(endereco + 2)));
        _ = ImagemCd.DeBcd(Mem.U8(unchecked(endereco + 3)));
        return ImagemCd.MsfParaLba(minuto, segundo, setor);
    }

    private static void EscreverPosicaoTrilha(uint parametro, uint resultado)
    {
        if (parametro == 0)
            throw new ArgumentOutOfRangeException(nameof(parametro));
        int numeroTrilha = ImagemCd.DeBcd(Mem.U8(parametro));
        int lbaTrilha;
        if (numeroTrilha == 0)
            lbaTrilha = FimDoDisco();   // GetTD(0) = fim do disco (lead-out), como usa o CdGetToc2 original
        else if (MusicaCd.SemMusica && numeroTrilha >= 2 && numeroTrilha <= UltimaFaixa())
            lbaTrilha = MusicaCd.LbaFaixaVirtual(numeroTrilha);
        else
            lbaTrilha = (ObterImagem().Trilhas.FirstOrDefault(item => item.Numero == numeroTrilha)
                ?? throw new ArgumentOutOfRangeException(nameof(parametro), $"Trilha inexistente: {numeroTrilha}.")).LbaInicio;
        var (minuto, segundo, quadro) = ImagemCd.LbaParaMsf(lbaTrilha);
        EscreverByteSeValido(resultado, 0, StatusCd());
        EscreverByteSeValido(resultado, 1, ImagemCd.ParaBcd(minuto));
        EscreverByteSeValido(resultado, 2, ImagemCd.ParaBcd(segundo));
        EscreverByteSeValido(resultado, 3, ImagemCd.ParaBcd(quadro));
    }

    private static void EscreverLocalizacaoAtual(uint parametro, uint resultado)
    {
        int lba = MusicaCd.PosicaoLba;
        if (MusicaCd.SemMusica && !ObterImagem().Trilhas.Any(item => lba >= item.LbaArquivo && lba < item.LbaArquivo + item.Setores))
        {
            // T13.2: imagem sem música, tocando em silêncio: a faixa virtual onde o CD parou (0 se o
            // jogo pediu uma posição fora do sumário). A posição não anda, então o relativo é 0.
            int numero = MusicaCd.FaixaVirtual(lba);
            var (m, s, f) = ImagemCd.LbaParaMsf(Math.Max(lba, 0));
            int relativo = numero == 0 ? 0 : lba - MusicaCd.LbaFaixaVirtual(numero);
            byte[] silencio =
            {
                ImagemCd.ParaBcd(numero), ImagemCd.ParaBcd(1),
                ImagemCd.ParaBcd(relativo / 4500), ImagemCd.ParaBcd(relativo / 75 % 60), ImagemCd.ParaBcd(relativo % 75),
                ImagemCd.ParaBcd(m), ImagemCd.ParaBcd(s), ImagemCd.ParaBcd(f)
            };
            for (int i = 0; i < silencio.Length; i++)
                Mem.W8(unchecked(resultado + (uint)i), silencio[i]);
            return;
        }
        TrilhaCd trilha = ObterImagem().Trilhas
            .LastOrDefault(item => lba >= item.LbaArquivo && lba < item.LbaArquivo + item.Setores)
            ?? throw new InvalidOperationException($"A posição atual não pertence a uma trilha: LBA {lba}.");
        bool noPregap = lba < trilha.LbaInicio;
        int quadrosRelativos = noPregap ? trilha.LbaInicio - lba : lba - trilha.LbaInicio;
        int relMinuto = quadrosRelativos / 4500;
        int relSegundo = quadrosRelativos / 75 % 60;
        int relQuadro = quadrosRelativos % 75;
        var (absMinuto, absSegundo, absQuadro) = ImagemCd.LbaParaMsf(lba);
        byte[] resposta =
        {
            ImagemCd.ParaBcd(trilha.Numero),
            ImagemCd.ParaBcd(noPregap ? 0 : 1),
            ImagemCd.ParaBcd(relMinuto),
            ImagemCd.ParaBcd(relSegundo),
            ImagemCd.ParaBcd(relQuadro),
            ImagemCd.ParaBcd(absMinuto),
            ImagemCd.ParaBcd(absSegundo),
            ImagemCd.ParaBcd(absQuadro)
        };
        for (int i = 0; i < resposta.Length; i++)
            Mem.W8(unchecked(resultado + (uint)i), resposta[i]);
    }

    private static void EscreverLoc(uint endereco, int lba, int numeroTrilha)
    {
        var (minuto, segundo, quadro) = ImagemCd.LbaParaMsf(lba);
        Mem.W8(endereco, ImagemCd.ParaBcd(minuto));
        Mem.W8(unchecked(endereco + 1), ImagemCd.ParaBcd(segundo));
        Mem.W8(unchecked(endereco + 2), ImagemCd.ParaBcd(quadro));
        Mem.W8(unchecked(endereco + 3), ImagemCd.ParaBcd(numeroTrilha));
    }

    private static byte StatusCd() => (byte)(0x02 | (MusicaCd.Tocando ? 0x80 : 0));

    private static void EscreverByteSeValido(uint endereco, int deslocamento, byte valor)
    {
        if (endereco != 0)
            Mem.W8(unchecked(endereco + (uint)deslocamento), valor);
    }

    private static void RegistrarComandoMusica(byte comando, uint parametro) =>
        Log.Info($"CdControl comando de música=0x{comando:X2} parametro=0x{parametro:X8}");
}
