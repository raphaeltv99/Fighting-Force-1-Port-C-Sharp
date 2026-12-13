// T14.4 — Cliente WebSocket do servidor de salas, usado pelo jogo e pelos testes.
//
// Duas tarefas em segundo plano: uma lê as mensagens do servidor para um canal (o jogo as consome a cada quadro, sem
// bloquear), e outra envia o que o jogo enfileirou, na ordem. Assim o laço do jogo nunca espera a rede para enviar.
using System.Diagnostics;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Threading.Channels;

namespace FF1.Rede;

public sealed class ClienteSala : IAsyncDisposable, IDisposable
{
    private readonly ClientWebSocket _ws;
    private readonly Channel<Mensagem> _entrada = Channel.CreateUnbounded<Mensagem>(new UnboundedChannelOptions { SingleWriter = true });
    private readonly Channel<Mensagem> _saida = Channel.CreateUnbounded<Mensagem>(new UnboundedChannelOptions { SingleReader = true });
    private readonly CancellationTokenSource _fim = new();
    private readonly Task _leitura;
    private readonly Task _escrita;
    private int _encerrado;

    private ClienteSala(ClientWebSocket ws)
    {
        _ws = ws;
        _leitura = Task.Run(LerAsync);
        _escrita = Task.Run(EscreverAsync);
    }

    /// <summary>Por que a conexão caiu (em português); null enquanto está de pé.</summary>
    public string? Falha { get; private set; }

    public bool Conectado => Falha is null && _ws.State == WebSocketState.Open;

    /// <summary>Mensagens recebidas do servidor, na ordem. O canal fecha quando a conexão cai.</summary>
    public ChannelReader<Mensagem> Recebidas => _entrada.Reader;

    // Um só handler para todas as conexões: conecta com Happy Eyeballs (IPv4 e IPv6 em paralelo).
    private static readonly HttpMessageInvoker Invocador = new(ConexaoRede.CriarHandler());

    /// <summary>Conecta ao endereço (ws:// ou wss://). Falhas viram ClienteSalaException com o motivo em português.</summary>
    public static async Task<ClienteSala> ConectarAsync(Uri endereco, TimeSpan limite, CancellationToken cancelamento = default)
    {
        ArgumentNullException.ThrowIfNull(endereco);
        var ws = new ClientWebSocket();
        ws.Options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        ws.Options.SetRequestHeader("User-Agent", ConexaoRede.UserAgent);
        using var tempo = CancellationTokenSource.CreateLinkedTokenSource(cancelamento);
        tempo.CancelAfter(limite);
        try
        {
            await ws.ConnectAsync(endereco, Invocador, tempo.Token).ConfigureAwait(false);
            return new ClienteSala(ws);
        }
        catch (OperationCanceledException) when (!cancelamento.IsCancellationRequested)
        {
            ws.Dispose();
            throw new ClienteSalaException("O servidor não respondeu a tempo. Confira a internet ou tente de novo mais tarde.");
        }
        catch (Exception ex) when (ex is WebSocketException or HttpRequestException or System.Net.Sockets.SocketException)
        {
            ws.Dispose();
            throw new ClienteSalaException("Não foi possível falar com o servidor (fora do ar ou sem internet).", ex);
        }
        catch
        {
            ws.Dispose();
            throw;
        }
    }

    /// <summary>Enfileira a mensagem para envio (não bloqueia). Depois de encerrado, é ignorada.</summary>
    public void Enviar(Mensagem mensagem)
    {
        ArgumentNullException.ThrowIfNull(mensagem);
        _saida.Writer.TryWrite(mensagem);
    }

    /// <summary>Espera a próxima mensagem; null se o tempo acabar ou a conexão cair.</summary>
    public async Task<Mensagem?> ReceberAsync(TimeSpan limite, CancellationToken cancelamento = default)
    {
        using var tempo = CancellationTokenSource.CreateLinkedTokenSource(cancelamento);
        tempo.CancelAfter(limite);
        try
        {
            return await _entrada.Reader.ReadAsync(tempo.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancelamento.IsCancellationRequested) { return null; }
        catch (ChannelClosedException) { return null; }
    }

    private async Task LerAsync()
    {
        var buffer = new byte[Protocolo.TamanhoMaximoMensagem];
        try
        {
            while (!_fim.IsCancellationRequested)
            {
                int lidos = 0;
                ValueWebSocketReceiveResult resultado;
                do
                {
                    if (lidos >= buffer.Length) throw new InvalidDataException("Mensagem do servidor grande demais.");
                    resultado = await _ws.ReceiveAsync(buffer.AsMemory(lidos), _fim.Token).ConfigureAwait(false);
                    lidos += resultado.Count;
                } while (!resultado.EndOfMessage);
                if (resultado.MessageType == WebSocketMessageType.Close)
                {
                    Falha ??= "O servidor encerrou a conexão.";
                    break;
                }
                _entrada.Writer.TryWrite(CodecMensagens.Decodificar(buffer.AsSpan(0, lidos)));
            }
        }
        catch (OperationCanceledException) { }
        catch (InvalidDataException ex) { Falha ??= $"O servidor mandou uma mensagem inválida: {ex.Message}"; }
        catch (Exception ex) when (ex is WebSocketException or ObjectDisposedException or IOException)
        {
            Falha ??= "A conexão com o servidor caiu.";
        }
        finally
        {
            if (Falha is null && !_fim.IsCancellationRequested) Falha = "A conexão com o servidor caiu.";
            _entrada.Writer.TryComplete();
        }
    }

    private async Task EscreverAsync()
    {
        try
        {
            await foreach (Mensagem mensagem in _saida.Reader.ReadAllAsync(_fim.Token).ConfigureAwait(false))
            {
                if (_ws.State != WebSocketState.Open) continue;
                await _ws.SendAsync(CodecMensagens.Codificar(mensagem), WebSocketMessageType.Text, true, _fim.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is WebSocketException or ObjectDisposedException or IOException)
        {
            Falha ??= "A conexão com o servidor caiu.";
        }
    }

    /// <summary>Envia o que ainda está na fila (até o limite) e fecha a conexão.</summary>
    public async Task EncerrarAsync(TimeSpan limite)
    {
        if (Interlocked.Exchange(ref _encerrado, 1) != 0) return;
        _saida.Writer.TryComplete();
        await Task.WhenAny(_escrita, Task.Delay(limite)).ConfigureAwait(false);
        try
        {
            if (_ws.State == WebSocketState.Open)
            {
                using var tempo = new CancellationTokenSource(limite);
                await _ws.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "fim", tempo.Token).ConfigureAwait(false);
            }
        }
        catch (Exception ex) when (ex is WebSocketException or OperationCanceledException or ObjectDisposedException or IOException) { }
        _fim.Cancel();
        await Task.WhenAny(Task.WhenAll(_leitura, _escrita), Task.Delay(limite)).ConfigureAwait(false);
        _ws.Dispose();
    }

    public async ValueTask DisposeAsync() => await EncerrarAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false);

    public void Dispose() => EncerrarAsync(TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
}

public sealed class ClienteSalaException : Exception
{
    public ClienteSalaException(string mensagem, Exception? interna = null) : base(mensagem, interna) { }
}

/// <summary>Resposta de GET /saude.</summary>
public sealed record SaudeServidor(string Servico, string Versao, int Protocolo, int Salas, int EmJogo);

public sealed record ResultadoTesteServidor(bool Sucesso, string Mensagem, long? LatenciaMs = null);

public static class EnderecoServidor
{
    /// <summary>Aceita ws:// ou wss:// absoluto, com caminho (normalmente /sala).</summary>
    public static bool Valido(string? endereco) =>
        Uri.TryCreate(endereco?.Trim(), UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == "ws" || uri.Scheme == "wss") && !string.IsNullOrEmpty(uri.Host);

    /// <summary>wss://host/sala → https://host/saude (e ws → http).</summary>
    public static Uri Saude(Uri sala)
    {
        ArgumentNullException.ThrowIfNull(sala);
        var construtor = new UriBuilder(sala)
        {
            Scheme = sala.Scheme == "wss" ? "https" : "http",
            Path = Protocolo.CaminhoSaude,
            Query = string.Empty,
        };
        if (sala.IsDefaultPort) construtor.Port = -1;
        return construtor.Uri;
    }

    /// <summary>Testa o servidor pelo /saude (sem abrir sala). Nunca lança: o resultado diz o que houve.</summary>
    public static async Task<ResultadoTesteServidor> TestarAsync(string endereco, TimeSpan limite, CancellationToken cancelamento = default)
    {
        if (!Valido(endereco))
            return new(false, "Endereço inválido: use wss://servidor/sala.");
        using var http = new HttpClient(ConexaoRede.CriarHandler()) { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.UserAgent.ParseAdd(ConexaoRede.UserAgent);
        using var tempo = CancellationTokenSource.CreateLinkedTokenSource(cancelamento);
        tempo.CancelAfter(limite);
        var relogio = Stopwatch.StartNew();
        try
        {
            SaudeServidor? saude = await http.GetFromJsonAsync<SaudeServidor>(Saude(new Uri(endereco.Trim())), tempo.Token).ConfigureAwait(false);
            relogio.Stop();
            if (saude is null || saude.Servico != "ff1-servidor")
                return new(false, "Esse endereço respondeu, mas não é um servidor do Fighting Force.");
            if (saude.Protocolo != Protocolo.Versao)
                return new(false, $"O servidor usa o protocolo {saude.Protocolo} e este programa o {Protocolo.Versao}: atualize o programa.");
            return new(true, $"Servidor no ar: {saude.Salas} salas abertas, {saude.EmJogo} em jogo.", relogio.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (!cancelamento.IsCancellationRequested)
        {
            return new(false, "O servidor não respondeu a tempo.");
        }
        catch (OperationCanceledException) { return new(false, "Teste cancelado."); }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or NotSupportedException)
        {
            return new(false, "Não foi possível falar com o servidor (fora do ar ou sem internet).");
        }
    }
}
