// Conexões TCP do cliente com "Happy Eyeballs" (RFC 8305) e User-Agent próprio.
//
// Com o domínio atrás do Cloudflare, o DNS devolve endereços IPv6 e IPv4. O .NET tenta um por vez e, numa rede com
// IPv6 quebrado, fica parado no primeiro até estourar o tempo ("O servidor não respondeu a tempo"), enquanto o
// navegador, que tenta os dois em paralelo, funciona. Aqui as tentativas correm em paralelo, IPv4 e IPv6 alternados,
// cada uma 250 ms depois da anterior, e fica a primeira que conectar.
using System.Net;
using System.Net.Http;
using System.Net.Sockets;

namespace FF1.Rede;

public static class ConexaoRede
{
    private static readonly TimeSpan Escalonamento = TimeSpan.FromMilliseconds(250);

    /// <summary>User-Agent enviado ao servidor (proxies como o Cloudflare desconfiam de pedidos sem um).</summary>
    public static string UserAgent { get; } =
        "FightingForce1/" + (typeof(ConexaoRede).Assembly.GetName().Version?.ToString(3) ?? "1.0.0");

    /// <summary>Handler HTTP que conecta com Happy Eyeballs. Serve ao ClientWebSocket e ao HttpClient.</summary>
    public static SocketsHttpHandler CriarHandler() => new()
    {
        ConnectCallback = (contexto, ct) => ConectarAsync(contexto.DnsEndPoint, ct),
        PooledConnectionLifetime = TimeSpan.FromMinutes(1),
    };

    /// <summary>Resolve o nome e tenta os endereços em paralelo (alternando famílias); devolve o primeiro que conecta.</summary>
    public static async ValueTask<Stream> ConectarAsync(DnsEndPoint destino, CancellationToken ct)
    {
        IPAddress[] enderecos = IPAddress.TryParse(destino.Host, out IPAddress? ip)
            ? new[] { ip }
            : await Dns.GetHostAddressesAsync(destino.Host, ct).ConfigureAwait(false);
        return await ConectarAsync(enderecos, destino.Port, ct).ConfigureAwait(false);
    }

    /// <summary>Tenta os endereços em paralelo, cada um 250 ms depois do anterior; devolve o primeiro que conecta.</summary>
    public static async ValueTask<Stream> ConectarAsync(IPAddress[] enderecos, int porta, CancellationToken ct)
    {
        if (enderecos.Length == 0) throw new SocketException((int)SocketError.HostNotFound);

        using var fim = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var tentativas = new List<Task<Socket>>();
        var erros = new List<Exception>();
        Socket? vencedor = null;
        int proximo = 0;
        IPAddress[] ordem = Alternar(enderecos);
        try
        {
            while (vencedor is null)
            {
                if (proximo < ordem.Length) tentativas.Add(TentarAsync(ordem[proximo++], porta, fim.Token));
                if (tentativas.Count == 0) break;
                // A espera usa o token "fim": ao terminar (ou cancelar), todas as esperas pendentes são liberadas.
                Task espera = Task.Delay(proximo < ordem.Length ? Escalonamento : Timeout.InfiniteTimeSpan, fim.Token);
                Task pronta = await Task.WhenAny(tentativas.Append(espera)).ConfigureAwait(false);
                if (pronta == espera) { ct.ThrowIfCancellationRequested(); continue; }
                var tarefa = (Task<Socket>)pronta;
                tentativas.Remove(tarefa);
                if (tarefa.IsCompletedSuccessfully) vencedor = tarefa.Result;
                else erros.Add(tarefa.Exception?.InnerException ?? new OperationCanceledException(ct));
            }
            // Cancelado no mesmo instante em que uma tentativa conectou: a conexão não fica aberta à toa.
            ct.ThrowIfCancellationRequested();
        }
        catch
        {
            vencedor?.Dispose();
            throw;
        }
        finally
        {
            fim.Cancel();
            // Tentativas que ainda correm: a que conectar tarde é fechada; a que falhar tem o erro observado.
            foreach (Task<Socket> resto in tentativas)
                _ = resto.ContinueWith(t => { if (t.IsCompletedSuccessfully) t.Result.Dispose(); else _ = t.Exception; },
                    CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }
        if (vencedor is null)
            throw erros.Count == 1 ? erros[0] : new AggregateException(erros);
        return new NetworkStream(vencedor, ownsSocket: true);
    }

    private static async Task<Socket> TentarAsync(IPAddress endereco, int porta, CancellationToken ct)
    {
        var socket = new Socket(endereco.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            await socket.ConnectAsync(endereco, porta, ct).ConfigureAwait(false);
            return socket;
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    /// <summary>Intercala as famílias (IPv6, IPv4, IPv6...), mantendo a ordem do DNS dentro de cada uma.</summary>
    public static IPAddress[] Alternar(IPAddress[] enderecos)
    {
        var v6 = new Queue<IPAddress>(enderecos.Where(e => e.AddressFamily == AddressFamily.InterNetworkV6));
        var v4 = new Queue<IPAddress>(enderecos.Where(e => e.AddressFamily != AddressFamily.InterNetworkV6));
        var saida = new List<IPAddress>(enderecos.Length);
        bool vezDoV6 = enderecos[0].AddressFamily == AddressFamily.InterNetworkV6;
        while (v6.Count + v4.Count > 0)
        {
            Queue<IPAddress> fila = (vezDoV6 && v6.Count > 0) || v4.Count == 0 ? v6 : v4;
            saida.Add(fila.Dequeue());
            vezDoV6 = fila != v6;
        }
        return saida.ToArray();
    }
}
