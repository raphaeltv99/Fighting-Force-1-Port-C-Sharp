#nullable enable
// T13.2 — Abrir a imagem do disco do jogador: .cue (vários .bin, padrão Redump, ou um .bin único com várias
// faixas) ou um .bin sozinho (só dados, sem música). O layout de LBA é o do disco: cada FILE começa onde o
// anterior termina, e a trilha começa no INDEX 00 (se houver) ou no INDEX 01.
using System.Globalization;

namespace FF1.Psx.Cd;

public sealed partial class ImagemCd
{
    /// <summary>T13.2: faixas de música (CD-DA) presentes na imagem.</summary>
    public int FaixasDeAudio => Trilhas.Count - 1;

    private ImagemCd(Stream dados, int setoresDados, TrilhaCd[] trilhas)
    {
        _dados = dados;
        _setoresDados = setoresDados;
        Trilhas = Array.AsReadOnly(trilhas);
    }

    /// <summary>Abre a imagem indicada pelo jogador (.cue ou .bin). Formato não suportado: mensagem clara.</summary>
    public static ImagemCd AbrirImagem(string caminho)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(caminho);
        string completo = Path.GetFullPath(caminho);
        if (!File.Exists(completo))
            throw new DiscoNaoSuportadoException($"Arquivo não encontrado: {completo}");
        string extensao = Path.GetExtension(completo).ToLowerInvariant();
        if (extensao == ".iso")
            throw new DiscoNaoSuportadoException(
                "Imagens .iso não guardam os setores completos do PS1 nem as faixas de música. Use a imagem .cue/.bin do disco.");
        if (extensao == ".cue")
            return AbrirCue(completo);
        if (extensao == ".ecm")
        {
            // .img.ecm / .bin.ecm (imagem compactada em ECM): usa o .cue de mesmo nome, se houver.
            string semEcm = completo[..^4];
            string cueEcm = Path.ChangeExtension(semEcm, ".cue");
            return File.Exists(cueEcm) ? AbrirCue(cueEcm) : AbrirBinSozinho(completo);
        }
        if (extensao is ".bin" or ".img")
        {
            string cue = Path.ChangeExtension(completo, ".cue");
            if (File.Exists(cue)) return AbrirCue(cue);
            // Layout da extração da fase 1 (C#FF1/dados): DISC01.bin + DISC.cue + audio/TRACKnn.raw.
            // O DISC.cue cita os .cd cifrados da Collection; as músicas decifradas ficam em audio/.
            string pasta = Path.GetDirectoryName(completo)!;
            if (File.Exists(Path.Combine(pasta, "DISC.cue")) && File.Exists(Path.Combine(pasta, "audio", "TRACK02.raw")))
                return new ImagemCd(completo);
            return AbrirBinSozinho(completo);
        }
        throw new DiscoNaoSuportadoException($"Formato não suportado: {extensao}. Use o arquivo .cue (ou .bin) do disco.");
    }

    private static ImagemCd AbrirBinSozinho(string bin)
    {
        long tamanho = ArquivoImagem.Tamanho(bin);
        if (tamanho == 0 || tamanho % BytesSetor != 0)
            throw new DiscoNaoSuportadoException("O .bin não tem setores de 2352 bytes (não é uma imagem bruta de CD).");
        int setores = checked((int)(tamanho / BytesSetor));
        Stream dados = ArquivoImagem.Abrir(bin);
        return new ImagemCd(dados, setores, new[] { new TrilhaCd(1, bin, 0, 0, setores) });
    }

    /// <summary>Pregap padrão de uma faixa de áudio: 2 s (150 setores).</summary>
    private const int SetoresPregapPadrao = 150;

    private sealed class TrilhaCue(int numero, string tipo)
    {
        public int Numero { get; } = numero;
        public string Tipo { get; } = tipo;
        public int Indice00 { get; set; } = -1;
        public int Indice01 { get; set; } = -1;
        public int Inicio => Indice00 >= 0 ? Indice00 : Indice01;
    }

    private static ImagemCd AbrirCue(string cue)
    {
        string pasta = Path.GetDirectoryName(cue)!;
        var arquivos = new List<(string Caminho, List<TrilhaCue> Trilhas)>();
        foreach (string linhaBruta in File.ReadLines(cue))
        {
            string linha = linhaBruta.Trim();
            if (linha.Length == 0 || linha.StartsWith("REM", StringComparison.OrdinalIgnoreCase)) continue;
            string[] p = linha.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string comando = p[0].ToUpperInvariant();
            if (comando == "FILE")
            {
                int abre = linha.IndexOf('"'), fecha = linha.LastIndexOf('"');
                string nome = abre >= 0 && fecha > abre ? linha[(abre + 1)..fecha] : (p.Length > 1 ? p[1] : "");
                string caminhoArquivo = Path.Combine(pasta, nome);
                // Imagem compactada em ECM: o .cue cita "x.img", mas na pasta está "x.img.ecm".
                if (!File.Exists(caminhoArquivo) && File.Exists(caminhoArquivo + ".ecm"))
                    caminhoArquivo += ".ecm";
                if (!File.Exists(caminhoArquivo))
                    throw new DiscoNaoSuportadoException($"O .cue cita um arquivo que não está na pasta: {nome}");
                arquivos.Add((caminhoArquivo, new List<TrilhaCue>()));
            }
            else if (comando == "TRACK")
            {
                if (arquivos.Count == 0 || p.Length < 3
                    || !int.TryParse(p[1], NumberStyles.None, CultureInfo.InvariantCulture, out int numero))
                    throw new DiscoNaoSuportadoException($"Linha TRACK inválida no .cue: {linha}");
                arquivos[^1].Trilhas.Add(new TrilhaCue(numero, p[2].ToUpperInvariant()));
            }
            else if (comando == "INDEX")
            {
                if (arquivos.Count == 0 || arquivos[^1].Trilhas.Count == 0 || p.Length < 3)
                    throw new DiscoNaoSuportadoException($"Linha INDEX inválida no .cue: {linha}");
                TrilhaCue t = arquivos[^1].Trilhas[^1];
                int setor = TempoParaSetores(p[2]);
                // "INDEX 01" ou "INDEX 1" (alguns programas de cópia não escrevem o zero).
                if (!int.TryParse(p[1], NumberStyles.None, CultureInfo.InvariantCulture, out int numeroIndice))
                    throw new DiscoNaoSuportadoException($"Linha INDEX inválida no .cue: {linha}");
                if (numeroIndice == 0) t.Indice00 = setor;
                else if (numeroIndice == 1) t.Indice01 = setor;
            }
            else if (comando is "PREGAP" or "POSTGAP")
                throw new DiscoNaoSuportadoException(
                    $"O .cue usa {comando}, que não é suportado. Use a imagem no formato Redump (INDEX 00/01).");
        }

        var trilhas = new List<TrilhaCd>();
        int lbaArquivo = 0;
        int deslocamentoVirtual = 0;
        Stream? dados = null;
        int setoresDados = 0;
        try
        {
            foreach (var (caminhoArquivo, trilhasArquivo) in arquivos)
            {
                long tamanho = ArquivoImagem.Tamanho(caminhoArquivo);
                if (tamanho % BytesSetor != 0)
                    throw new DiscoNaoSuportadoException($"{Path.GetFileName(caminhoArquivo)} não tem setores completos de 2352 bytes.");
                int setoresArquivo = checked((int)(tamanho / BytesSetor));
                for (int i = 0; i < trilhasArquivo.Count; i++)
                {
                    TrilhaCue t = trilhasArquivo[i];
                    if (t.Indice01 < 0)
                        throw new DiscoNaoSuportadoException($"A faixa {t.Numero} não tem INDEX 01.");
                    if (t.Numero != trilhas.Count + 1)
                        throw new DiscoNaoSuportadoException(
                            $"Faixas fora de ordem no .cue (esperada {trilhas.Count + 1}, encontrada {t.Numero}).");
                    int inicio = t.Inicio;
                    int fim = i + 1 < trilhasArquivo.Count ? trilhasArquivo[i + 1].Inicio : setoresArquivo;
                    if (inicio < 0 || inicio > fim || fim > setoresArquivo || t.Indice01 < inicio)
                        throw new DiscoNaoSuportadoException($"Tempos da faixa {t.Numero} fora do arquivo.");
                    if (t.Numero == 1)
                    {
                        if (t.Tipo != "MODE2/2352" || inicio != 0 || t.Indice01 != 0)
                            throw new DiscoNaoSuportadoException("A faixa 1 tem de ser MODE2/2352 no início do arquivo (disco de PS1).");
                        dados = ArquivoImagem.Abrir(caminhoArquivo);
                        setoresDados = fim;
                    }
                    else if (t.Tipo != "AUDIO")
                        throw new DiscoNaoSuportadoException($"A faixa {t.Numero} deveria ser de áudio ({t.Tipo}).");
                    // Faixa de áudio sem INDEX 00: o disco original tem 2 s de pregap antes de cada faixa de áudio
                    // (o rip verificado em C#FF1/dados/DISC.cue traz INDEX 00 00:00:00 / INDEX 01 00:02:00 em todas).
                    // O jogo toca do minuto:segundo do GetTD (setor 0, referencia/GAME/800727B8_CdGetToc2.c), que cai
                    // nesse pregap; sem ele, cai no fim da faixa anterior e a pausa automática (modo 7) corta a
                    // música. Esses 150 setores viram silêncio virtual e as faixas seguintes andam junto.
                    int pregap = t.Numero > 1 && t.Indice00 < 0 ? SetoresPregapPadrao : 0;
                    trilhas.Add(new TrilhaCd(t.Numero, caminhoArquivo, lbaArquivo + deslocamentoVirtual + inicio,
                        lbaArquivo + deslocamentoVirtual + pregap + t.Indice01, fim - inicio + pregap, inicio, pregap));
                    deslocamentoVirtual = checked(deslocamentoVirtual + pregap);
                }
                lbaArquivo = checked(lbaArquivo + setoresArquivo);
            }
            if (dados == null)
                throw new DiscoNaoSuportadoException("O .cue não tem a faixa 1 (dados).");
            return new ImagemCd(dados, setoresDados, trilhas.ToArray());
        }
        catch
        {
            dados?.Dispose();
            throw;
        }
    }

    private static int TempoParaSetores(string tempo)
    {
        string[] partes = tempo.Split(':');
        if (partes.Length != 3
            || !int.TryParse(partes[0], NumberStyles.None, CultureInfo.InvariantCulture, out int m)
            || !int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out int s)
            || !int.TryParse(partes[2], NumberStyles.None, CultureInfo.InvariantCulture, out int f)
            || (uint)s >= 60 || (uint)f >= 75)
            throw new DiscoNaoSuportadoException($"Tempo inválido no .cue: {tempo}");
        return checked((m * 60 + s) * 75 + f);
    }
}
