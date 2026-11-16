#nullable enable
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace FF1.App;

public enum PapelOnline { Hospedar, Entrar }

public sealed class ConfiguracaoOnline
{
    public string NomeJogador { get; set; } = "Jogador";
    public PapelOnline Papel { get; set; } = PapelOnline.Hospedar;
    public string Endereco { get; set; } = "127.0.0.1";
    public int Porta { get; set; } = 19797;
    public int AtrasoEntrada { get; set; } = 2;

    public void Normalizar()
    {
        NomeJogador = string.IsNullOrWhiteSpace(NomeJogador) ? "Jogador" : NomeJogador.Trim()[..Math.Min(24, NomeJogador.Trim().Length)];
        if (!Enum.IsDefined(Papel)) Papel = PapelOnline.Hospedar;
        if (string.IsNullOrWhiteSpace(Endereco)) Endereco = "127.0.0.1";
        Porta = Math.Clamp(Porta, 1, 65535);
        AtrasoEntrada = Math.Clamp(AtrasoEntrada, 0, 12);
    }
}

public sealed record ResultadoDiagnostico(bool Sucesso, string Mensagem, long? LatenciaMs = null);

public static class DiagnosticoRede
{
    public static bool Validar(string endereco, int porta, out string erro)
    {
        if (porta is < 1 or > 65535) { erro = "A porta deve estar entre 1 e 65535."; return false; }
        if (string.IsNullOrWhiteSpace(endereco) || (!IPAddress.TryParse(endereco, out _) && Uri.CheckHostName(endereco) == UriHostNameType.Unknown))
        { erro = "Endereço ou nome de host inválido."; return false; }
        erro = string.Empty; return true;
    }

    public static async Task<ResultadoDiagnostico> TestarAsync(string endereco, int porta, TimeSpan timeout, CancellationToken cancelamento = default)
    {
        if (!Validar(endereco, porta, out string erro)) return new ResultadoDiagnostico(false, erro);
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelamento);
        limite.CancelAfter(timeout);
        using var cliente = new TcpClient();
        var relogio = Stopwatch.StartNew();
        try
        {
            await cliente.ConnectAsync(endereco, porta, limite.Token).ConfigureAwait(false);
            relogio.Stop(); return new ResultadoDiagnostico(true, "Conexão concluída.", relogio.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (!cancelamento.IsCancellationRequested)
        { return new ResultadoDiagnostico(false, "Tempo limite esgotado."); }
        catch (OperationCanceledException) { return new ResultadoDiagnostico(false, "Teste cancelado."); }
        catch (SocketException ex) { return new ResultadoDiagnostico(false, $"Não foi possível conectar: {ex.SocketErrorCode}."); }
    }
}
