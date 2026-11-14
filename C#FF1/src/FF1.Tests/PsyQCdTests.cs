using System.Text;
using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Runtime;

namespace FF1.Tests;

[NonParallelizable]
public class PsyQCdTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
    }

    [Test]
    public void CdSearchFile_preenche_CdlFILE_com_HAWK_WAD()
    {
        using ImagemCd cd = ConfigurarCd();
        EscreverTexto(0x80100000, "\\CHAR\\HAWK.WAD;1");

        Assert.That(PsyQ.CdSearchFile(0x80100100, 0x80100000), Is.EqualTo(0x80100100u));
        Assert.That(Mem.U32(0x80100104), Is.EqualTo(226700u));
        Assert.That(Mem.LerTexto(0x80100108), Is.EqualTo("HAWK.WAD;1"));

        var (minuto, segundo, quadro) = ImagemCd.LbaParaMsf(5847);
        Assert.That(Mem.U8(0x80100100), Is.EqualTo(ImagemCd.ParaBcd(minuto)));
        Assert.That(Mem.U8(0x80100101), Is.EqualTo(ImagemCd.ParaBcd(segundo)));
        Assert.That(Mem.U8(0x80100102), Is.EqualTo(ImagemCd.ParaBcd(quadro)));
        Assert.That(Mem.U8(0x80100103), Is.EqualTo(ImagemCd.ParaBcd(1)));
    }

    [Test]
    public void CdGetToc_coloca_a_trilha_1_em_loc1_e_CdRead_copia_o_setor()
    {
        using ImagemCd cd = ConfigurarCd();
        const uint tabela = 0x80100000;
        const uint loc = 0x80100100;
        const uint buffer = 0x80101000;

        Assert.That(PsyQ.CdGetToc(tabela), Is.EqualTo(27));
        Assert.That(Mem.U8(tabela), Is.EqualTo(ImagemCd.ParaBcd(1)));
        Assert.That(Mem.U8(tabela + 1), Is.EqualTo(ImagemCd.ParaBcd(27)));
        Assert.That(Mem.U8(tabela + 4), Is.EqualTo(0));
        Assert.That(Mem.U8(tabela + 5), Is.EqualTo(ImagemCd.ParaBcd(2)));
        Assert.That(Mem.U8(tabela + 6), Is.EqualTo(0));
        Assert.That(Mem.U8(tabela + 7), Is.EqualTo(ImagemCd.ParaBcd(1)));

        EscreverLoc(loc, 16, 1);
        Assert.That(PsyQ.CdControl(0x02, loc, 0), Is.EqualTo(1));
        Assert.That(PsyQ.CdRead(1, buffer, 0), Is.True);

        byte[] esperado = cd.LerSetor(16);
        byte[] obtido = Enumerable.Range(0, esperado.Length)
            .Select(i => Mem.U8(unchecked(buffer + (uint)i)))
            .ToArray();
        Assert.That(obtido, Is.EqualTo(esperado));
    }

    [Test]
    public void CdControl_expoe_status_de_musica_e_comandos_de_sincronizacao()
    {
        using ImagemCd _ = ConfigurarCd();
        EscreverLoc(0x80100000, 98742, 2);

        Assert.That(PsyQ.CdControl(0x03, 0x80100000, 0x80100100), Is.EqualTo(1));
        Assert.That(PsyQ.CdAudioTocando, Is.True);
        Assert.That(Mem.U8(0x80100100), Is.EqualTo(0x82));

        Assert.That(PsyQ.CdControlB(0x09, 0, 0x80100100), Is.True);
        Assert.That(PsyQ.CdAudioPausado, Is.True);
        Assert.That(Mem.U8(0x80100100), Is.EqualTo(0x02));
        Assert.That(PsyQ.CdSync(0, 0x80100100), Is.EqualTo(2));
        Assert.That(PsyQ.CdReadSync(1, 0x80100100), Is.EqualTo(0));

        Mem.W8(0x80100200, 0x80);
        Mem.W8(0x80100201, 0x40);
        Mem.W8(0x80100202, 0x20);
        Mem.W8(0x80100203, 0x10);
        Assert.That(PsyQ.CdMix(0x80100200), Is.EqualTo(1));
        Assert.That(PsyQ.VolumesCd, Is.EqualTo(((byte)0x80, (byte)0x40, (byte)0x20, (byte)0x10)));

        Assert.That(PsyQ.CdSetDebug(2), Is.EqualTo(0));
        Assert.That(PsyQ.CdSetDebug(0), Is.EqualTo(2));
    }

    [Test]
    public void CdControl_le_dados_de_status_de_trilha_em_BCD()
    {
        using ImagemCd _ = ConfigurarCd();
        const uint resposta = 0x80100000;
        const uint parametro = 0x80100100;
        Mem.W8(parametro, ImagemCd.ParaBcd(2));

        Assert.That(PsyQ.CdControl(0x13, 0, resposta), Is.EqualTo(1));
        Assert.That(Mem.U8(resposta), Is.EqualTo(0x02));
        Assert.That(Mem.U8(resposta + 1), Is.EqualTo(ImagemCd.ParaBcd(1)));
        Assert.That(Mem.U8(resposta + 2), Is.EqualTo(ImagemCd.ParaBcd(27)));

        Assert.That(PsyQ.CdControlB(0x14, parametro, resposta), Is.True);
        var (minuto, segundo, quadro) = ImagemCd.LbaParaMsf(98742);
        Assert.That(Mem.U8(resposta + 1), Is.EqualTo(ImagemCd.ParaBcd(minuto)));
        Assert.That(Mem.U8(resposta + 2), Is.EqualTo(ImagemCd.ParaBcd(segundo)));
        Assert.That(Mem.U8(resposta + 3), Is.EqualTo(ImagemCd.ParaBcd(quadro)));
    }

    private static ImagemCd ConfigurarCd()
    {
        var cd = new ImagemCd(CdTests.CaminhoDisc01());
        PsyQ.ConfigurarCd(cd);
        Assert.That(PsyQ.CdInit(), Is.EqualTo(1));
        return cd;
    }

    private static void EscreverTexto(uint endereco, string texto)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(texto);
        for (int i = 0; i < bytes.Length; i++)
            Mem.W8(unchecked(endereco + (uint)i), bytes[i]);
        Mem.W8(unchecked(endereco + (uint)bytes.Length), 0);
    }

    private static void EscreverLoc(uint endereco, int lba, int numeroTrilha)
    {
        var (minuto, segundo, quadro) = ImagemCd.LbaParaMsf(lba);
        Mem.W8(endereco, ImagemCd.ParaBcd(minuto));
        Mem.W8(unchecked(endereco + 1), ImagemCd.ParaBcd(segundo));
        Mem.W8(unchecked(endereco + 2), ImagemCd.ParaBcd(quadro));
        Mem.W8(unchecked(endereco + 3), ImagemCd.ParaBcd(numeroTrilha));
    }
}
