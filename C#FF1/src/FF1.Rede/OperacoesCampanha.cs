// Fase 18 — Operações curtas de campanha usadas pela tela do launcher: cada uma abre uma conexão, abre a campanha,
// faz o pedido e fecha. A lista de saves não precisa manter a conexão viva enquanto a pessoa escolhe.
namespace FF1.Rede;

/// <summary>Resultado de uma operação: Campanha (lista atualizada), o save baixado, ou o erro em português.</summary>
public sealed record ResultadoCampanha(Campanha? Campanha, string? Erro, CodigoErro? CodigoDoErro = null,
    SaveBaixado? Baixado = null);

public static class OperacoesCampanha
{
    private static readonly TimeSpan LimiteConexao = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan LimiteResposta = TimeSpan.FromSeconds(10);

    /// <summary>Abre a campanha do código (ou cria uma nova, com codigo null).</summary>
    public static Task<ResultadoCampanha> AbrirAsync(string endereco, string? codigo, Identidade identidade, CancellationToken ct = default) =>
        ExecutarAsync(endereco, codigo, identidade, null, ct);

    /// <summary>Guarda na campanha um save do PC; devolve a lista atualizada.</summary>
    public static Task<ResultadoCampanha> EnviarSaveAsync(string endereco, string codigo, Identidade identidade, byte[] dados, CancellationToken ct = default)
    {
        if (ArquivoSave.Problema(dados) is string problema) return Task.FromResult(new ResultadoCampanha(null, problema, CodigoErro.SaveInvalido));
        return ExecutarAsync(endereco, codigo, identidade, new EnviarSave(Convert.ToBase64String(dados)), ct);
    }

    /// <summary>Baixa uma cópia de um save da campanha.</summary>
    public static Task<ResultadoCampanha> BaixarSaveAsync(string endereco, string codigo, Identidade identidade, string save, CancellationToken ct = default) =>
        ExecutarAsync(endereco, codigo, identidade, new BaixarSave(save), ct);

    private static async Task<ResultadoCampanha> ExecutarAsync(string endereco, string? codigo, Identidade identidade, Mensagem? pedido, CancellationToken ct)
    {
        if (!EnderecoServidor.Valido(endereco))
            return new(null, "Endereço do servidor inválido: use wss://servidor/sala.");
        if (codigo != null && !CodigoSala.Valido(CodigoSala.Normalizar(codigo)))
            return new(null, $"Código inválido: são {CodigoSala.Tamanho} letras ou números (sem 0, O, 1, I ou L).", CodigoErro.SalaNaoExiste);
        ClienteSala cliente;
        try { cliente = await ClienteSala.ConectarAsync(new Uri(endereco.Trim()), LimiteConexao, ct).ConfigureAwait(false); }
        catch (ClienteSalaException ex) { return new(null, ex.Message); }
        await using (cliente.ConfigureAwait(false))
        {
            cliente.Enviar(new AbrirCampanha(codigo == null ? null : CodigoSala.Normalizar(codigo), identidade));
            Mensagem? resposta = await cliente.ReceberAsync(LimiteResposta, ct).ConfigureAwait(false);
            if (resposta is Erro erro) return new(null, erro.Texto, erro.Codigo);
            if (resposta is not Campanha campanha) return new(null, cliente.Falha ?? "O servidor não respondeu a tempo.");
            if (pedido == null) return new(campanha, null);

            cliente.Enviar(pedido);
            resposta = await cliente.ReceberAsync(LimiteResposta, ct).ConfigureAwait(false);
            cliente.Enviar(new Saida("pronto"));
            return resposta switch
            {
                Campanha nova => new(nova, null),
                SaveBaixado baixado => new(campanha, null, null, baixado),
                Erro e => new(campanha, e.Texto, e.Codigo),
                _ => new(campanha, cliente.Falha ?? "O servidor não respondeu a tempo."),
            };
        }
    }
}
