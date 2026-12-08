// T14.2 — Limites do servidor. Cada valor pode ser trocado por variável de ambiente no Coolify, por exemplo
// Servidor__MaxSalas=300 (o "__" separa a seção, padrão do ASP.NET Core).
namespace FF1.Servidor;

public sealed class ConfiguracaoServidor
{
    /// <summary>Salas abertas ao mesmo tempo no servidor inteiro.</summary>
    public int MaxSalas { get; set; } = 500;
    /// <summary>Salas abertas por um mesmo IP (criadas ou em jogo).</summary>
    public int MaxSalasPorIp { get; set; } = 4;
    /// <summary>Conexões WebSocket abertas ao mesmo tempo por um mesmo IP (cada launcher usa uma; deixa folga para casas com vários PCs).</summary>
    public int MaxConexoesPorIp { get; set; } = 8;
    /// <summary>Mensagens por segundo por conexão (o jogo manda ~60 lotes + hashes + pings).</summary>
    public int MensagensPorSegundo { get; set; } = 240;
    /// <summary>Atraso de entrada (quadros de 60 Hz) mandado aos dois no pareamento.</summary>
    public int AtrasoEntrada { get; set; } = 4;
    /// <summary>Sala criada e ainda sem o segundo jogador some depois disto.</summary>
    public TimeSpan ExpiracaoSalaSemPar { get; set; } = TimeSpan.FromMinutes(10);
    /// <summary>Conexão sem nenhuma mensagem cai depois disto (o jogo manda lotes e pings o tempo todo).</summary>
    public TimeSpan Inatividade { get; set; } = TimeSpan.FromSeconds(30);

    // Fase 18 — campanhas.
    /// <summary>Pasta das campanhas (no contêiner, /data, num volume persistente do Coolify). Vazio: "dados" ao lado do programa.</summary>
    public string PastaDados { get; set; } = string.Empty;
    /// <summary>Os saves de uma campanha são apagados depois disto sem partidas (pedido do usuário: 6 meses).</summary>
    public TimeSpan VidaSaves { get; set; } = TimeSpan.FromDays(183);
    /// <summary>Saves guardados por campanha (os mais antigos saem).</summary>
    public int SavesPorCampanha { get; set; } = 10;
    /// <summary>Códigos errados por IP dentro de JanelaTentativas antes de recusar.</summary>
    public int TentativasErradasPorIp { get; set; } = 10;
    public TimeSpan JanelaTentativas { get; set; } = TimeSpan.FromMinutes(10);
    /// <summary>Campanhas novas por IP em 24 horas.</summary>
    public int CampanhasNovasPorIpPorDia { get; set; } = 20;
    /// <summary>T18.8: senha do painel /painel (Servidor__SenhaPainel no Coolify). Vazia: o painel não existe.</summary>
    public string SenhaPainel { get; set; } = string.Empty;
    /// <summary>De quanto em quanto tempo a limpeza dos saves vencidos roda.</summary>
    public TimeSpan IntervaloLimpeza { get; set; } = TimeSpan.FromHours(24);
}
