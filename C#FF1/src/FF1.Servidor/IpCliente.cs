// IP real do cliente, para os limites por IP e o bloqueio de senhas erradas do painel.
//
// Na frente do servidor fica o Traefik do Coolify, que põe em X-Forwarded-For o IP de quem conectou nele.
// Com o domínio atrás do proxy do Cloudflare, quem conecta no Traefik é o Cloudflare, e o IP do jogador vem
// em CF-Connecting-IP. Esse cabeçalho só vale quando a conexão veio mesmo de um IP do Cloudflare: quem
// conectar direto na VPS não consegue inventar outro IP para fugir dos limites.
using System.Net;

namespace FF1.Servidor;

public static class IpCliente
{
    // https://www.cloudflare.com/ips-v4 e https://www.cloudflare.com/ips-v6 (conferidos em 2026-12-08).
    private static readonly System.Net.IPNetwork[] RedesCloudflare = new[]
    {
        "173.245.48.0/20", "103.21.244.0/22", "103.22.200.0/22", "103.31.4.0/22", "141.101.64.0/18",
        "108.162.192.0/18", "190.93.240.0/20", "188.114.96.0/20", "197.234.240.0/22", "198.41.128.0/17",
        "162.158.0.0/15", "104.16.0.0/13", "104.24.0.0/14", "172.64.0.0/13", "131.0.72.0/22",
        "2400:cb00::/32", "2606:4700::/32", "2803:f800::/32", "2405:b500::/32", "2405:8100::/32",
        "2a06:98c0::/29", "2c0f:f248::/32",
    }.Select(System.Net.IPNetwork.Parse).ToArray();

    public static string De(HttpContext http) =>
        De(http.Request.Headers["X-Forwarded-For"].FirstOrDefault(), http.Request.Headers["CF-Connecting-IP"].FirstOrDefault(),
            http.Connection.RemoteIpAddress);

    /// <summary>Separado do HttpContext para os testes.</summary>
    public static string De(string? xForwardedFor, string? cfConnectingIp, IPAddress? remoto)
    {
        string? proxy = xForwardedFor?.Split(',')[0].Trim();
        IPAddress? vizinho = IPAddress.TryParse(proxy, out IPAddress? p) ? p : remoto;
        if (vizinho != null && vizinho.IsIPv4MappedToIPv6) vizinho = vizinho.MapToIPv4();
        if (vizinho != null && EhCloudflare(vizinho) && IPAddress.TryParse(cfConnectingIp?.Trim(), out IPAddress? real))
            return real.ToString();
        return vizinho?.ToString() ?? "?";
    }

    public static bool EhCloudflare(IPAddress ip) => RedesCloudflare.Any(r => r.Contains(ip));
}

/// <summary>Conexões WebSocket abertas por IP (Servidor__MaxConexoesPorIp).</summary>
public sealed class ConexoesPorIp
{
    private readonly Dictionary<string, int> _abertas = new();

    public bool TentarAbrir(string ip, int maximo)
    {
        lock (_abertas)
        {
            int n = _abertas.GetValueOrDefault(ip);
            if (n >= maximo) return false;
            _abertas[ip] = n + 1;
            return true;
        }
    }

    public void Fechar(string ip)
    {
        lock (_abertas)
        {
            if (!_abertas.TryGetValue(ip, out int n)) return;
            if (n <= 1) _abertas.Remove(ip); else _abertas[ip] = n - 1;
        }
    }
}
