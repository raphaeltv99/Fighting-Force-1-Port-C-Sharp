// T14.1 — Identidade de quem joga, códigos de sala e catálogo das opções que alteram a RAM.
using System.Security.Cryptography;

namespace FF1.Rede;

/// <summary>Tudo que precisa ser igual nos dois lados para a simulação dar a mesma RAM.</summary>
/// <param name="Programa">Versão do programa (o commit do código); jogos de versões diferentes podem divergir.</param>
/// <param name="Jogo">SHA-256 (hex) do GAME.EXE lido do disco do jogador.</param>
public sealed record Identidade(int Protocolo, string Programa, string Jogo)
{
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
    public const int Tamanho = 5;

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
