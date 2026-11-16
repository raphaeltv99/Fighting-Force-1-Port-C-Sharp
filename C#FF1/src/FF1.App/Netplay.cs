#nullable enable
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FF1.App;

public sealed record IdentidadeNetplay(int Protocolo, string Jogo, string Versao, string Configuracao)
{
    public const int ProtocoloAtual = 1;
    public static IdentidadeNetplay Criar(ConfiguracaoUsuario c)
    {
        string relevante = JsonSerializer.Serialize(new { c.Video.Proporcao, c.Video.EscalaInteira, c.Online.AtrasoEntrada });
        return new IdentidadeNetplay(ProtocoloAtual, "SLUS-00433", typeof(IdentidadeNetplay).Assembly.GetName().Version?.ToString() ?? "0", Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(relevante))));
    }

    public string? Incompatibilidade(IdentidadeNetplay outra)
    {
        if (Protocolo != outra.Protocolo) return "Versão do protocolo incompatível.";
        if (!string.Equals(Jogo, outra.Jogo, StringComparison.Ordinal)) return "Versão do jogo incompatível.";
        if (!string.Equals(Versao, outra.Versao, StringComparison.Ordinal)) return "Versão do aplicativo incompatível.";
        if (!string.Equals(Configuracao, outra.Configuracao, StringComparison.Ordinal)) return "Configuração determinística incompatível.";
        return null;
    }
}

public enum TipoPacoteNetplay : byte { Ola, Pronto, Entrada, Confirmacao, Encerrar }
public sealed record PacoteNetplay(TipoPacoteNetplay Tipo, long Quadro = 0, ushort Entrada = 0, ulong Hash = 0, IdentidadeNetplay? Identidade = null);

public static class CodecNetplay
{
    public const int MaximoBytes = 2048;
    public static byte[] Codificar(PacoteNetplay pacote)
    {
        byte[] dados = JsonSerializer.SerializeToUtf8Bytes(pacote);
        if (dados.Length > MaximoBytes) throw new InvalidDataException("Pacote netplay excede o limite.");
        return dados;
    }
    public static PacoteNetplay Decodificar(ReadOnlySpan<byte> dados)
    {
        if (dados.Length is 0 or > MaximoBytes) throw new InvalidDataException("Tamanho de pacote netplay inválido.");
        return JsonSerializer.Deserialize<PacoteNetplay>(dados) ?? throw new InvalidDataException("Pacote netplay inválido.");
    }
}

public sealed class BufferLockstep
{
    private readonly SortedDictionary<long, ushort> _locais = new();
    private readonly SortedDictionary<long, (ushort Entrada, ulong Hash)> _remotas = new();
    public int Atraso { get; }
    public long UltimaConfirmacao { get; private set; } = -1;
    public string? Dessincronizacao { get; private set; }

    public BufferLockstep(int atraso) => Atraso = Math.Clamp(atraso, 0, 12);
    public long AgendarLocal(long quadroAtual, ushort entrada) { long quadro = quadroAtual + Atraso; _locais[quadro] = entrada; return quadro; }
    public void ReceberRemota(long quadro, ushort entrada, ulong hash) => _remotas[quadro] = (entrada, hash);

    public bool TentarConsumir(long quadro, ulong hashLocalAnterior, out ushort local, out ushort remota)
    {
        local = remota = 0;
        if (!_locais.TryGetValue(quadro, out local) || !_remotas.TryGetValue(quadro, out var recebida)) return false;
        remota = recebida.Entrada;
        if (quadro > 0 && recebida.Hash != hashLocalAnterior) Dessincronizacao = $"Dessincronização no quadro {quadro - 1}: local {hashLocalAnterior:X16}, remoto {recebida.Hash:X16}.";
        _locais.Remove(quadro); _remotas.Remove(quadro); UltimaConfirmacao = quadro; return true;
    }
}

public enum EstadoNetplay { AguardandoHandshake, Pronto, EmJogo, Encerrado, Falha }

public sealed class SessaoNetplay
{
    public IdentidadeNetplay Identidade { get; }
    public BufferLockstep Entradas { get; }
    public EstadoNetplay Estado { get; private set; } = EstadoNetplay.AguardandoHandshake;
    public string Mensagem { get; private set; } = "Aguardando handshake.";
    public long QuadroConfirmado { get; private set; } = -1;

    public SessaoNetplay(IdentidadeNetplay identidade, int atraso) { Identidade = identidade; Entradas = new BufferLockstep(atraso); }

    public PacoteNetplay CriarOla() => new(TipoPacoteNetplay.Ola, Identidade: Identidade);
    public PacoteNetplay CriarEntrada(long quadro, ushort entrada, ulong hash) => new(TipoPacoteNetplay.Entrada, quadro, entrada, hash);
    public PacoteNetplay CriarEncerramento() => new(TipoPacoteNetplay.Encerrar);

    public PacoteNetplay? Processar(PacoteNetplay pacote)
    {
        if (Estado is EstadoNetplay.Encerrado or EstadoNetplay.Falha) return null;
        switch (pacote.Tipo)
        {
            case TipoPacoteNetplay.Ola:
                string? erro = pacote.Identidade == null ? "Handshake sem identidade." : Identidade.Incompatibilidade(pacote.Identidade);
                if (erro != null) { Estado = EstadoNetplay.Falha; Mensagem = erro; return CriarEncerramento(); }
                Estado = EstadoNetplay.Pronto; Mensagem = "Pares compatíveis; início sincronizado."; return new PacoteNetplay(TipoPacoteNetplay.Pronto);
            case TipoPacoteNetplay.Pronto:
                Estado = EstadoNetplay.EmJogo; Mensagem = "Sessão em andamento."; break;
            case TipoPacoteNetplay.Entrada:
                Estado = EstadoNetplay.EmJogo; Entradas.ReceberRemota(pacote.Quadro, pacote.Entrada, pacote.Hash); return new PacoteNetplay(TipoPacoteNetplay.Confirmacao, pacote.Quadro);
            case TipoPacoteNetplay.Confirmacao:
                QuadroConfirmado = Math.Max(QuadroConfirmado, pacote.Quadro); break;
            case TipoPacoteNetplay.Encerrar:
                Estado = EstadoNetplay.Encerrado; Mensagem = "Sessão encerrada pelo par."; break;
        }
        return null;
    }
}

public sealed class TransporteNetplayUdp : IDisposable
{
    private readonly UdpClient _udp;
    public IPEndPoint Local => (IPEndPoint)_udp.Client.LocalEndPoint!;
    public TransporteNetplayUdp(int porta = 0) => _udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, porta));
    public Task EnviarAsync(PacoteNetplay pacote, IPEndPoint destino, CancellationToken ct = default) => _udp.SendAsync(CodecNetplay.Codificar(pacote), destino, ct).AsTask();
    public async Task<(PacoteNetplay Pacote, IPEndPoint Origem)> ReceberAsync(TimeSpan timeout, CancellationToken ct = default)
    {
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct); limite.CancelAfter(timeout);
        UdpReceiveResult recebido = await _udp.ReceiveAsync(limite.Token).ConfigureAwait(false);
        return (CodecNetplay.Decodificar(recebido.Buffer), recebido.RemoteEndPoint);
    }
    public void Dispose() => _udp.Dispose();
}

public static class HashNetplay
{
    public static ulong Atualizar(ulong estado, long quadro, ushort p1, ushort p2)
    {
        const ulong primo = 1099511628211;
        estado = (estado ^ (ulong)quadro) * primo; estado = (estado ^ p1) * primo; return (estado ^ p2) * primo;
    }
}
