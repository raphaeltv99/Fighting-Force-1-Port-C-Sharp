using FF1.Psx;
using FF1.Psx.Cd;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T13.2 — imagem do jogador: .cue com vários .bin (Redump) ou .bin único, .bin sozinho, formatos recusados.
// Imagens sintéticas (zeros e amostras marcadas): nenhum byte do jogo.
[NonParallelizable]
public class ImagemJogadorTests
{
    private const int Setor = 2352;
    private const int SetoresDados = 20, SetoresAudio = 160;
    private string _pasta = null!;

    [SetUp]
    public void Antes() => _pasta = Directory.CreateTempSubdirectory("ff1_imagem_").FullName;

    [TearDown]
    public void Depois()
    {
        Mem.Zerar();
        try { Directory.Delete(_pasta, true); } catch (IOException) { }
    }

    [Test]
    public void Cue_com_varios_bin_e_com_bin_unico_dao_o_mesmo_layout_de_disco()
    {
        using ImagemCd varios = ImagemCd.AbrirImagem(CriarVariosBin());
        using ImagemCd unico = ImagemCd.AbrirImagem(CriarBinUnico());
        Assert.Multiple(() =>
        {
            foreach (ImagemCd cd in new[] { varios, unico })
            {
                Assert.That(cd.Trilhas, Has.Count.EqualTo(2));
                Assert.That(cd.FaixasDeAudio, Is.EqualTo(1));
                TrilhaCd dados = cd.Trilhas[0], audio = cd.Trilhas[1];
                Assert.That((dados.LbaArquivo, dados.LbaInicio, dados.Setores), Is.EqualTo((0, 0, SetoresDados)));
                Assert.That((audio.LbaArquivo, audio.LbaInicio, audio.Setores), Is.EqualTo((20, 170, SetoresAudio)));
            }
            Assert.That(varios.Trilhas[1].SetorNoArquivo, Is.Zero);
            Assert.That(unico.Trilhas[1].SetorNoArquivo, Is.EqualTo(SetoresDados), "no .bin único a faixa 2 começa no setor 20 do arquivo");
        });
    }

    [Test]
    public void Musica_e_lida_do_mesmo_ponto_nos_dois_formatos()
    {
        short[] Tocar(string cue)
        {
            using ImagemCd cd = ImagemCd.AbrirImagem(cue);
            MusicaCd.Configurar(cd);
            Mem.W8(0x80010000, 0x80); Mem.W8(0x80010001, 0); Mem.W8(0x80010002, 0x80); Mem.W8(0x80010003, 0);
            PsyQ.CdMix(0x80010000); // volume esquerdo→esquerdo e direito→direito = 0x80 (1,0)
            MusicaCd.Tocar(170);
            var amostras = new short[4];
            MusicaCd.LerAmostras(amostras, 2);
            MusicaCd.Parar();
            return amostras;
        }
        short[] varios = Tocar(CriarVariosBin()), unico = Tocar(CriarBinUnico());
        Assert.That(varios, Is.EqualTo(new short[] { 1234, -1234, 1234, -1234 }), "primeiro setor após o INDEX 01");
        Assert.That(unico, Is.EqualTo(varios));
    }

    [Test]
    public void Bin_sem_cue_roda_sem_musica_em_silencio()
    {
        string bin = Path.Combine(_pasta, "jogo.bin");
        File.WriteAllBytes(bin, new byte[SetoresDados * Setor]);
        using ImagemCd cd = ImagemCd.AbrirImagem(bin);
        Assert.That(cd.FaixasDeAudio, Is.Zero);
        MusicaCd.Configurar(cd);
        Assert.DoesNotThrow(() => MusicaCd.Tocar(98742));
        // "Toca" em silêncio: o jogo espera o bit de Play no Getstat (FUN_80067670 com param_1 == 0).
        Assert.That(MusicaCd.Tocando, Is.True);
        short[] amostras = { 1, 2, 3, 4 };
        MusicaCd.LerAmostras(amostras, 2);
        Assert.That(amostras, Is.EqualTo(new short[4]));
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateHardLink(string novo, string existente, IntPtr seguranca);

    /// <summary>
    /// O DISC01.bin da fase 1 como um .bin sozinho (sem DISC.cue nem audio/ ao lado): um hard link numa pasta
    /// temporária do mesmo volume (sem copiar 232 MB); se o sistema não deixar, uma cópia. Devolve o caminho;
    /// a pasta temporária fica em <paramref name="pastaCriada"/> para o teste apagar.
    /// </summary>
    public static string Disc01Sozinho(out string pastaCriada)
    {
        string origem = CdTests.CaminhoDisc01();
        pastaCriada = Path.Combine(Path.GetDirectoryName(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar))!,
            "ff1_bin_sozinho_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pastaCriada);
        string destino = Path.Combine(pastaCriada, "so_dados.bin");
        if (!OperatingSystem.IsWindows() || !CreateHardLink(destino, origem, IntPtr.Zero))
            File.Copy(origem, destino);
        return destino;
    }

    public static void ApagarPasta(string pasta)
    {
        try { Directory.Delete(pasta, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    [Test]
    public void Disc01_bin_da_pasta_dados_abre_com_as_26_musicas_de_audio()
    {
        // Escolher o DISC01.bin da fase 1 no launcher: o DISC.cue ao lado cita os .cd cifrados, mas as
        // músicas decifradas estão em audio/TRACKnn.raw (o mesmo que o modo de desenvolvimento usa).
        using ImagemCd cd = ImagemCd.AbrirImagem(CdTests.CaminhoDisc01());
        Assert.That(cd.FaixasDeAudio, Is.EqualTo(26));
    }

    [Test]
    public void Disc01_bin_sozinho_tem_faixas_virtuais_e_GetlocP_nao_derruba_o_jogo()
    {
        // Um .bin sozinho de verdade (o DISC01.bin sem DISC.cue nem audio/ ao lado).
        string bin = Disc01Sozinho(out string pasta);
        try
        {
            using ImagemCd cd = ImagemCd.AbrirImagem(bin);
            Assert.That(cd.FaixasDeAudio, Is.Zero);
            FaixasVirtuais(cd);
        }
        finally { ApagarPasta(pasta); }
    }

    private static void FaixasVirtuais(ImagemCd cd)
    {
        PsyQ.ConfigurarCd(cd);

        // O sumário traz as faixas 2..27 do original como faixas virtuais; tocar uma delas e perguntar a
        // posição (GetlocP) devolve a mesma faixa, como o FUN_80067820 confere a cada quadro.
        const uint tabela = 0x80100000, resposta = 0x80100200;
        Assert.That(PsyQ.CdGetToc(tabela), Is.EqualTo(27));
        for (int faixa = 2; faixa <= 27; faixa++)
        {
            Assert.That(PsyQ.CdControl(0x03, tabela + (uint)(faixa * 4), 0), Is.EqualTo(1));
            Assert.That(MusicaCd.Tocando, Is.True);
            Assert.That(PsyQ.CdControl(0x11, 0, resposta), Is.EqualTo(1));
            Assert.That(ImagemCd.DeBcd(Mem.U8(resposta)), Is.EqualTo(faixa));
        }
        // Posição fora do sumário (ex.: LBA -150 de uma entrada zerada): responde sem derrubar o jogo.
        MusicaCd.Tocar(-150);
        Assert.That(PsyQ.CdControl(0x11, 0, resposta), Is.EqualTo(1));
        Assert.That(Mem.U8(resposta), Is.Zero);
    }

    [Test]
    public void Iso_pregap_arquivo_faltando_e_faixa_1_errada_sao_recusados_com_mensagem()
    {
        string iso = Path.Combine(_pasta, "jogo.iso");
        File.WriteAllBytes(iso, new byte[2048]);
        Assert.That(Assert.Throws<DiscoNaoSuportadoException>(() => ImagemCd.AbrirImagem(iso))!.Message, Does.Contain(".cue/.bin"));

        string cue = CriarVariosBin();
        File.WriteAllText(cue, File.ReadAllText(cue).Replace("INDEX 00 00:00:00", "PREGAP 00:02:00"));
        Assert.That(Assert.Throws<DiscoNaoSuportadoException>(() => ImagemCd.AbrirImagem(cue))!.Message, Does.Contain("PREGAP"));

        File.WriteAllText(cue, "FILE \"falta.bin\" BINARY\n  TRACK 01 MODE2/2352\n    INDEX 01 00:00:00\n");
        Assert.That(Assert.Throws<DiscoNaoSuportadoException>(() => ImagemCd.AbrirImagem(cue))!.Message, Does.Contain("falta.bin"));

        File.WriteAllText(cue, "FILE \"dados.bin\" BINARY\n  TRACK 01 AUDIO\n    INDEX 01 00:00:00\n");
        Assert.That(Assert.Throws<DiscoNaoSuportadoException>(() => ImagemCd.AbrirImagem(cue))!.Message, Does.Contain("MODE2/2352"));

        Assert.Throws<DiscoNaoSuportadoException>(() => ImagemCd.AbrirImagem(Path.Combine(_pasta, "nao_existe.cue")));
    }

    [Test]
    public void Cue_sem_INDEX_00_ganha_pregap_virtual_de_2s_e_a_musica_nao_para_na_faixa_anterior()
    {
        // Imagem como a de vários rips: .bin único, faixas de áudio só com INDEX 1 (sem pregap) e a faixa 3
        // começando fora do setor 0 de um segundo. Faixa 2: setores 20..119 do arquivo; faixa 3: 120..219.
        byte[] tudo = new byte[220 * Setor];
        BitConverter.GetBytes((short)1234).CopyTo(tudo, 120 * Setor);
        BitConverter.GetBytes((short)-1234).CopyTo(tudo, 120 * Setor + 2);
        File.WriteAllBytes(Path.Combine(_pasta, "rip.bin"), tudo);
        string cue = Path.Combine(_pasta, "rip.cue");
        File.WriteAllText(cue,
            "FILE \"rip.bin\" BINARY\n  TRACK 1 MODE2/2352\n   INDEX 1 00:00:00\n" +
            "  TRACK 2 AUDIO\n   INDEX 1 00:00:20\n  TRACK 3 AUDIO\n   INDEX 1 00:01:45\n");

        using ImagemCd cd = ImagemCd.AbrirImagem(cue);
        TrilhaCd faixa2 = cd.Trilhas[1], faixa3 = cd.Trilhas[2];
        Assert.Multiple(() =>
        {
            Assert.That((faixa2.LbaArquivo, faixa2.LbaInicio, faixa2.Setores, faixa2.PregapVirtual), Is.EqualTo((20, 170, 250, 150)));
            Assert.That((faixa3.LbaArquivo, faixa3.LbaInicio, faixa3.Setores, faixa3.SetorNoArquivo), Is.EqualTo((270, 420, 250, 120)));
        });

        // O jogo toca do minuto:segundo do GetTD (setor 0) com pausa automática ligada (modo 7, FUN_80067670):
        // 420 + 150 = 00:07:45 vira 00:07:00, LBA 375, dentro do pregap da faixa 3.
        MusicaCd.Configurar(cd);
        Mem.W8(0x80010000, 0x80); Mem.W8(0x80010001, 0); Mem.W8(0x80010002, 0x80); Mem.W8(0x80010003, 0);
        PsyQ.CdMix(0x80010000);
        Mem.W8(0x80010010, 7);
        PsyQ.CdControl(0x0E, 0x80010010, 0);
        MusicaCd.Tocar(ImagemCd.MsfParaLba(0, 7, 0));
        var silencio = new short[45 * 588 * 2];
        MusicaCd.LerAmostras(silencio, 45 * 588);
        var musica = new short[4];
        MusicaCd.LerAmostras(musica, 2);
        Assert.Multiple(() =>
        {
            Assert.That(silencio.All(a => a == 0), "pregap virtual em silêncio");
            Assert.That(musica, Is.EqualTo(new short[] { 1234, -1234, 0, 0 }), "a música da faixa 3 começa no INDEX 1");
            Assert.That(MusicaCd.Tocando, "a pausa automática não corta a música na passagem do pregap para a faixa");
        });
        MusicaCd.Parar();
        PsyQ.CdControl(0x0E, 0, 0);
    }

    // Faixa 1: 20 setores de dados. Faixa 2: 160 setores de áudio, 150 de pregap (INDEX 00) e a música a partir
    // do INDEX 01, com a primeira amostra marcada (1234, −1234).
    private string CriarVariosBin()
    {
        File.WriteAllBytes(Path.Combine(_pasta, "dados.bin"), new byte[SetoresDados * Setor]);
        File.WriteAllBytes(Path.Combine(_pasta, "audio.bin"), Audio());
        string cue = Path.Combine(_pasta, "varios.cue");
        File.WriteAllText(cue,
            "FILE \"dados.bin\" BINARY\n  TRACK 01 MODE2/2352\n    INDEX 01 00:00:00\n" +
            "FILE \"audio.bin\" BINARY\n  TRACK 02 AUDIO\n    INDEX 00 00:00:00\n    INDEX 01 00:02:00\n");
        return cue;
    }

    private string CriarBinUnico()
    {
        byte[] tudo = new byte[(SetoresDados + SetoresAudio) * Setor];
        Audio().CopyTo(tudo, SetoresDados * Setor);
        File.WriteAllBytes(Path.Combine(_pasta, "unico.bin"), tudo);
        string cue = Path.Combine(_pasta, "unico.cue");
        File.WriteAllText(cue,
            "FILE \"unico.bin\" BINARY\n  TRACK 01 MODE2/2352\n    INDEX 01 00:00:00\n" +
            "  TRACK 02 AUDIO\n    INDEX 00 00:00:20\n    INDEX 01 00:02:20\n");
        return cue;
    }

    private static byte[] Audio()
    {
        byte[] audio = new byte[SetoresAudio * Setor];
        for (int quadro = 0; quadro < 2; quadro++)
        {
            int i = 150 * Setor + quadro * 4;
            BitConverter.GetBytes((short)1234).CopyTo(audio, i);
            BitConverter.GetBytes((short)-1234).CopyTo(audio, i + 2);
        }
        return audio;
    }
}
