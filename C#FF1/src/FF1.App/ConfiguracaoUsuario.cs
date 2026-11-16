#nullable enable

namespace FF1.App;

public sealed class ConfiguracaoUsuario
{
    public const int VersaoAtual = 1;

    public int Versao { get; set; } = VersaoAtual;
    public string UltimaSecao { get; set; } = "Jogar";
    public bool ReduzirMovimento { get; set; }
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
