// T14.2 — Servidor de salas do Fighting Force 1 (C#).
//   GET  /saude  → estado (healthcheck do Coolify)
//   WS   /sala   → abrir a campanha, criar/entrar na sala e jogar (mensagens de FF1.Rede)
// O TLS fica no proxy do Coolify; aqui é HTTP simples na porta 8080 (ASPNETCORE_HTTP_PORTS no contêiner).
using System.Net.WebSockets;
using System.Reflection;
using FF1.Rede;
using FF1.Servidor;

WebApplication app = ServidorFf1.Criar(args);
await app.RunAsync();

public static class ServidorFf1
{
    public static string Versao { get; } =
        Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0";

    /// <param name="ajustar">Testes trocam limites e tempos aqui.</param>
    public static WebApplication Criar(string[] args, Action<ConfiguracaoServidor>? ajustar = null)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        var configuracao = new ConfiguracaoServidor();
        builder.Configuration.GetSection("Servidor").Bind(configuracao);
        ajustar?.Invoke(configuracao);
        builder.Services.AddSingleton(configuracao);
        builder.Services.AddSingleton<ArmazemCampanhas>();
        builder.Services.AddSingleton<RegistroPartidas>();
        builder.Services.AddSingleton<GerenciadorSalas>();
        builder.Services.AddSingleton<ConexoesPorIp>();
        builder.Services.AddHostedService<FaxinaSalas>();

        WebApplication app = builder.Build();
        app.UseWebSockets(new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(15) });

        app.MapGet(Protocolo.CaminhoSaude, (GerenciadorSalas salas, ArmazemCampanhas campanhas) => Results.Ok(new
        {
            servico = "ff1-servidor",
            versao = Versao,
            protocolo = Protocolo.Versao,
            salas = salas.Salas,
            emJogo = salas.SalasEmJogo,
            campanhas = campanhas.Quantidade,
        }));

        PainelServidor.Mapear(app);

        app.Map(Protocolo.CaminhoSala, async (HttpContext http, GerenciadorSalas salas, ConfiguracaoServidor cfg, ConexoesPorIp abertas, ILogger<GerenciadorSalas> log) =>
        {
            if (!http.WebSockets.IsWebSocketRequest)
            {
                http.Response.StatusCode = StatusCodes.Status400BadRequest;
                await http.Response.WriteAsync("Use WebSocket (wss://.../sala).");
                return;
            }
            string ip = IpCliente.De(http);
            if (!abertas.TentarAbrir(ip, cfg.MaxConexoesPorIp))
            {
                log.LogWarning("Conexão recusada: {Ip} já tem {Maximo} conexões abertas.", ip, cfg.MaxConexoesPorIp);
                http.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await http.Response.WriteAsync("Conexões demais a partir deste endereço.");
                return;
            }
            try
            {
                using WebSocket socket = await http.WebSockets.AcceptWebSocketAsync();
                var conexao = new Conexao(socket, ip);
                await Atender(conexao, salas, cfg, log, http.RequestAborted);
            }
            finally
            {
                abertas.Fechar(ip);
            }
        });
        return app;
    }

    private static async Task Atender(Conexao conexao, GerenciadorSalas salas, ConfiguracaoServidor cfg, ILogger log, CancellationToken fim)
    {
        var buffer = new byte[Protocolo.TamanhoMaximoMensagem];
        var janela = DateTime.UtcNow;
        int nestaJanela = 0;
        string motivo = "conexão encerrada";
        try
        {
            while (conexao.Socket.State == WebSocketState.Open)
            {
                using var inatividade = CancellationTokenSource.CreateLinkedTokenSource(fim);
                inatividade.CancelAfter(cfg.Inatividade);
                int lidos = 0;
                ValueWebSocketReceiveResult resultado;
                do
                {
                    if (lidos >= buffer.Length) { await Recusar(conexao, CodigoErro.Limite, "Mensagem grande demais."); return; }
                    resultado = await conexao.Socket.ReceiveAsync(buffer.AsMemory(lidos), inatividade.Token);
                    lidos += resultado.Count;
                } while (!resultado.EndOfMessage);
                if (resultado.MessageType == WebSocketMessageType.Close) { motivo = "fechou"; return; }

                // Limite de mensagens por segundo (janela de 1 s).
                if ((DateTime.UtcNow - janela).TotalSeconds >= 1) { janela = DateTime.UtcNow; nestaJanela = 0; }
                if (++nestaJanela > cfg.MensagensPorSegundo) { await Recusar(conexao, CodigoErro.Limite, "Mensagens demais por segundo."); motivo = "limite"; return; }

                Mensagem mensagem;
                try { mensagem = CodecMensagens.Decodificar(buffer.AsSpan(0, lidos)); }
                catch (InvalidDataException ex) { await Recusar(conexao, CodigoErro.Protocolo, ex.Message); motivo = "protocolo"; return; }

                switch (mensagem)
                {
                    case Ping p:
                        await conexao.Enviar(new Pong(p.Marca));
                        break;
                    case AbrirCampanha a when conexao.Sala is null:
                        await conexao.Enviar(salas.AbrirCampanha(conexao, a));
                        break;
                    case EnviarSave s when conexao.Sala is null && conexao.Campanha is not null:
                        await conexao.Enviar(salas.EnviarSave(conexao, s));
                        break;
                    case BaixarSave b when conexao.Sala is null && conexao.Campanha is not null:
                        await conexao.Enviar(salas.BaixarSave(conexao, b));
                        break;
                    case CriarSala c when conexao.Sala is null:
                        await conexao.Enviar(salas.Criar(conexao, c));
                        break;
                    case EntrarSala e when conexao.Sala is null:
                        if (await salas.Entrar(conexao, e) is Mensagem erro) await conexao.Enviar(erro);
                        break;
                    case Entradas or HashQuadro or SaveFeito when conexao.Sala?.Jogador2 is not null:
                        await salas.Repassar(conexao, mensagem);
                        break;
                    case Saida s:
                        motivo = s.Motivo ?? "saiu";
                        return;
                    default:
                        await Recusar(conexao, CodigoErro.Protocolo, $"Mensagem {mensagem.GetType().Name} fora de hora.");
                        motivo = "protocolo";
                        return;
                }
            }
        }
        catch (OperationCanceledException) { motivo = "inatividade"; }
        catch (WebSocketException) { motivo = "caiu"; }
        finally
        {
            await salas.Sair(conexao, motivo);
            await conexao.Fechar(motivo);
            log.LogDebug("Conexão de {Ip} encerrada: {Motivo}", conexao.Ip, motivo);
        }
    }

    private static async Task Recusar(Conexao conexao, CodigoErro codigo, string texto) =>
        await conexao.Enviar(new Erro(codigo, texto));
}

/// <summary>A cada poucos segundos fecha as salas que expiraram sem o segundo jogador; uma vez por dia (e logo que o
/// servidor sobe) apaga os saves das campanhas sem partidas há 6 meses.</summary>
public sealed class FaxinaSalas(GerenciadorSalas salas, ArmazemCampanhas campanhas, RegistroPartidas partidas, ConfiguracaoServidor cfg) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        TimeSpan intervalo = TimeSpan.FromMilliseconds(Math.Clamp(cfg.ExpiracaoSalaSemPar.TotalMilliseconds / 4, 50, 30_000));
        DateTime ultimaLimpeza = DateTime.MinValue;
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await Task.Delay(intervalo, stoppingToken); }
            catch (OperationCanceledException) { return; }
            await salas.ExpirarSalasSemPar();
            if (DateTime.UtcNow - ultimaLimpeza >= cfg.IntervaloLimpeza)
            {
                ultimaLimpeza = DateTime.UtcNow;
                campanhas.Limpar(salas.Agora());
                partidas.Limpar(salas.Agora());
            }
        }
    }
}
