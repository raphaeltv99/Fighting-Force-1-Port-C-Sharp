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
        Assert.That(MusicaCd.Tocando, Is.False);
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
