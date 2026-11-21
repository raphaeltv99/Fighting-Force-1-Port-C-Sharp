#nullable enable
// T13.1 — Identificação do disco e leitura do GAME.EXE de dentro da imagem.
// O GAME.EXE é um arquivo do CD (ISO9660, LBA 1085, 727040 bytes). No modo nativo o código dele não roda;
// o boot copia o arquivo para a RAM pelos dados iniciais (tabelas, textos, ponteiros), como o PS1 faz.
// O MD5 é o registrado na extração da fase 1 (01_FATOS_VERIFICADOS.md): o porte vale só para SLUS-00433.
using System.Security.Cryptography;

namespace FF1.Psx.Cd;

public sealed class DiscoNaoSuportadoException(string mensagem) : Exception(mensagem);

public static class DiscoJogo
{
    public const string CaminhoGameExe = "\\GAME.EXE;1";
    public const string Md5GameExe = "710d16162394c279cc45496a09bf8523";

    /// <summary>Lê e confere o GAME.EXE da imagem. Versão errada ou disco de outro jogo: mensagem clara.</summary>
    public static byte[] LerGameExe(ImagemCd imagem)
    {
        ArgumentNullException.ThrowIfNull(imagem);
        Iso9660 iso;
        try { iso = new Iso9660(imagem); }
        catch (InvalidDataException ex)
        {
            FF1.Runtime.Log.Info($"Imagem sem sistema de arquivos ISO9660: {ex.Message}");
            throw new DiscoNaoSuportadoException("Este arquivo não é a imagem de um CD de PS1 (não tem o sistema de arquivos do disco).");
        }
        if (!iso.Arquivos.ContainsKey(CaminhoGameExe))
            throw new DiscoNaoSuportadoException("Este disco não é o Fighting Force (não há GAME.EXE).");
        byte[] exe = iso.LerArquivo(CaminhoGameExe);
        ConferirGameExe(exe);
        return exe;
    }

    public static void ConferirGameExe(byte[] exe)
    {
        ArgumentNullException.ThrowIfNull(exe);
        string md5 = Convert.ToHexString(MD5.HashData(exe)).ToLowerInvariant();
        if (md5 != Md5GameExe)
            throw new DiscoNaoSuportadoException(
                $"Versão do disco não suportada (GAME.EXE com MD5 {md5}). O porte usa o Fighting Force dos EUA, SLUS-00433.");
    }
}
