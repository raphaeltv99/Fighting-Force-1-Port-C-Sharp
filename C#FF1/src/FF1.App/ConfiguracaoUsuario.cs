#nullable enable

namespace FF1.App;

public sealed class ConfiguracaoUsuario
{
    public const int VersaoAtual = 2;

    public int Versao { get; set; } = VersaoAtual;
    public string UltimaSecao { get; set; } = "Jogar";
    public bool ReduzirMovimento { get; set; }
    public bool AltoContraste { get; set; }
    public float EscalaInterface { get; set; } = 1f;
    public ConfiguracaoControles Controles { get; set; } = new();
    public ConfiguracaoVideo Video { get; set; } = new();
    public ConfiguracaoSaves Saves { get; set; } = new();
    public ConfiguracaoOnline Online { get; set; } = new();

    public void Normalizar()
    {
        if (Versao <= 0 || Versao > VersaoAtual)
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
    }
}
