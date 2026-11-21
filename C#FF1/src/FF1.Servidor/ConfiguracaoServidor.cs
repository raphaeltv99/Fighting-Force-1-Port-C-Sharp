// T14.2 — Limites do servidor. Cada valor pode ser trocado por variável de ambiente no Coolify, por exemplo
// Servidor__MaxSalas=300 (o "__" separa a seção, padrão do ASP.NET Core).
namespace FF1.Servidor;

public sealed class ConfiguracaoServidor
{
    /// <summary>Salas abertas ao mesmo tempo no servidor inteiro.</summary>
    public int MaxSalas { get; set; } = 500;
    /// <summary>Salas abertas por um mesmo IP (criadas ou em jogo).</summary>
    public int MaxSalasPorIp { get; set; } = 4;
    /// <summary>Mensagens por segundo por conexão (o jogo manda ~60 lotes + hashes + pings).</summary>
    public int MensagensPorSegundo { get; set; } = 240;
    /// <summary>Atraso de entrada (quadros de 60 Hz) mandado aos dois no pareamento.</summary>
    public int AtrasoEntrada { get; set; } = 4;
    /// <summary>Sala criada e ainda sem o segundo jogador some depois disto.</summary>
    public TimeSpan ExpiracaoSalaSemPar { get; set; } = TimeSpan.FromMinutes(10);
    /// <summary>Conexão sem nenhuma mensagem cai depois disto (o jogo manda lotes e pings o tempo todo).</summary>
    public TimeSpan Inatividade { get; set; } = TimeSpan.FromSeconds(30);
}
