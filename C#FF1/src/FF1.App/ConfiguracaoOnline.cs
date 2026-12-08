#nullable enable
using FF1.Rede;

namespace FF1.App;

/// <summary>T14.5: o que o launcher lembra do jogo online. O servidor padrão é o publicado (T14.3).</summary>
public sealed class ConfiguracaoOnline
{
    public string Servidor { get; set; } = Protocolo.EnderecoPadrao;
    /// <summary>Último modo escolhido em CRIAR SALA.</summary>
    public ModoSala UltimoModo { get; set; } = ModoSala.Classico;
    /// <summary>Último código digitado em ENTRAR NA SALA.</summary>
    public string UltimoCodigo { get; set; } = string.Empty;
    /// <summary>T18.8: o nome que aparece no painel do servidor (opcional; vazio aparece como "Jogador").</summary>
    public string Nome { get; set; } = string.Empty;
    public const int TamanhoMaximoNome = 24;
    /// <summary>Endereço padrão até 2026-12 (o domínio continua no ar enquanto houver pacotes antigos).</summary>
    public const string EnderecoPadraoAntigo = "wss://ff1.signa-app.net/sala";

    public void Normalizar()
    {
        Servidor = (Servidor ?? string.Empty).Trim();
        if (!EnderecoServidor.Valido(Servidor)) Servidor = Protocolo.EnderecoPadrao;
        // O servidor publicado mudou de domínio: quem guardou o endereço padrão antigo passa para o novo.
        if (string.Equals(Servidor, EnderecoPadraoAntigo, StringComparison.OrdinalIgnoreCase)) Servidor = Protocolo.EnderecoPadrao;
        // Fase 18: só salas CLÁSSICAS por enquanto; um Modificado salvo por uma versão anterior volta ao Clássico.
        UltimoModo = ModoSala.Classico;
        Nome = new string((Nome ?? "").Where(c => !char.IsControl(c)).ToArray()).Trim();
        if (Nome.Length > TamanhoMaximoNome) Nome = Nome[..TamanhoMaximoNome].Trim();
        UltimoCodigo = CodigoSala.Normalizar(UltimoCodigo);
        if (UltimoCodigo.Length > CodigoSala.Tamanho || !UltimoCodigo.All(c => CodigoSala.Alfabeto.Contains(c)))
            UltimoCodigo = string.Empty;
    }
}
