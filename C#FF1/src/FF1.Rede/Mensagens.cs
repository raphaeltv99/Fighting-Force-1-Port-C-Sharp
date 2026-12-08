// T14.1 — Mensagens do jogo online (JSON pequeno sobre WebSocket).
// Só entradas (botões), hashes, códigos de sala, a identidade da versão e (Fase 18) o cartão de memória da campanha
// viajam: nada do jogo em si.
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FF1.Rede;

public static class Protocolo
{
    /// <summary>Muda quando o formato das mensagens ou a regra do lockstep mudam.</summary>
    /// <remarks>2: campanhas (Fase 18): código de 8 letras, saves guardados no servidor e cartão no pareamento.</remarks>
    public const int Versao = 2;
    /// <summary>Caminho do WebSocket no servidor (wss://ff1.raphaeldev.tech/sala).</summary>
    public const string CaminhoSala = "/sala";
    public const string CaminhoSaude = "/saude";
    public const string EnderecoPadrao = "wss://ff1.raphaeldev.tech/sala";
    /// <summary>Maior mensagem aceita: um cartão de 8 KB em base64 (≈ 11 KB) cabe com folga.</summary>
    public const int TamanhoMaximoMensagem = 16384;
    /// <summary>Tamanho do arquivo de save do jogo no cartão (BASLUS-00433, um bloco).</summary>
    public const int TamanhoSave = 0x2000;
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
    /// <summary>Fase 18: a sala desta campanha já está aberta esperando (o launcher oferece conectar).</summary>
    SalaOcupada,
    /// <summary>Fase 18: save inválido (tamanho ou cabeçalho) ou que não existe na campanha.</summary>
    SaveInvalido,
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
[JsonDerivedType(typeof(AbrirCampanha), "abrirCampanha")]
[JsonDerivedType(typeof(Campanha), "campanha")]
[JsonDerivedType(typeof(EnviarSave), "enviarSave")]
[JsonDerivedType(typeof(BaixarSave), "baixarSave")]
[JsonDerivedType(typeof(SaveBaixado), "saveBaixado")]
[JsonDerivedType(typeof(SaveFeito), "saveFeito")]
[JsonDerivedType(typeof(SaveGuardado), "saveGuardado")]
public abstract record Mensagem;

/// <summary>Cliente → servidor: abre a sala da campanha (aberta antes nesta conexão com AbrirCampanha); quem cria
/// é o jogador 1. Save: o id do save da campanha com que a partida começa; null começa do início (cartão vazio).</summary>
public sealed record CriarSala(ModoSala Modo, Identidade Identidade, string? Codigo = null, string? Save = null) : Mensagem;
/// <summary>Servidor → criador: o código para passar ao outro jogador. ExpiraEm: segundos até a sala sem o
/// segundo jogador expirar (ausente nos servidores antigos; o cliente usa 10 min).</summary>
public sealed record SalaCriada(string Codigo, ModoSala Modo, int? ExpiraEm = null) : Mensagem;
/// <summary>Cliente → servidor: entra numa sala pelo código; quem entra é o jogador 2.</summary>
public sealed record EntrarSala(string Codigo, Identidade Identidade) : Mensagem;
/// <summary>Servidor → os dois: sala completa. Os dois começam do boot com o mesmo atraso, o mesmo modo e o mesmo
/// cartão (Cartao: o save escolhido em base64; null = cartão vazio).</summary>
public sealed record Pareado(int Jogador, int Atraso, ModoSala Modo, string? Cartao = null) : Mensagem;
/// <summary>Os botões do remetente nos quadros Inicio, Inicio+1, ... e até onde ele já recebeu os do outro.</summary>
public sealed record Entradas(long Inicio, ushort[] Botoes, long Recebido) : Mensagem;
/// <summary>Hash da RAM no quadro (o servidor compara os dois lados).</summary>
public sealed record HashQuadro(long Quadro, uint Valor) : Mensagem;
public sealed record Ping(long Marca) : Mensagem;
public sealed record Pong(long Marca) : Mensagem;
public sealed record Saida(string? Motivo) : Mensagem;
public sealed record Erro(CodigoErro Codigo, string Texto) : Mensagem;

/// <summary>Um save guardado na campanha. Fase e Jogadores são os bytes +0 e +1 dos dados do save (offset 0x200 do
/// arquivo); Origem: "partida" (gravado no jogo online) ou "enviado" (mandado do PC de alguém).</summary>
public sealed record InfoSave(string Id, DateTime Data, int Fase, int Jogadores, string Origem);

/// <summary>Cliente → servidor: abre a campanha do código; Codigo null cria uma campanha nova (código novo).</summary>
public sealed record AbrirCampanha(string? Codigo, Identidade Identidade) : Mensagem;
/// <summary>Servidor → cliente: a campanha aberta. Saves do mais novo para o mais antigo. ExpiraEm: quando os saves
/// serão apagados se ninguém jogar até lá. SalaAberta: alguém já abriu a sala e espera o segundo jogador.
/// Expirou: os saves foram apagados por falta de partidas (o código continua da mesma dupla).</summary>
public sealed record Campanha(string Codigo, InfoSave[] Saves, DateTime ExpiraEm, bool Nova, bool SalaAberta, bool Expirou) : Mensagem;
/// <summary>Cliente → servidor: guarda na campanha aberta um save do PC (Dados: o arquivo inteiro em base64).</summary>
public sealed record EnviarSave(string Dados) : Mensagem;
/// <summary>Cliente → servidor: pede uma cópia do save da campanha aberta.</summary>
public sealed record BaixarSave(string Save) : Mensagem;
public sealed record SaveBaixado(InfoSave Save, string Dados) : Mensagem;
/// <summary>Os dois → servidor, durante a partida: o jogo gravou o cartão. Hash: SHA-256 (hex) do arquivo; o
/// jogador 1 manda também os Dados (base64). O servidor só guarda quando os dois hashes chegam iguais.</summary>
public sealed record SaveFeito(string Hash, string? Dados = null) : Mensagem;
/// <summary>Servidor → os dois: o save da partida foi guardado na campanha.</summary>
public sealed record SaveGuardado(InfoSave Save) : Mensagem;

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
