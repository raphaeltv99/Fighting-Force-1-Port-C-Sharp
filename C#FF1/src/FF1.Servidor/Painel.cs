// T18.8 — Painel do administrador: GET /painel (página) e /painel/dados (JSON), com a senha da variável
// Servidor__SenhaPainel (sem senha configurada, o painel não existe: 404). Mostra as salas de agora, o histórico de
// partidas (partidas.jsonl na pasta de dados, apagado depois de 6 meses) e as campanhas. Nada de IP é guardado:
// "quem jogou" é o nome que cada jogador escreveu no launcher.
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FF1.Rede;

namespace FF1.Servidor;

/// <summary>Uma partida terminada. Motivo: como o servidor viu o fim (saiu, caiu, dessincronia...).</summary>
public sealed record Partida(string Codigo, DateTime Inicio, DateTime Fim, string Jogador1, string Jogador2, string Versao,
    long UltimoQuadro, int? FaseInicial, int SavesGravados, string Motivo);

public sealed class RegistroPartidas
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly ConfiguracaoServidor _cfg;
    private readonly List<Partida> _partidas = new();
    private readonly string _arquivo;

    public RegistroPartidas(ArmazemCampanhas armazem, ConfiguracaoServidor cfg)
    {
        _cfg = cfg;
        _arquivo = Path.Combine(armazem.Raiz, "partidas.jsonl");
        if (!File.Exists(_arquivo)) return;
        foreach (string linha in File.ReadLines(_arquivo))
        {
            try { if (JsonSerializer.Deserialize<Partida>(linha, Json) is Partida p) _partidas.Add(p); }
            catch (JsonException) { }
        }
    }

    public IReadOnlyList<Partida> Todas { get { lock (_partidas) return _partidas.ToList(); } }

    public void Registrar(Partida partida)
    {
        lock (_partidas)
        {
            _partidas.Add(partida);
            try { File.AppendAllText(_arquivo, JsonSerializer.Serialize(partida, Json) + "\n"); }
            catch (IOException) { }
        }
    }

    /// <summary>Apaga as partidas mais antigas que VidaSaves (mesmo prazo dos saves). Devolve quantas saíram.</summary>
    public int Limpar(DateTime agora)
    {
        lock (_partidas)
        {
            int antes = _partidas.Count;
            _partidas.RemoveAll(p => agora - p.Fim >= _cfg.VidaSaves);
            int removidas = antes - _partidas.Count;
            if (removidas > 0)
            {
                string temporario = _arquivo + ".tmp";
                File.WriteAllLines(temporario, _partidas.Select(p => JsonSerializer.Serialize(p, Json)));
                File.Move(temporario, _arquivo, overwrite: true);
            }
            return removidas;
        }
    }
}

public static class PainelServidor
{
    private static readonly LimitePorIp SenhasErradas = new(10, TimeSpan.FromMinutes(10));

    public static void Mapear(WebApplication app)
    {
        app.MapGet("/painel", (HttpContext http, ConfiguracaoServidor cfg) =>
            Autorizado(http, cfg) ?? Arquivo("painel.html", "text/html; charset=utf-8"));
        app.MapGet("/painel/{arquivo}", (string arquivo, HttpContext http, ConfiguracaoServidor cfg) =>
        {
            if (Autorizado(http, cfg) is IResult negado) return negado;
            return arquivo switch
            {
                "barlow-bold.ttf" => Arquivo("Barlow-Bold.ttf", "font/ttf"),
                "barlow-medium.ttf" => Arquivo("Barlow-Medium.ttf", "font/ttf"),
                "fundo.jpg" => Arquivo("fundo.jpg", "image/jpeg"),
                "OFL-Barlow.txt" => Arquivo("OFL-Barlow.txt", "text/plain; charset=utf-8"),
                _ => Results.NotFound(),
            };
        });
        app.MapGet("/painel-dados", (HttpContext http, ConfiguracaoServidor cfg, GerenciadorSalas salas, ArmazemCampanhas campanhas, RegistroPartidas partidas) =>
            Autorizado(http, cfg) ?? Results.Json(Dados(salas, campanhas, partidas, DateTime.UtcNow), new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }

    /// <summary>null se pode entrar; senão a resposta (404 sem senha configurada, 401 pedindo a senha, 429 bloqueado).</summary>
    private static IResult? Autorizado(HttpContext http, ConfiguracaoServidor cfg)
    {
        if (string.IsNullOrEmpty(cfg.SenhaPainel)) return Results.NotFound();
        string ip = http.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim()
            ?? http.Connection.RemoteIpAddress?.ToString() ?? "?";
        if (SenhasErradas.Estourou(ip, DateTime.UtcNow))
            return Results.Text("Senhas erradas demais. Espere 10 minutos.", "text/plain; charset=utf-8", statusCode: 429);
        string? cabecalho = http.Request.Headers.Authorization.FirstOrDefault();
        if (cabecalho != null && cabecalho.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            string senha;
            try { senha = Encoding.UTF8.GetString(Convert.FromBase64String(cabecalho[6..].Trim())); }
            catch (FormatException) { senha = ""; }
            int doisPontos = senha.IndexOf(':');
            senha = doisPontos >= 0 ? senha[(doisPontos + 1)..] : senha;
            if (CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(senha), Encoding.UTF8.GetBytes(cfg.SenhaPainel)))
                return null;
            SenhasErradas.Registrar(ip, DateTime.UtcNow);
        }
        http.Response.Headers.WWWAuthenticate = "Basic realm=\"Fighting Force - painel\", charset=\"UTF-8\"";
        return Results.StatusCode(StatusCodes.Status401Unauthorized);
    }

    private static IResult Arquivo(string nome, string tipo)
    {
        Stream? recurso = Assembly.GetExecutingAssembly().GetManifestResourceStream("Painel/" + nome);
        return recurso == null ? Results.NotFound() : Results.Stream(recurso, tipo);
    }

    /// <summary>Tudo o que a página mostra, já calculado.</summary>
    public static object Dados(GerenciadorSalas salas, ArmazemCampanhas campanhas, RegistroPartidas registro, DateTime agora)
    {
        IReadOnlyList<Partida> partidas = registro.Todas;
        var agoraSalas = salas.Abertas.Select(s => new
        {
            codigo = CodigoSala.Formatar(s.Codigo),
            estado = s.PareadaEm == null ? "esperando" : "jogando",
            jogador1 = Identidade.NomeExibido(s.Identidade.Nome),
            jogador2 = s.Identidade2 == null ? null : Identidade.NomeExibido(s.Identidade2.Nome),
            desde = s.PareadaEm ?? s.CriadaEm,
            segundos = (int)(agora - (s.PareadaEm ?? s.CriadaEm)).TotalSeconds,
            quadro = s.UltimoQuadro,
            faseInicial = s.SaveInicial?.Fase,
            saves = s.SavesGravados,
            versao = s.Identidade.Programa,
        }).ToList();

        var porCampanha = partidas.GroupBy(p => p.Codigo).ToDictionary(g => g.Key, g => g.ToList());
        var listaCampanhas = campanhas.Listar().Select(c =>
        {
            porCampanha.TryGetValue(c.Codigo, out List<Partida>? dela);
            dela ??= new();
            return new
            {
                codigo = CodigoSala.Formatar(c.Codigo),
                criadaEm = c.CriadaEm,
                ultimaAtividade = c.UltimaAtividade,
                expiraEm = campanhas.ExpiraEm(c),
                expirou = c.Expirou,
                saves = c.Saves.Count,
                ultimaFase = c.Saves.FirstOrDefault()?.Fase,
                partidas = dela.Count,
                segundosJogados = (long)dela.Sum(p => (p.Fim - p.Inicio).TotalSeconds),
                jogadores = dela.SelectMany(p => new[] { p.Jogador1, p.Jogador2 }).Distinct().Take(6).ToArray(),
            };
        }).ToList();

        DateTime hoje = agora.Date;
        var porDia = Enumerable.Range(0, 14).Select(i => hoje.AddDays(-13 + i)).Select(dia => new
        {
            dia = dia.ToString("yyyy-MM-dd"),
            partidas = partidas.Count(p => p.Inicio.Date == dia),
            minutos = (int)partidas.Where(p => p.Inicio.Date == dia).Sum(p => (p.Fim - p.Inicio).TotalMinutes),
        }).ToList();

        return new
        {
            agora,
            servidor = new { versao = ServidorFf1.Versao, protocolo = Protocolo.Versao },
            totais = new
            {
                salasEsperando = agoraSalas.Count(s => s.estado == "esperando"),
                emJogo = agoraSalas.Count(s => s.estado == "jogando"),
                campanhas = listaCampanhas.Count,
                partidas = partidas.Count,
                horasJogadas = Math.Round(partidas.Sum(p => (p.Fim - p.Inicio).TotalHours), 1),
                dessincronias = partidas.Count(p => p.Motivo == nameof(CodigoErro.Dessincronia)),
                savesGravados = partidas.Sum(p => p.SavesGravados),
            },
            salas = agoraSalas,
            partidas = partidas.OrderByDescending(p => p.Inicio).Take(100).Select(p => new
            {
                codigo = CodigoSala.Formatar(p.Codigo),
                p.Inicio,
                segundos = (int)(p.Fim - p.Inicio).TotalSeconds,
                p.Jogador1,
                p.Jogador2,
                p.Versao,
                quadro = p.UltimoQuadro,
                p.FaseInicial,
                saves = p.SavesGravados,
                motivo = Motivo(p.Motivo),
                problema = p.Motivo is nameof(CodigoErro.Dessincronia) or "caiu" or "inatividade" or "protocolo",
            }),
            campanhas = listaCampanhas,
            porDia,
            versoes = partidas.Where(p => agora - p.Inicio < TimeSpan.FromDays(30)).GroupBy(p => p.Versao)
                .Select(g => new { versao = g.Key, partidas = g.Count() }).OrderByDescending(v => v.partidas),
        };
    }

    /// <summary>O motivo do fim em português, para a tabela.</summary>
    public static string Motivo(string motivo) => motivo switch
    {
        "saiu" or "fechou" or "cancelou" => "um jogador saiu",
        "caiu" => "a conexão caiu",
        "inatividade" => "sem resposta",
        "protocolo" => "erro de protocolo",
        "limite" => "limite do servidor",
        nameof(CodigoErro.Dessincronia) => "dessincronia",
        nameof(CodigoErro.Expirada) => "sala expirou",
        _ => motivo,
    };
}
