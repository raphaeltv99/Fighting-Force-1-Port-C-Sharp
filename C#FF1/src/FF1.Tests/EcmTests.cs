using FF1.Psx.Cd;
using NUnit.Framework;

namespace FF1.Tests;

// Imagens compactadas em ECM (.img.ecm) e .cue com "INDEX 1" (sem o zero), como nos downloads comuns.
// Os setores de teste vêm do DISC01.bin da fase 1; o ECM é montado aqui, no formato do ecm/unecm.
[NonParallelizable]
public class EcmTests
{
    private const int Setor = 2352;
    private string _pasta = null!;

    [SetUp]
    public void Antes() => _pasta = Directory.CreateTempSubdirectory("ff1_ecm_").FullName;

    [TearDown]
    public void Depois()
    {
        try { Directory.Delete(_pasta, true); } catch (IOException) { }
    }

    private static byte[] LerSetores(int inicio, int quantidade)
    {
        byte[] bytes = new byte[quantidade * Setor];
        using FileStream f = File.OpenRead(CdTests.CaminhoDisc01());
        f.Position = (long)inicio * Setor;
        f.ReadExactly(bytes);
        return bytes;
    }

    /// <summary>Mode 2 Form 2 (subcabeçalho com o bit 0x20): setores de vídeo/áudio XA do disco.</summary>
    private static int AcharSetorForm2()
    {
        using FileStream f = File.OpenRead(CdTests.CaminhoDisc01());
        byte[] s = new byte[Setor];
        for (int lba = 16; lba < f.Length / Setor; lba += 7)
        {
            f.Position = (long)lba * Setor;
            f.ReadExactly(s);
            if ((s[0x12] & 0x20) != 0) return lba;
        }
        throw new InconclusiveException("Nenhum setor Form 2 no disco.");
    }

    [Test]
    public void EDC_e_ECC_recalculados_batem_com_os_setores_do_disco()
    {
        // Form 1: PVD (16) e um setor do GAME.EXE (LBA 1085, MANIFESTO.tsv). Form 2: o primeiro achado.
        foreach (int lba in new[] { 16, 1085, 1200, AcharSetorForm2() })
        {
            byte[] original = LerSetores(lba, 1);
            byte[] refeito = (byte[])original.Clone();
            bool form2 = (original[0x12] & 0x20) != 0;
            refeito.AsSpan(form2 ? 0x92C : 0x818).Clear();
            EccEdc.Gerar(refeito, form2 ? 3 : 2);
            Assert.That(refeito, Is.EqualTo(original), $"setor {lba} (Form {(form2 ? 2 : 1)})");
        }
    }

    private static void EscreverContagem(Stream s, int tipo, long numero)
    {
        int b = (int)(((numero & 0x1F) << 2) | (uint)tipo);
        numero >>= 5;
        if (numero != 0) b |= 0x80;
        s.WriteByte((byte)b);
        while (numero != 0)
        {
            b = (int)(numero & 0x7F);
            numero >>= 7;
            if (numero != 0) b |= 0x80;
            s.WriteByte((byte)b);
        }
    }

    /// <summary>Compacta setores Mode 2 (cabeçalho cru + Form 1/2) e um trecho de áudio cru, como o ecm.</summary>
    private static byte[] Compactar(byte[] setores, byte[] audio)
    {
        using var s = new MemoryStream();
        s.Write("ECM\0"u8);
        for (int i = 0; i < setores.Length / Setor; i++)
        {
            ReadOnlySpan<byte> setor = setores.AsSpan(i * Setor, Setor);
            EscreverContagem(s, 0, 16 - 1);
            s.Write(setor[..16]);
            bool form2 = (setor[0x12] & 0x20) != 0;
            EscreverContagem(s, form2 ? 3 : 2, 0);
            s.Write(setor.Slice(0x14, 4));
            s.Write(setor.Slice(0x18, form2 ? 2324 : 2048));
        }
        EscreverContagem(s, 0, audio.Length - 1);
        s.Write(audio);
        EscreverContagem(s, 0, 0xFFFFFFFF);
        s.Write(new byte[4]);   // EDC do arquivo inteiro (não conferido na leitura)
        return s.ToArray();
    }

    [Test]
    public void FluxoEcm_devolve_a_imagem_original_byte_a_byte_em_qualquer_posicao()
    {
        int form2 = AcharSetorForm2();
        byte[] setores = LerSetores(0, 40).Concat(LerSetores(form2, 3)).ToArray();
        byte[] audio = new byte[Setor * 5 + 100];
        new Random(433).NextBytes(audio);
        byte[] esperado = setores.Concat(audio).ToArray();
        string ecm = Path.Combine(_pasta, "teste.img.ecm");
        File.WriteAllBytes(ecm, Compactar(setores, audio));

        Assert.That(ArquivoImagem.Tamanho(ecm), Is.EqualTo(esperado.Length));
        using Stream fluxo = ArquivoImagem.Abrir(ecm);
        byte[] tudo = new byte[esperado.Length];
        fluxo.ReadExactly(tudo);
        Assert.That(tudo, Is.EqualTo(esperado));

        // Leituras soltas, atravessando setores e a fronteira dados/áudio.
        var aleatorio = new Random(1997);
        for (int i = 0; i < 200; i++)
        {
            int inicio = aleatorio.Next(esperado.Length);
            int tamanho = Math.Min(aleatorio.Next(1, 5000), esperado.Length - inicio);
            byte[] trecho = new byte[tamanho];
            fluxo.Position = inicio;
            fluxo.ReadExactly(trecho);
            Assert.That(trecho, Is.EqualTo(esperado.AsSpan(inicio, tamanho).ToArray()), $"posição {inicio}");
        }
    }

    [Test]
    public void Cue_com_INDEX_1_e_img_compactado_em_ecm_abre_com_as_faixas()
    {
        byte[] dados = LerSetores(0, 20);
        byte[] audio = new byte[Setor * 300];
        new Random(27).NextBytes(audio);
        File.WriteAllBytes(Path.Combine(_pasta, "jogo.img.ecm"), Compactar(dados, audio));
        // Como o .cue do download: um arquivo só, "TRACK 1"/"INDEX 1", sem INDEX 00.
        string cue = Path.Combine(_pasta, "jogo.cue");
        File.WriteAllText(cue,
            "FILE \"jogo.img\" BINARY\n   TRACK 1 MODE2/2352\n   INDEX 1 00:00:00\n" +
            "   TRACK 2 AUDIO\n   INDEX 1 00:00:20\n   TRACK 3 AUDIO\n   INDEX 1 00:02:20\n");

        using ImagemCd cd = ImagemCd.AbrirImagem(cue);
        Assert.That(cd.FaixasDeAudio, Is.EqualTo(2));
        // Sem INDEX 00, cada faixa de áudio ganha o pregap virtual de 2 s do disco original (150 setores de
        // silêncio fora do arquivo): faixa 2 = 20 + 150; faixa 3 = 20 + (150 + 150) + 150.
        Assert.That(cd.Trilhas[1].LbaInicio, Is.EqualTo(170));
        Assert.That(cd.Trilhas[2].LbaInicio, Is.EqualTo(470));
        Assert.That(cd.Trilhas[2].SetorNoArquivo, Is.EqualTo(170), "a faixa 3 continua lida do mesmo setor do arquivo");
        Assert.That(cd.LerSetor(16), Is.EqualTo(dados.AsSpan(16 * Setor + 24, 2048).ToArray()));

        // Escolher o próprio .img.ecm também acha o .cue.
        using ImagemCd peloEcm = ImagemCd.AbrirImagem(Path.Combine(_pasta, "jogo.img.ecm"));
        Assert.That(peloEcm.FaixasDeAudio, Is.EqualTo(2));
    }
}
