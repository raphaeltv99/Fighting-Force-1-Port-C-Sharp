using FF1.Runtime;
using System.Text;

namespace FF1.Psx;

public static partial class PsyQ
{
    private sealed class BuscaArquivos
    {
        public uint Inicio;
        public string[] Caminhos = Array.Empty<string>();
        public int Indice;
    }

    private static readonly Dictionary<int, FileStream> ArquivosAbertos = new();
    private static readonly Dictionary<int, (string Dispositivo, string Arquivo, string Caminho)> NomesAbertos = new();
    private static readonly HashSet<int> DescritoresEscritos = new();
    private static readonly Dictionary<uint, BuscaArquivos> BuscasArquivos = new();
    private static string _pastaCartoes;

    public static void ConfigurarPastaCartoes(string pasta) =>
        _pastaCartoes = string.IsNullOrWhiteSpace(pasta) ? null : Path.GetFullPath(pasta);

    /// <summary>Fase 18 (camada de PC, fora do jogo): chamado no close de um arquivo do cartão que recebeu write,
    /// com (dispositivo, nome, caminho no disco). O online usa para mandar o save gravado à campanha.</summary>
    public static Action<string, string, string> AoGravarArquivoCartao { get; set; }

    [Ps1(0x8006CEA0)]
    public static int open(uint nome, int modo)
    {
        SepararDispositivo(Mem.LerTexto(nome), false, false, out string dispositivo, out string arquivo);
        bool criar = (modo & 0x200) != 0;
        bool leitura = (modo & 1) != 0;
        bool escrita = (modo & 2) != 0;
        // FUN_8006b22c cria o save com open(nome, (blocos << 16) | 0x200), só com FCREAT, fecha e reabre com 2.
        if (!leitura && !escrita && !criar)
            throw new ArgumentOutOfRangeException(nameof(modo), "open requer leitura, escrita ou criação.");

        int blocos = modo >> 16;
        if (criar && blocos < 0)
            throw new ArgumentOutOfRangeException(nameof(modo), "Quantidade de blocos inválida.");

        FileAccess acesso = leitura && escrita ? FileAccess.ReadWrite
            : leitura ? FileAccess.Read : FileAccess.Write;   // só criação: grava o arquivo vazio do tamanho pedido
        string caminho = CaminhoArquivo(dispositivo, arquivo);
        if (criar)
            Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);

        int descritor = -1;
        FileStream stream = null;
        try
        {
            stream = new FileStream(caminho, criar ? FileMode.Create : FileMode.Open, acesso, FileShare.None);
            if (criar)
                stream.SetLength((long)blocos * 8192);

            descritor = ProximoDescritor();
            ArquivosAbertos.Add(descritor, stream);
            NomesAbertos[descritor] = (dispositivo, arquivo, caminho);
            stream = null;
        }
        catch (FileNotFoundException)
        {
        }
        catch (DirectoryNotFoundException)
        {
        }
        finally
        {
            if (stream != null)
                stream.Dispose();
        }

        DispararEvento(0xF4000001, 0x0004);
        Log.Info($"open dispositivo={dispositivo} nome={arquivo} modo=0x{modo:X8} fd={descritor}");
        return descritor;
    }

    [Ps1(0x8006CEB0)]
    public static int read(int fd, uint buf, int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n));
        FileStream stream = ObterArquivo(fd);
        if (!stream.CanRead)
            throw new InvalidOperationException($"Descritor {fd} não permite leitura.");

        byte[] dados = new byte[n];
        int lidos = 0;
        while (lidos < n)
        {
            int quantidade = stream.Read(dados, lidos, n - lidos);
            if (quantidade == 0)
                throw new EndOfStreamException($"Fim do arquivo antes de ler {n} bytes.");
            lidos += quantidade;
        }

        for (int i = 0; i < n; i++)
            Mem.W8(unchecked(buf + (uint)i), dados[i]);

        DispararEvento(0xF4000001, 0x0004);
        Log.Info($"read fd={fd} bytes={n} destino=0x{buf:X8}");
        return n;
    }

    [Ps1(0x8006CEC0)]
    public static int write(int fd, uint buf, int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n));
        FileStream stream = ObterArquivo(fd);
        if (!stream.CanWrite)
            throw new InvalidOperationException($"Descritor {fd} não permite escrita.");

        byte[] dados = new byte[n];
        for (int i = 0; i < n; i++)
            dados[i] = Mem.U8(unchecked(buf + (uint)i));
        stream.Write(dados, 0, dados.Length);
        DescritoresEscritos.Add(fd);

        DispararEvento(0xF4000001, 0x0004);
        Log.Info($"write fd={fd} bytes={n} origem=0x{buf:X8}");
        return n;
    }

    [Ps1(0x8006CED0)]
    public static int close(int fd)
    {
        FileStream stream = ObterArquivo(fd);
        stream.Dispose();
        ArquivosAbertos.Remove(fd);
        NomesAbertos.Remove(fd, out var nome);
        Log.Info($"close fd={fd}");
        if (DescritoresEscritos.Remove(fd))
            AoGravarArquivoCartao?.Invoke(nome.Dispositivo, nome.Arquivo, nome.Caminho);
        return fd;
    }

    [Ps1(0x8006CEE0)]
    public static int format(uint dispositivo)
    {
        SepararDispositivo(Mem.LerTexto(dispositivo), true, false, out string nomeDispositivo, out _);
        string pasta = PastaCartao(nomeDispositivo);
        int removidos = 0;
        if (Directory.Exists(pasta))
        {
            foreach (string caminho in Directory.GetFiles(pasta))
            {
                File.Delete(caminho);
                removidos++;
            }
        }

        Log.Info($"format dispositivo={nomeDispositivo} arquivos={removidos}");
        return 1;
    }

    [Ps1(0x8006CEF0)]
    public static uint firstfile2(uint padrao, uint dir)
    {
        SepararDispositivo(Mem.LerTexto(padrao), false, true, out string dispositivo, out string filtro);
        foreach (uint endereco in BuscasArquivos
                     .Where(par => par.Value.Inicio == dir)
                     .Select(par => par.Key)
                     .ToArray())
            BuscasArquivos.Remove(endereco);

        string pasta = PastaCartao(dispositivo);
        string[] caminhos = Directory.Exists(pasta)
            ? Directory.GetFiles(pasta, filtro)
            : Array.Empty<string>();
        if (caminhos.Length == 0)
        {
            Log.Info($"firstfile2 padrao={Mem.LerTexto(padrao)} dir=0x{dir:X8} resultado=0");
            return 0;
        }

        PreencherDirEntry(dir, caminhos[0]);
        if (caminhos.Length > 1)
            BuscasArquivos[unchecked(dir + 0x28)] = new BuscaArquivos
            {
                Inicio = dir,
                Caminhos = caminhos,
                Indice = 1
            };

        Log.Info($"firstfile2 padrao={Mem.LerTexto(padrao)} dir=0x{dir:X8} arquivos={caminhos.Length}");
        return dir;
    }

    [Ps1(0x8006CF00)]
    public static uint nextfile(uint dir)
    {
        if (!BuscasArquivos.Remove(dir, out BuscaArquivos busca))
        {
            Log.Info($"nextfile dir=0x{dir:X8} resultado=0");
            return 0;
        }

        PreencherDirEntry(dir, busca.Caminhos[busca.Indice]);
        int proximoIndice = busca.Indice + 1;
        if (proximoIndice < busca.Caminhos.Length)
            BuscasArquivos[unchecked(dir + 0x28)] = new BuscaArquivos
            {
                Inicio = busca.Inicio,
                Caminhos = busca.Caminhos,
                Indice = proximoIndice
            };

        Log.Info($"nextfile dir=0x{dir:X8} resultado=0x{dir:X8}");
        return dir;
    }

    [Ps1(0x8006CF10)]
    public static int erase(uint nome)
    {
        SepararDispositivo(Mem.LerTexto(nome), false, false, out string dispositivo, out string arquivo);
        string caminho = CaminhoArquivo(dispositivo, arquivo);
        int resultado = File.Exists(caminho) ? 1 : 0;
        if (resultado != 0)
            File.Delete(caminho);
        Log.Info($"erase dispositivo={dispositivo} nome={arquivo} resultado={resultado}");
        return resultado;
    }

    [Ps1(0x8006CE30)]
    public static int _bu_init() => 1;

    [Ps1(0x8006DE48)]
    public static int InitCARD(int x) => 1;

    [Ps1(0x8006DE9C)]
    public static int StartCARD() => 1;

    [Ps1(0x8006DED4)]
    public static int StopCARD() => 1;

    [Ps1(0x8006DDD0)]
    public static int _card_info(int canal)
    {
        DispararEvento(0xF4000001, EspecificacaoCartao(canal));
        return 1;
    }

    [Ps1(0x8006DDE0)]
    public static int _card_load(int canal)
    {
        DispararEvento(0xF4000001, EspecificacaoCartao(canal));
        return 1;
    }

    [Ps1(0x8006DDF0)]
    public static int _card_clear(int canal)
    {
        DispararEvento(0xF4000001, EspecificacaoCartao(canal));
        return 1;
    }

    private static int ProximoDescritor()
    {
        int descritor = 0;
        while (ArquivosAbertos.ContainsKey(descritor))
            descritor++;
        return descritor;
    }

    private static FileStream ObterArquivo(int fd) =>
        ArquivosAbertos.TryGetValue(fd, out FileStream stream)
            ? stream
            : throw new ArgumentOutOfRangeException(nameof(fd), fd, "Descritor de arquivo inválido.");

    private static void PreencherDirEntry(uint dir, string caminho)
    {
        for (int i = 0; i < 0x28; i++)
            Mem.W8(unchecked(dir + (uint)i), 0);

        byte[] nome = Encoding.ASCII.GetBytes(Path.GetFileName(caminho));
        for (int i = 0; i < Math.Min(20, nome.Length); i++)
            Mem.W8(unchecked(dir + (uint)i), nome[i]);

        int tamanho = checked((int)new FileInfo(caminho).Length);
        Mem.W32(unchecked(dir + 0x14), 0x50);
        Mem.W32(unchecked(dir + 0x18), unchecked((uint)tamanho));
    }

    private static string CaminhoArquivo(string dispositivo, string arquivo) =>
        Path.Combine(PastaCartao(dispositivo), arquivo);

    private static string PastaCartao(string dispositivo) =>
        Path.Combine(_pastaCartoes ?? Path.Combine(AppContext.BaseDirectory, "saves"), dispositivo);

    private static int EspecificacaoCartao(int canal) => canal switch
    {
        0x00 => 0x0004,
        0x10 => 0x8000,
        _ => throw new ArgumentOutOfRangeException(nameof(canal), canal, "Canal de cartão inválido.")
    };

    private static void SepararDispositivo(string caminho, bool permitirVazio, bool permitirCuringas,
                                           out string dispositivo, out string componente)
    {
        int separador = caminho.IndexOf(':');
        if (separador <= 0)
            throw new ArgumentException($"Caminho de cartão inválido: {caminho}");

        dispositivo = caminho.Substring(0, separador).ToLowerInvariant();
        if (dispositivo != "bu00" && dispositivo != "bu10")
            throw new ArgumentException($"Dispositivo de cartão inválido: {dispositivo}");

        componente = caminho.Substring(separador + 1);
        if ((!permitirVazio && componente.Length == 0)
            || componente.IndexOfAny(new[] { '/', '\\', ':' }) >= 0
            || (!permitirCuringas && componente.IndexOfAny(new[] { '*', '?' }) >= 0)
            || componente == "." || componente == "..")
            throw new ArgumentException($"Nome ou padrão de cartão inválido: {componente}");
    }
}
