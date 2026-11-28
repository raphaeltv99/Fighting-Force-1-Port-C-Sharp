// Fase 18 — Campanhas: o código da sala é a chave, e os saves ficam no servidor.
//
// Tudo em arquivos numa pasta (Servidor__PastaDados; no contêiner, /data num volume do Coolify):
//   codigos.txt                     todo código já gerado, um por linha (nunca é apagado: código não se reaproveita)
//   campanhas/<CODIGO>/campanha.json  datas e a lista dos saves (InfoSave)
//   campanhas/<CODIGO>/<id>.sav       o arquivo do save (BASLUS-00433, 0x2000 bytes)
// Nada de IP, nome ou dado pessoal é gravado.
using System.Text.Json;
using FF1.Rede;

namespace FF1.Servidor;

public sealed class RegistroCampanha
{
    public string Codigo { get; set; } = "";
    public DateTime CriadaEm { get; set; }
    /// <summary>Última partida (pareamento) ou save guardado; os saves vivem VidaSaves a partir daqui.</summary>
    public DateTime UltimaAtividade { get; set; }
    /// <summary>Os saves foram apagados pela limpeza (o código continua reservado para a mesma dupla).</summary>
    public bool Expirou { get; set; }
    /// <summary>Do mais novo para o mais antigo.</summary>
    public List<InfoSave> Saves { get; set; } = new();
}

public sealed class ArmazemCampanhas
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    private readonly ConfiguracaoServidor _cfg;
    private readonly ILogger<ArmazemCampanhas> _log;
    private readonly object _trava = new();
    private readonly HashSet<string> _codigos = new(StringComparer.Ordinal);

    public ArmazemCampanhas(ConfiguracaoServidor cfg, ILogger<ArmazemCampanhas> log)
    {
        _cfg = cfg;
        _log = log;
        Raiz = Path.GetFullPath(string.IsNullOrWhiteSpace(cfg.PastaDados) ? Path.Combine(AppContext.BaseDirectory, "dados") : cfg.PastaDados);
        Directory.CreateDirectory(PastaCampanhas);
        if (File.Exists(ArquivoCodigos))
            foreach (string linha in File.ReadLines(ArquivoCodigos))
            {
                string codigo = linha.Split('\t')[0].Trim();
                if (CodigoSala.Valido(codigo)) _codigos.Add(codigo);
            }
        _log.LogInformation("Campanhas em {Raiz}: {Quantidade} códigos já gerados", Raiz, _codigos.Count);
    }

    public string Raiz { get; }
    private string ArquivoCodigos => Path.Combine(Raiz, "codigos.txt");
    private string PastaCampanhas => Path.Combine(Raiz, "campanhas");
    private string Pasta(string codigo) => Path.Combine(PastaCampanhas, codigo);

    public int Quantidade { get { lock (_trava) return _codigos.Count; } }

    public bool Existe(string codigo) { lock (_trava) return _codigos.Contains(codigo); }

    /// <summary>T18.8: todas as campanhas legíveis, da atividade mais recente para a mais antiga (painel).</summary>
    public IReadOnlyList<RegistroCampanha> Listar()
    {
        var lista = new List<RegistroCampanha>();
        lock (_trava)
        {
            foreach (string codigo in _codigos)
            {
                try { if (LerSemTrava(codigo) is RegistroCampanha r) lista.Add(r); }
                catch (Exception ex) when (ex is IOException or JsonException) { }
            }
        }
        return lista.OrderByDescending(r => r.UltimaAtividade).ToList();
    }

    public DateTime ExpiraEm(RegistroCampanha r) => r.UltimaAtividade + _cfg.VidaSaves;

    /// <summary>Gera um código que nunca existiu e cria a campanha vazia.</summary>
    public RegistroCampanha Criar(DateTime agora)
    {
        lock (_trava)
        {
            string codigo;
            do codigo = CodigoSala.Gerar(); while (_codigos.Contains(codigo));
            // Primeiro o código vai para o arquivo: mesmo que o resto falhe, ele nunca é gerado de novo.
            File.AppendAllText(ArquivoCodigos, $"{codigo}\t{agora:yyyy-MM-ddTHH:mm:ssZ}\n");
            _codigos.Add(codigo);
            var r = new RegistroCampanha { Codigo = codigo, CriadaEm = agora, UltimaAtividade = agora };
            Gravar(r);
            return r;
        }
    }

    public RegistroCampanha? Ler(string codigo)
    {
        lock (_trava) return LerSemTrava(codigo);
    }

    private RegistroCampanha? LerSemTrava(string codigo)
    {
        if (!_codigos.Contains(codigo)) return null;
        string arquivo = Path.Combine(Pasta(codigo), "campanha.json");
        if (!File.Exists(arquivo))
        {
            // Código gerado mas a campanha não chegou a ser gravada: recria vazia.
            var vazia = new RegistroCampanha { Codigo = codigo, CriadaEm = DateTime.UtcNow, UltimaAtividade = DateTime.UtcNow };
            Gravar(vazia);
            return vazia;
        }
        return JsonSerializer.Deserialize<RegistroCampanha>(File.ReadAllText(arquivo), Json);
    }

    /// <summary>Guarda um save validado (ArquivoSave.Problema == null) e mantém só os SavesPorCampanha mais novos.</summary>
    public InfoSave Guardar(string codigo, byte[] dados, string origem, DateTime agora)
    {
        lock (_trava)
        {
            RegistroCampanha r = LerSemTrava(codigo) ?? throw new InvalidOperationException($"Campanha {codigo} não existe.");
            string id = $"{agora:yyyyMMdd-HHmmss}-{Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(3))}";
            var info = new InfoSave(id, agora, ArquivoSave.Fase(dados), ArquivoSave.Jogadores(dados), origem);
            Directory.CreateDirectory(Pasta(codigo));
            EscreverAtomico(Path.Combine(Pasta(codigo), id + ".sav"), dados);
            r.Saves.Insert(0, info);
            while (r.Saves.Count > _cfg.SavesPorCampanha)
            {
                InfoSave velho = r.Saves[^1];
                r.Saves.RemoveAt(r.Saves.Count - 1);
                TentarApagar(Path.Combine(Pasta(codigo), velho.Id + ".sav"));
            }
            r.UltimaAtividade = agora;
            r.Expirou = false;
            Gravar(r);
            return info;
        }
    }

    public byte[]? LerSave(string codigo, string id)
    {
        lock (_trava)
        {
            RegistroCampanha? r = LerSemTrava(codigo);
            if (r == null || !r.Saves.Any(s => s.Id == id)) return null;
            string arquivo = Path.Combine(Pasta(codigo), id + ".sav");
            return File.Exists(arquivo) ? File.ReadAllBytes(arquivo) : null;
        }
    }

    /// <summary>Alguém jogou nesta campanha: a contagem dos 6 meses recomeça.</summary>
    public void MarcarPartida(string codigo, DateTime agora)
    {
        lock (_trava)
        {
            if (LerSemTrava(codigo) is not RegistroCampanha r) return;
            r.UltimaAtividade = agora;
            Gravar(r);
        }
    }

    /// <summary>Apaga os saves das campanhas sem atividade há VidaSaves. O código continua reservado.
    /// Devolve quantas campanhas foram limpas.</summary>
    public int Limpar(DateTime agora)
    {
        int limpas = 0;
        lock (_trava)
        {
            foreach (string codigo in _codigos.ToList())
            {
                RegistroCampanha? r;
                try { r = LerSemTrava(codigo); }
                catch (Exception ex) when (ex is IOException or JsonException) { _log.LogWarning(ex, "Campanha {Codigo} ilegível", codigo); continue; }
                if (r == null || r.Saves.Count == 0 || agora - r.UltimaAtividade < _cfg.VidaSaves) continue;
                foreach (InfoSave s in r.Saves) TentarApagar(Path.Combine(Pasta(codigo), s.Id + ".sav"));
                r.Saves.Clear();
                r.Expirou = true;
                Gravar(r);
                limpas++;
            }
        }
        if (limpas > 0) _log.LogInformation("Limpeza: saves apagados de {Quantidade} campanhas paradas", limpas);
        return limpas;
    }

    private void Gravar(RegistroCampanha r)
    {
        Directory.CreateDirectory(Pasta(r.Codigo));
        EscreverAtomico(Path.Combine(Pasta(r.Codigo), "campanha.json"), JsonSerializer.SerializeToUtf8Bytes(r, Json));
    }

    private static void EscreverAtomico(string arquivo, byte[] dados)
    {
        string temporario = arquivo + ".tmp";
        File.WriteAllBytes(temporario, dados);
        File.Move(temporario, arquivo, overwrite: true);
    }

    private void TentarApagar(string arquivo)
    {
        try { if (File.Exists(arquivo)) File.Delete(arquivo); }
        catch (IOException ex) { _log.LogWarning(ex, "Não foi possível apagar {Arquivo}", arquivo); }
    }
}

/// <summary>Conta tentativas por IP numa janela de tempo (códigos errados, campanhas novas).</summary>
public sealed class LimitePorIp(int maximo, TimeSpan janela)
{
    private readonly Dictionary<string, Queue<DateTime>> _registros = new();

    public bool Estourou(string ip, DateTime agora)
    {
        lock (_registros)
        {
            if (!_registros.TryGetValue(ip, out Queue<DateTime>? fila)) return false;
            while (fila.Count > 0 && agora - fila.Peek() >= janela) fila.Dequeue();
            if (fila.Count == 0) _registros.Remove(ip);
            return fila.Count >= maximo;
        }
    }

    public void Registrar(string ip, DateTime agora)
    {
        lock (_registros)
        {
            if (!_registros.TryGetValue(ip, out Queue<DateTime>? fila)) _registros[ip] = fila = new Queue<DateTime>();
            fila.Enqueue(agora);
        }
    }
}
