#nullable enable
// Botão PROCURAR da tela DISCO: a janela "Abrir arquivo" do sistema.
// No Windows, a do próprio Windows (comdlg32, sem WinForms); no Linux, a do zenity, se estiver instalado.
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace FF1.App;

public static class DialogoArquivo
{
    /// <summary>Abre a janela de escolher arquivo da imagem do disco numa thread à parte e devolve logo.
    /// A tarefa termina com o caminho escolhido (null se a pessoa cancelou) ou com 'Erro' quando a janela não
    /// existe neste sistema.</summary>
    /// <remarks>Quem chama continua o laço do Raylib (desenhando e processando eventos) enquanto espera.
    /// No Windows isso é obrigatório: a janela "Abrir" desabilita a janela dona e conversa com ela por
    /// mensagens; se a thread dona ficar parada esperando, as duas travam (era o travamento do PROCURAR).</remarks>
    public static Task<(string? Caminho, string? Erro)> IniciarEscolhaImagemDisco(string? pastaInicial, nint janelaDona)
    {
        var resultado = new TaskCompletionSource<(string?, string?)>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                if (OperatingSystem.IsWindows())
                    resultado.SetResult((Windows(pastaInicial, janelaDona), null));
                else
                {
                    string? caminho = Zenity(pastaInicial, out string? erro);
                    resultado.SetResult((caminho, erro));
                }
            }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                resultado.SetResult((null, "Não foi possível abrir a janela de procurar arquivos. Arraste o .cue para esta janela."));
            }
        })
        { IsBackground = true, Name = "Janela Abrir arquivo" };
        // A janela do Windows precisa de uma thread STA; a do Raylib não é.
        if (OperatingSystem.IsWindows()) thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return resultado.Task;
    }

    // ------------------------------------------------------------------ Windows

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct OpenFileName
    {
        public int lStructSize;
        public nint hwndOwner;
        public nint hInstance;
        public string lpstrFilter;
        public nint lpstrCustomFilter;
        public int nMaxCustFilter;
        public int nFilterIndex;
        public nint lpstrFile;
        public int nMaxFile;
        public nint lpstrFileTitle;
        public int nMaxFileTitle;
        public string? lpstrInitialDir;
        public string lpstrTitle;
        public int Flags;
        public short nFileOffset;
        public short nFileExtension;
        public string? lpstrDefExt;
        public nint lCustData;
        public nint lpfnHook;
        public nint lpTemplateName;
        public nint pvReserved;
        public int dwReserved;
        public int FlagsEx;
    }

    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool GetOpenFileNameW(ref OpenFileName ofn);

    private const int OFN_FILEMUSTEXIST = 0x00001000, OFN_PATHMUSTEXIST = 0x00000800, OFN_NOCHANGEDIR = 0x00000008, OFN_EXPLORER = 0x00080000;
    private const int TamanhoBuffer = 4096;

    private static string? Windows(string? pastaInicial, nint janelaDona)
    {
        nint buffer = Marshal.AllocHGlobal(TamanhoBuffer * 2);
        try
        {
            Marshal.WriteInt16(buffer, 0);
            var ofn = new OpenFileName
            {
                lStructSize = Marshal.SizeOf<OpenFileName>(),
                hwndOwner = janelaDona,
                lpstrFilter = "Imagem do disco (*.cue;*.bin;*.img;*.ecm)\0*.cue;*.bin;*.img;*.ecm\0Todos os arquivos (*.*)\0*.*\0\0",
                nFilterIndex = 1,
                lpstrFile = buffer,
                nMaxFile = TamanhoBuffer,
                lpstrInitialDir = pastaInicial,
                lpstrTitle = "Escolha a imagem do Fighting Force (.cue)",
                Flags = OFN_FILEMUSTEXIST | OFN_PATHMUSTEXIST | OFN_NOCHANGEDIR | OFN_EXPLORER,
            };
            string? escolhido = GetOpenFileNameW(ref ofn) ? Marshal.PtrToStringUni(buffer) : null;
            return string.IsNullOrWhiteSpace(escolhido) ? null : escolhido;
        }
        finally { Marshal.FreeHGlobal(buffer); }
    }

    // ------------------------------------------------------------------ Linux

    private static string? Zenity(string? pastaInicial, out string? erro)
    {
        erro = null;
        var inicio = new ProcessStartInfo("zenity")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string a in new[] { "--file-selection", "--title=Escolha a imagem do Fighting Force (.cue)",
                     "--file-filter=Imagem do disco | *.cue *.bin *.img *.ecm", "--file-filter=Todos | *" })
            inicio.ArgumentList.Add(a);
        if (!string.IsNullOrEmpty(pastaInicial)) inicio.ArgumentList.Add($"--filename={pastaInicial.TrimEnd('/')}/");
        try
        {
            using Process? processo = Process.Start(inicio);
            if (processo == null) throw new InvalidOperationException();
            string saida = processo.StandardOutput.ReadToEnd().Trim();
            processo.WaitForExit();
            return processo.ExitCode == 0 && saida.Length > 0 ? saida : null;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            erro = "Para procurar o arquivo neste sistema, instale o zenity, ou arraste o .cue para esta janela.";
            return null;
        }
    }
}
