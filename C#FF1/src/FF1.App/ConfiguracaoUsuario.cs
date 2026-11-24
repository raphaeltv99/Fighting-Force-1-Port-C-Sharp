#nullable enable

namespace FF1.App;

public sealed class ConfiguracaoUsuario
{
    public const int VersaoAtual = 4;

    public int Versao { get; set; } = VersaoAtual;
    public string UltimaSecao { get; set; } = "Jogar";
    public bool ReduzirMovimento { get; set; }
    public bool AltoContraste { get; set; }
    public float EscalaInterface { get; set; } = 1f;
    public ConfiguracaoControles Controles { get; set; } = new();
    public ConfiguracaoVideo Video { get; set; } = new();
    public ConfiguracaoSaves Saves { get; set; } = new();
    public ConfiguracaoOnline Online { get; set; } = new();
    /// <summary>T13.3: imagem do disco do jogador.</summary>
    public ConfiguracaoDisco Disco { get; set; } = new();

    public void Normalizar()
    {
        // Versão 3 (T12.6): o desenho ampliado passa a ser feito pela placa de vídeo por padrão.
        if (Versao is > 0 and < 3 && Video != null)
            Video.RenderizadorModerno = true;
        // Versão 4 (T15.2) acrescenta perfis calculados sobre os campos existentes. A migração não
        // sobrescreve escolhas individuais: a configuração antiga passa a aparecer como o perfil que
        // já corresponde aos campos ou como PERSONALIZADO.
        if (Versao <= 0 || Versao != VersaoAtual)
            Versao = VersaoAtual;
        if (string.IsNullOrWhiteSpace(UltimaSecao))
            UltimaSecao = "Jogar";
        EscalaInterface = Math.Clamp(EscalaInterface, 0.75f, 1.5f);
        Controles ??= new ConfiguracaoControles();
        Controles.Normalizar();
        Video ??= new ConfiguracaoVideo();
        Video.Normalizar();
        Saves ??= new ConfiguracaoSaves();
        Saves.Normalizar();
        Online ??= new ConfiguracaoOnline();
        Online.Normalizar();
        Disco ??= new ConfiguracaoDisco();
        Disco.Normalizar();
    }
}
