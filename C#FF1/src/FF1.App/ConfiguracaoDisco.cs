#nullable enable
// T13.3 — A imagem do disco escolhida pelo jogador e a validação mostrada no launcher.
using FF1.Psx.Cd;

namespace FF1.App;

public sealed class ConfiguracaoDisco
{
    /// <summary>Caminho do .cue (ou .bin) do Fighting Force do jogador. Vazio = ainda não escolhido.</summary>
    public string Caminho { get; set; } = string.Empty;

    public void Normalizar()
    {
        Caminho = string.IsNullOrWhiteSpace(Caminho) ? string.Empty : Path.GetFullPath(Caminho.Trim().Trim('"'));
    }
}

public enum EstadoDisco { NaoEscolhido, Valido, ValidoSemMusica, Incompativel }

public sealed record ResultadoDisco(EstadoDisco Estado, string Mensagem)
{
    public bool PodeJogar => Estado is EstadoDisco.Valido or EstadoDisco.ValidoSemMusica;
}

public static class ValidadorDisco
{
    /// <summary>Faixas de música do disco original: o .cue da fase 1 tem 27 faixas (dados + 26 de áudio).</summary>
    public const int FaixasDeAudioOriginais = 26;

    private static (string Caminho, DateTime Data, long Tamanho, ResultadoDisco Resultado)? _ultimo;

    /// <summary>Abre a imagem e confere o GAME.EXE dentro dela (T13.1/T13.2). Nunca lança exceção.</summary>
    public static ResultadoDisco Validar(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho))
            return new(EstadoDisco.NaoEscolhido, "Escolha a imagem do disco do Fighting Force (.cue ou .bin).");
        string completo = Path.GetFullPath(caminho);
        if (!File.Exists(completo))
            return new(EstadoDisco.Incompativel, $"Arquivo não encontrado: {completo}");
        var info = new FileInfo(completo);
        if (_ultimo is { } u && u.Caminho == completo && u.Data == info.LastWriteTimeUtc && u.Tamanho == info.Length)
            return u.Resultado;

        ResultadoDisco resultado;
        try
        {
            using ImagemCd imagem = ImagemCd.AbrirImagem(completo);
            DiscoJogo.LerGameExe(imagem);
            resultado = imagem.FaixasDeAudio switch
            {
                0 => new(EstadoDisco.ValidoSemMusica, "Fighting Force (EUA) reconhecido, mas sem as faixas de música: o jogo roda sem música."),
                < FaixasDeAudioOriginais => new(EstadoDisco.ValidoSemMusica,
                    $"Fighting Force (EUA) reconhecido, mas com {imagem.FaixasDeAudio} de {FaixasDeAudioOriginais} faixas de música."),
                _ => new(EstadoDisco.Valido, "Fighting Force (EUA, SLUS-00433) reconhecido, com música."),
            };
        }
        catch (DiscoNaoSuportadoException ex) { resultado = new(EstadoDisco.Incompativel, ex.Message); }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        {
            resultado = new(EstadoDisco.Incompativel, $"Não foi possível ler a imagem: {ex.Message}");
        }
        _ultimo = (completo, info.LastWriteTimeUtc, info.Length, resultado);
        return resultado;
    }
}
