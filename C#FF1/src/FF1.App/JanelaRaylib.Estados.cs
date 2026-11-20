#nullable enable
// T12.4 — teclas de save state e mensagem na tela (só apresentação; ver FF1.Psx/EstadosSalvos.cs).
using FF1.Psx;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace FF1.App;

public sealed partial class JanelaRaylib
{
    private ConfiguracaoSaves? _saves;
    private string? _mensagem;
    private double _mensagemAte;

    /// <summary>Liga as teclas de save state (salvar, carregar, espaço anterior/próximo).</summary>
    public void ConfigurarEstados(ConfiguracaoSaves saves) => _saves = saves;

    public void MostrarMensagem(string mensagem)
    {
        _mensagem = mensagem;
        _mensagemAte = GetTime() + 2.5;
    }

    private void ProcessarTeclasEstados()
    {
        if (_saves == null || !EstadosSalvos.Habilitado) return;
        if (IsKeyPressed(Tecla(_saves.TeclaEspacoAnterior)) || IsKeyPressed(Tecla(_saves.TeclaProximoEspaco)))
        {
            int passo = IsKeyPressed(Tecla(_saves.TeclaProximoEspaco)) ? 1 : -1;
            int n = ConfiguracaoSaves.EspacosEstado;
            _saves.EspacoEstado = (_saves.EspacoEstado - 1 + passo + n) % n + 1;
            bool existe = File.Exists(_saves.CaminhoEstado(_saves.EspacoEstado));
            MostrarMensagem($"Espaço de estado {_saves.EspacoEstado}{(existe ? "" : " (vazio)")}");
        }
        if (IsKeyPressed(Tecla(_saves.TeclaSalvarEstado)))
            EstadosSalvos.Pedir(TipoPedidoEstado.Salvar, _saves.CaminhoEstado(_saves.EspacoEstado));
        else if (IsKeyPressed(Tecla(_saves.TeclaCarregarEstado)))
            EstadosSalvos.Pedir(TipoPedidoEstado.Carregar, _saves.CaminhoEstado(_saves.EspacoEstado));
    }

    private static KeyboardKey Tecla(string nome) =>
        Enum.TryParse(nome, true, out KeyboardKey tecla) ? tecla : KeyboardKey.Null;

    private void DesenharMensagem()
    {
        if (_mensagem == null) return;
        if (GetTime() > _mensagemAte) { _mensagem = null; return; }
        // A fonte padrão do Raylib só tem ASCII: tira os acentos.
        string texto = new string(_mensagem.Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray());
        int tamanho = Math.Max(16, GetScreenHeight() / 36);
        int largura = MeasureText(texto, tamanho);
        DrawRectangle(12, 12, largura + 20, tamanho + 14, new Color(0, 0, 0, 170));
        DrawText(texto, 22, 19, tamanho, Color.White);
    }
}
