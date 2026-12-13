#nullable enable
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

/// <summary>
/// O Raylib guarda as opções de janela (SetConfigFlags faz OU com as anteriores) e não as zera no CloseWindow.
/// Sem limpar, a tela cheia do jogo voltava junto no launcher, que abria em tela cheia a 1280×720.
/// </summary>
internal static class EstadoJanela
{
    /// <summary>Chamar logo antes de CloseWindow: sai da tela cheia/sem borda e desfaz as opções que dá para desfazer.</summary>
    public static void LimparAntesDeFechar()
    {
        if (!IsWindowReady()) return;
        if (IsWindowFullscreen()) ToggleFullscreen();
        if (IsWindowState(ConfigFlags.BorderlessWindowMode)) ToggleBorderlessWindowed();
        ClearWindowState(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
    }

    private static bool _focadaAntes = true;

    /// <summary>
    /// Por quadro. O Raylib desliga o "minimizar ao perder o foco" do GLFW; na tela cheia exclusiva a janela
    /// ficava por cima de tudo e não dava para usar outros programas. Ao perder o foco (Alt+Tab, tecla Windows),
    /// minimiza; ao voltar, o Windows a restaura em tela cheia.
    /// </summary>
    public static void MinimizarAoPerderFocoEmTelaCheia()
    {
        bool focada = IsWindowFocused();
        if (_focadaAntes && !focada && IsWindowFullscreen() && !IsWindowMinimized()) MinimizeWindow();
        _focadaAntes = focada;
    }
}
