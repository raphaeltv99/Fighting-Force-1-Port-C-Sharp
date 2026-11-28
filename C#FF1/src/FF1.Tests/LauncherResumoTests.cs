using FF1.App;

namespace FF1.Tests;

public class LauncherResumoTests
{
    [Test]
    public void Resumo_do_menu_principal_segue_a_configuracao()
    {
        // O painel do menu principal mostrava textos fixos ("SAIDA: 1280 × 720", "FILTRO: NEAREST"...)
        // que não acompanhavam o que o jogador tinha escolhido.
        var c = new ConfiguracaoUsuario();
        c.Video.Largura = 1920;
        c.Video.Altura = 1080;
        c.Video.Modo = ModoTela.TelaCheia;
        c.Video.AplicarPerfil(PerfilGrafico.Moderno);
        c.Saves.PerfilAtivo = "Amigo";
        c.Saves.CartaoPorta2 = false;
        c.Saves.EstadosAtivos = true;
        c.Controles.Jogador2.Fonte = FonteEntrada.Teclado;

        string video = string.Join(" | ", LauncherRaylib.ResumoConfiguracao(3, c));
        Assert.That(video, Does.Contain("1920 x 1080").And.Contain("TELA CHEIA").And.Contain("MODERNO")
            .And.Contain("4x").And.Contain("FXAA"));

        c.Video.Filtro = FiltroVideo.Bilinear;
        Assert.That(string.Join(" | ", LauncherRaylib.ResumoConfiguracao(3, c)), Does.Contain("PERSONALIZADO").And.Contain("BILINEAR"));

        string saves = string.Join(" | ", LauncherRaylib.ResumoConfiguracao(4, c));
        Assert.That(saves, Does.Contain("AMIGO").And.Contain("CARTAO 2: DESATIVADO").And.Contain("SAVE STATES: ATIVOS"));

        Assert.That(LauncherRaylib.ResumoConfiguracao(2, c)[1], Is.EqualTo("JOGADOR 2: TECLADO"));
        Assert.That(string.Join(" | ", LauncherRaylib.ResumoConfiguracao(5, c)), Does.Contain("CLASSICO").And.Not.Contain("MODIFICADO"));
    }
}
