using FF1.Psx.Cd;
using NUnit.Framework;

namespace FF1.Tests;

// T13.1 — o GAME.EXE é lido de dentro da imagem do disco e conferido pelo MD5 (SLUS-00433).
public class DiscoJogoTests
{
    [Test]
    public void GAME_EXE_lido_da_imagem_e_identico_ao_extraido_na_fase_1()
    {
        using var imagem = new ImagemCd(CaminhoDisc01());
        byte[] doDisco = DiscoJogo.LerGameExe(imagem);
        Assert.That(doDisco, Is.EqualTo(File.ReadAllBytes(CarregadorExeTests.CaminhoGameExe())));
    }

    [Test]
    public void GAME_EXE_de_outra_versao_e_recusado_com_mensagem_clara()
    {
        byte[] alterado = File.ReadAllBytes(CarregadorExeTests.CaminhoGameExe());
        alterado[0x1000] ^= 0xFF;
        var erro = Assert.Throws<DiscoNaoSuportadoException>(() => DiscoJogo.ConferirGameExe(alterado));
        Assert.That(erro!.Message, Does.Contain("SLUS-00433"));
        Assert.DoesNotThrow(() => DiscoJogo.ConferirGameExe(File.ReadAllBytes(CarregadorExeTests.CaminhoGameExe())));
    }

    [Test]
    public void Arquivo_inexistente_no_disco_da_erro_de_arquivo()
    {
        using var imagem = new ImagemCd(CaminhoDisc01());
        var iso = new Iso9660(imagem);
        Assert.Throws<FileNotFoundException>(() => iso.LerArquivo("\\NAOEXISTE.BIN;1"));
    }

    private static string CaminhoDisc01() => CdTests.CaminhoDisc01();
}
