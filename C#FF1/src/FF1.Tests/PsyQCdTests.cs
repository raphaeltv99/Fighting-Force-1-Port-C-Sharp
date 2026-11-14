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

        Mem.Preencher(tabela, 0xEE, 28 * 4);
        Assert.That(PsyQ.CdGetToc(tabela), Is.EqualTo(27));
        // loc[0] = fim do disco (lead-out): 316875 setores + 150 = 70:27
        Assert.That(Mem.U8(tabela), Is.EqualTo(ImagemCd.ParaBcd(70)));
        Assert.That(Mem.U8(tabela + 1), Is.EqualTo(ImagemCd.ParaBcd(27)));
        Assert.That(Mem.U8(tabela + 2), Is.EqualTo(0));
        Assert.That(Mem.U8(tabela + 3), Is.EqualTo(0xEE));   // o original não escreve o 4º byte
        // Trilha 1 (LBA 0 = 00:02:00)
        Assert.That(Mem.U8(tabela + 4), Is.EqualTo(0));
        Assert.That(Mem.U8(tabela + 5), Is.EqualTo(ImagemCd.ParaBcd(2)));
        Assert.That(Mem.U8(tabela + 6), Is.EqualTo(0));
        Assert.That(Mem.U8(tabela + 7), Is.EqualTo(0xEE));
        // Trilha 2 (LBA 98742 = 21:58:42): só minuto e segundo, setor zerado como no GetTD
        Assert.That(Mem.U8(tabela + 8), Is.EqualTo(ImagemCd.ParaBcd(21)));
        Assert.That(Mem.U8(tabela + 9), Is.EqualTo(ImagemCd.ParaBcd(58)));
        Assert.That(Mem.U8(tabela + 10), Is.EqualTo(0));
        Assert.That(Mem.U8(tabela + 11), Is.EqualTo(0xEE));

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
    public void CdRead_de_dados_nao_corrompe_a_posicao_da_musica()
    {
        using ImagemCd cd = ConfigurarCd();
        const uint nome = 0x80100000;
        const uint arquivo = 0x80100100;
        const uint buffer = 0x80101000;
        const uint locMusica = 0x80102000;
        TrilhaCd faixa2 = cd.Trilhas.Single(trilha => trilha.Numero == 2);
        EscreverLoc(locMusica, faixa2.LbaInicio, faixa2.Numero);
        Assert.That(PsyQ.CdControl(0x03, locMusica, 0), Is.EqualTo(1));

        EscreverTexto(nome, "\\FRONT\\TITLE.WAD;1");
        Assert.That(PsyQ.CdSearchFile(arquivo, nome), Is.EqualTo(arquivo));
        Assert.That(PsyQ.CdControl(0x02, arquivo, 0), Is.EqualTo(1));
        Assert.That(PsyQ.CdRead(1, buffer, 0), Is.True);

        Assert.That(PsyQ.PosicaoCd, Is.EqualTo(faixa2.LbaInicio));
        Assert.That(PsyQ.CdAudioTocando, Is.True);
        MusicaCd.LerAmostras(new short[588 * 2], 588);
        Assert.That(PsyQ.PosicaoCd, Is.EqualTo(faixa2.LbaInicio + 1));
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

    [Test]
    public void CdGetlocP_aceita_inicio_de_trilha_com_quadro_truncado_no_TOC()
    {
        using ImagemCd cd = ConfigurarCd();
        const uint tabela = 0x80100000;
        const uint parametro = 0x80100100;
        const uint resposta = 0x80100200;
        Assert.That(PsyQ.CdGetToc(tabela), Is.EqualTo(27));

        uint locTrilha24 = tabela + 24 * 4;
        TrilhaCd trilha24 = cd.Trilhas.Single(trilha => trilha.Numero == 24);
        int lbaToc = ImagemCd.MsfParaLba(
            ImagemCd.DeBcd(Mem.U8(locTrilha24)),
            ImagemCd.DeBcd(Mem.U8(locTrilha24 + 1)),
            ImagemCd.DeBcd(Mem.U8(locTrilha24 + 2)));
        int quadrosPregap = trilha24.LbaInicio - lbaToc;
        Assert.That(quadrosPregap, Is.GreaterThan(0));
        Assert.That(PsyQ.CdControl(0x03, locTrilha24, 0), Is.EqualTo(1));

        Assert.That(PsyQ.CdControlB(0x11, parametro, resposta), Is.True);
        Assert.That(ImagemCd.DeBcd(Mem.U8(resposta)), Is.EqualTo(24));
        Assert.That(ImagemCd.DeBcd(Mem.U8(resposta + 1)), Is.Zero);
        Assert.That(Mem.U8(resposta + 2), Is.Zero);
        Assert.That(Mem.U8(resposta + 3), Is.Zero);
        Assert.That(ImagemCd.DeBcd(Mem.U8(resposta + 4)), Is.EqualTo(quadrosPregap));
    }

    [Test]
    public void MusicaCd_le_588_quadros_da_trilha_2_a_partir_do_INDEX_01()
    {
        using ImagemCd cd = ConfigurarCd();
        const uint mix = 0x80100200;
        const uint loc = 0x80100300;
        Mem.W8(mix, 0x80);
        Mem.W8(mix + 1, 0);
        Mem.W8(mix + 2, 0x80);
        Mem.W8(mix + 3, 0);
        PsyQ.CdMix(mix);
        EscreverLoc(loc, 98742, 2);
        PsyQ.CdControl(0x03, loc, 0);

        short[] destino = new short[588 * 2];
        MusicaCd.LerAmostras(destino, 588);

        byte[] raw = File.ReadAllBytes(cd.Trilhas.Single(trilha => trilha.Numero == 2).Caminho);
        const int deslocamentoIndex01 = 150 * 2352;
        short[] esperado = new short[destino.Length];
        for (int i = 0; i < esperado.Length; i++)
            esperado[i] = System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(
                raw.AsSpan(deslocamentoIndex01 + i * 2, 2));
        Assert.That(destino, Is.EqualTo(esperado));
        Assert.That(MusicaCd.PosicaoLba, Is.EqualTo(98743));
        Assert.That(MusicaCd.QuadroNoSetor, Is.EqualTo(0));
    }

    [Test]
    public void MusicaCd_avanca_para_a_proxima_trilha_ou_pausa_com_AutoPause()
    {
        using ImagemCd cd = ConfigurarCd();
        TrilhaCd faixa2 = cd.Trilhas.Single(trilha => trilha.Numero == 2);
        const uint loc = 0x80100000;
        EscreverLoc(loc, faixa2.LbaArquivo + faixa2.Setores - 1, 2);
        PsyQ.CdControl(0x03, loc, 0);

        short[] quadros = new short[600 * 2];
        MusicaCd.LerAmostras(quadros, 600);

        TrilhaCd faixa3 = cd.Trilhas.Single(trilha => trilha.Numero == 3);
        Assert.That(MusicaCd.PosicaoLba, Is.EqualTo(faixa3.LbaArquivo));
        Assert.That(MusicaCd.QuadroNoSetor, Is.EqualTo(12));
        Assert.That(quadros.Skip(588 * 2).All(amostra => amostra == 0), Is.True);

        Mem.W8(0x80100100, 2);
        PsyQ.CdControl(0x0E, 0x80100100, 0);
        EscreverLoc(loc, faixa2.LbaArquivo + faixa2.Setores - 1, 2);
        PsyQ.CdControl(0x03, loc, 0);
        MusicaCd.LerAmostras(new short[588 * 2], 588);
        Assert.That(MusicaCd.Tocando, Is.False);
        Assert.That(MusicaCd.Pausado, Is.True);
    }

    [Test]
    public void MusicaCd_preserva_a_fracao_do_setor_ao_pausar_e_retomar()
    {
        using ImagemCd cd = ConfigurarCd();
        const uint mix = 0x80100200;
        const uint loc = 0x80100300;
        Mem.W8(mix, 0x80);
        Mem.W8(mix + 1, 0);
        Mem.W8(mix + 2, 0x80);
        Mem.W8(mix + 3, 0);
        PsyQ.CdMix(mix);
        EscreverLoc(loc, 98742, 2);
        PsyQ.CdControl(0x03, loc, 0);

        short[] primeiro = new short[74];
        MusicaCd.LerAmostras(primeiro, 37);
        Assert.That(MusicaCd.QuadroNoSetor, Is.EqualTo(37));
        PsyQ.CdControl(0x09, 0, 0);
        PsyQ.CdControl(0x03, 0, 0);

        short[] restante = new short[26];
        MusicaCd.LerAmostras(restante, 13);
        byte[] raw = File.ReadAllBytes(cd.Trilhas.Single(trilha => trilha.Numero == 2).Caminho);
        const int deslocamentoIndex01 = 150 * 2352;
        short[] esperado = new short[restante.Length];
        for (int i = 0; i < esperado.Length; i++)
            esperado[i] = System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(
                raw.AsSpan(deslocamentoIndex01 + 37 * 4 + i * 2, 2));
        Assert.That(restante, Is.EqualTo(esperado));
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
