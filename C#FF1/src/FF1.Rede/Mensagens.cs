// T14.1 — Mensagens do jogo online (JSON pequeno sobre WebSocket).
// Só entradas (botões), hashes de 32 bits, códigos de sala e a identidade da versão viajam: nada do jogo.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FF1.Rede;

public static class Protocolo
{
    /// <summary>Muda quando o formato das mensagens ou a regra do lockstep mudam.</summary>
    public const int Versao = 1;
    /// <summary>Caminho do WebSocket no servidor (wss://ff1.signa-app.net/sala).</summary>
    public const string CaminhoSala = "/sala";
    public const string CaminhoSaude = "/saude";
    public const string EnderecoPadrao = "wss://ff1.signa-app.net/sala";
    /// <summary>Maior mensagem aceita (um lote de entradas de 512 quadros cabe com folga).</summary>
    public const int TamanhoMaximoMensagem = 8192;
    /// <summary>Maior lote de entradas numa mensagem.</summary>
    public const int MaximoQuadrosPorLote = 512;
}

public enum ModoSala
{
    /// <summary>Como na época: nenhuma opção que altera a RAM.</summary>
    Classico,
    /// <summary>Com as opções que alteram a RAM ligadas iguais nos dois (ver OpcoesDaSala).</summary>
    Modificado,
}

public enum CodigoErro
{
    Protocolo,
    SalaNaoExiste,
    SalaCheia,
    Incompativel,
    Dessincronia,
    Limite,
    Expirada,
    OutroSaiu,
    ServidorCheio,
}

[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(CriarSala), "criar")]
[JsonDerivedType(typeof(SalaCriada), "criada")]
[JsonDerivedType(typeof(EntrarSala), "entrar")]
[JsonDerivedType(typeof(Pareado), "pareado")]
[JsonDerivedType(typeof(Entradas), "entradas")]
[JsonDerivedType(typeof(HashQuadro), "hash")]
[JsonDerivedType(typeof(Ping), "ping")]
[JsonDerivedType(typeof(Pong), "pong")]
[JsonDerivedType(typeof(Saida), "saida")]
[JsonDerivedType(typeof(Erro), "erro")]
public abstract record Mensagem;

/// <summary>Cliente → servidor: cria uma sala; quem cria é o jogador 1.</summary>
public sealed record CriarSala(ModoSala Modo, Identidade Identidade) : Mensagem;
/// <summary>Servidor → criador: o código para passar ao outro jogador. ExpiraEm: segundos até a sala sem o
/// segundo jogador expirar (ausente nos servidores antigos; o cliente usa 10 min).</summary>
public sealed record SalaCriada(string Codigo, ModoSala Modo, int? ExpiraEm = null) : Mensagem;
/// <summary>Cliente → servidor: entra numa sala pelo código; quem entra é o jogador 2.</summary>
public sealed record EntrarSala(string Codigo, Identidade Identidade) : Mensagem;
/// <summary>Servidor → os dois: sala completa. Os dois começam do boot com o mesmo atraso e o mesmo modo.</summary>
public sealed record Pareado(int Jogador, int Atraso, ModoSala Modo) : Mensagem;
/// <summary>Os botões do remetente nos quadros Inicio, Inicio+1, ... e até onde ele já recebeu os do outro.</summary>
public sealed record Entradas(long Inicio, ushort[] Botoes, long Recebido) : Mensagem;
/// <summary>Hash da RAM no quadro (o servidor compara os dois lados).</summary>
public sealed record HashQuadro(long Quadro, uint Valor) : Mensagem;
public sealed record Ping(long Marca) : Mensagem;
public sealed record Pong(long Marca) : Mensagem;
public sealed record Saida(string? Motivo) : Mensagem;
public sealed record Erro(CodigoErro Codigo, string Texto) : Mensagem;

public static class CodecMensagens
{
    private static readonly JsonSerializerOptions Opcoes = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static byte[] Codificar(Mensagem mensagem)
    {
        ArgumentNullException.ThrowIfNull(mensagem);
        byte[] dados = JsonSerializer.SerializeToUtf8Bytes(mensagem, Opcoes);
        if (dados.Length > Protocolo.TamanhoMaximoMensagem)
            throw new InvalidDataException($"Mensagem de {dados.Length} bytes excede o limite de {Protocolo.TamanhoMaximoMensagem}.");
        return dados;
    }

    /// <summary>Lê uma mensagem; qualquer coisa malformada vira InvalidDataException (nunca outra exceção).</summary>
    public static Mensagem Decodificar(ReadOnlySpan<byte> dados)
    {
        if (dados.Length is 0 || dados.Length > Protocolo.TamanhoMaximoMensagem)
            throw new InvalidDataException("Tamanho de mensagem inválido.");
        Mensagem? mensagem;
        try { mensagem = JsonSerializer.Deserialize<Mensagem>(dados, Opcoes); }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            throw new InvalidDataException($"Mensagem malformada: {ex.Message}");
        }
        if (mensagem is null) throw new InvalidDataException("Mensagem vazia.");
        if (mensagem is Entradas e && (e.Botoes is null || e.Botoes.Length > Protocolo.MaximoQuadrosPorLote || e.Inicio < 0))
            throw new InvalidDataException("Lote de entradas inválido.");
        return mensagem;
    }
}
