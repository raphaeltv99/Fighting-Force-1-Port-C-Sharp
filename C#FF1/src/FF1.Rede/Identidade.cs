// T14.1 — Identidade de quem joga, códigos de sala e catálogo das opções que alteram a RAM.
using System.Security.Cryptography;

namespace FF1.Rede;

/// <summary>Tudo que precisa ser igual nos dois lados para a simulação dar a mesma RAM.</summary>
/// <param name="Programa">Versão do programa (o commit do código); jogos de versões diferentes podem divergir.</param>
/// <param name="Jogo">SHA-256 (hex) do GAME.EXE lido do disco do jogador.</param>
/// <param name="Nome">Fase 18: o nome que o jogador escreveu no launcher (opcional), só para o painel do servidor.
/// Não entra na conferência de compatibilidade.</param>
public sealed record Identidade(int Protocolo, string Programa, string Jogo, string? Nome = null)
{
    /// <summary>Nome limpo para guardar e mostrar: sem controles, no máximo 24 caracteres; vazio vira "Jogador".</summary>
    public static string NomeExibido(string? nome)
    {
        string limpo = new string((nome ?? "").Where(c => !char.IsControl(c) && c != '<' && c != '>').ToArray()).Trim();
        if (limpo.Length > 24) limpo = limpo[..24].Trim();
        return limpo.Length == 0 ? "Jogador" : limpo;
    }

    /// <summary>Em português, o que impede os dois de jogarem juntos; null se forem compatíveis.</summary>
    public string? Incompatibilidade(Identidade outra)
    {
        ArgumentNullException.ThrowIfNull(outra);
        if (Protocolo != outra.Protocolo)
            return $"Versões de protocolo diferentes ({Protocolo} e {outra.Protocolo}): atualizem o programa.";
        if (!string.Equals(Programa, outra.Programa, StringComparison.Ordinal))
            return $"Versões do programa diferentes ({Programa} e {outra.Programa}): os dois precisam da mesma versão.";
        if (!string.Equals(Jogo, outra.Jogo, StringComparison.OrdinalIgnoreCase))
            return "Discos diferentes: os dois precisam do Fighting Force americano (SLUS-00433), em imagens com as mesmas faixas (por exemplo, as duas com as músicas).";
        return null;
    }
}

public static class CodigoSala
{
    /// <summary>Sem 0/O, 1/I/L: fácil de ditar e de digitar.</summary>
    public const string Alfabeto = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    /// <summary>Fase 18: 8 letras (31^8 ≈ 850 bilhões): o código é a chave da campanha e dos saves no servidor.</summary>
    public const int Tamanho = 8;

    /// <summary>Como mostrar e ditar: dois grupos de 4 (K7P2-XM4Q).</summary>
    public static string Formatar(string codigo) =>
        codigo is { Length: Tamanho } ? codigo[..4] + "-" + codigo[4..] : codigo;

    public static string Gerar()
    {
        Span<char> codigo = stackalloc char[Tamanho];
        for (int i = 0; i < Tamanho; i++) codigo[i] = Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)];
        return new string(codigo);
    }

    /// <summary>Aceita o que a pessoa digitou ou colou: maiúsculas, sem espaços nem traços; O→0 não vale (não existe).</summary>
    public static string Normalizar(string? texto) =>
        new((texto ?? string.Empty).ToUpperInvariant().Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());

    public static bool Valido(string? codigo) =>
        codigo is { Length: Tamanho } && codigo.All(c => Alfabeto.Contains(c));
}

/// <summary>Uma opção que altera a RAM do jogo (camada de PC). No modo Clássico fica desligada nos dois; no
/// Modificado, ligada nos dois.</summary>
/// <param name="CamposCamadaPc">Propriedades de FF1.Runtime.CamadaPc que esta opção controla.</param>
public sealed record OpcaoQueAlteraRam(string Nome, string Descricao, string[] CamposCamadaPc);

/// <summary>Catálogo único das opções que alteram a RAM. Toda opção nova que mexa na RAM entra aqui (um teste
/// confere que nenhuma propriedade de CamadaPc fica de fora sem estar marcada como só apresentação).</summary>
public static class OpcoesDaSala
{
    public static readonly OpcaoQueAlteraRam[] QueAlteramRam =
    {
        new("Widescreen", "Projeção Hor+ no GTE e buffers de pacotes na RAM extra (T12.7).",
            new[] { "Widescreen", "BuffersPacotesNaRamExtra" }),
    };

    /// <summary>Propriedades de CamadaPc que só mudam a apresentação (livres para cada jogador).</summary>
    public static readonly string[] SoApresentacao = { "Interpolar60" };

    public static bool Ligadas(ModoSala modo) => modo == ModoSala.Modificado;
}

/// <summary>Fase 18: o arquivo de save do jogo no cartão (BASLUS-00433, 0x2000 bytes). O cabeçalho do cartão começa
/// com "SC"; os dados da partida ficam em +0x200 (FUN_80068850 / do_memorycard_load): +0 fase, +1 jogadores.</summary>
public static class ArquivoSave
{
    public const string Nome = "BASLUS-00433";
    public const int InicioDados = 0x200;

    /// <summary>Em português, por que não é um save do jogo; null se for.</summary>
    public static string? Problema(ReadOnlySpan<byte> dados)
    {
        if (dados.Length != Protocolo.TamanhoSave)
            return $"O save do Fighting Force tem {Protocolo.TamanhoSave} bytes; este tem {dados.Length}.";
        if (dados[0] != (byte)'S' || dados[1] != (byte)'C')
            return "O arquivo não é um save de cartão de memória do PlayStation.";
        if (dados[InicioDados + 1] is not (1 or 2))
            return "O save não tem uma partida gravada (quantidade de jogadores inválida).";
        return null;
    }

    public static int Fase(ReadOnlySpan<byte> dados) => dados[InicioDados];
    public static int Jogadores(ReadOnlySpan<byte> dados) => dados[InicioDados + 1];
    public static string Hash(ReadOnlySpan<byte> dados) => Convert.ToHexString(SHA256.HashData(dados));

    /// <summary>Base64 de um save (com a validação); devolve null e o motivo se não servir.</summary>
    public static byte[]? DeBase64(string? texto, out string? problema)
    {
        problema = null;
        if (string.IsNullOrEmpty(texto) || texto.Length > (Protocolo.TamanhoSave + 2) / 3 * 4)
        {
            problema = "Save ausente ou grande demais.";
            return null;
        }
        byte[] dados;
        try { dados = Convert.FromBase64String(texto); }
        catch (FormatException) { problema = "Save em formato inválido."; return null; }
        problema = Problema(dados);
        return problema == null ? dados : null;
    }
}
