using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;
using System.Text;

namespace FF1.Tests;

[NonParallelizable]
public class PsyQCartaoTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
        Cpu.Reiniciar();
    }

    [Test]
    public void Arquivos_do_cartao_criam_escrevem_leem_e_listam()
    {
        const uint nomeEndereco = 0x80110000;
        const uint segundoNomeEndereco = 0x80110200;
        const uint padraoEndereco = 0x80110100;
        const uint dir = 0x80111000;
        const uint dadosEscrita = 0x80112000;
        const uint dadosLeitura = 0x80112100;
        string nome = "T726" + Guid.NewGuid().ToString("N").Substring(0, 12);
        string segundoNome = nome + "B";
        string pasta = Path.Combine(AppContext.BaseDirectory, "saves", "bu00");
        string caminho = Path.Combine(pasta, nome);
        string segundoCaminho = Path.Combine(pasta, segundoNome);
        int fdEscrita = -1;
        int fdSegundo = -1;
        int fdLeitura = -1;

        try
        {
            EscreverTexto(nomeEndereco, "bu00:" + nome);
            EscreverTexto(padraoEndereco, "bu00:*");
            uint evento = PsyQ.OpenEvent(0xF4000001, 0x0004, 0x1000, 0);
            Assert.That(PsyQ.EnableEvent(evento), Is.EqualTo(1));

            fdEscrita = PsyQ.open(nomeEndereco, (1 << 16) | 0x200 | 2);
            Assert.That(fdEscrita, Is.GreaterThanOrEqualTo(0));
            Assert.That(new FileInfo(caminho).Length, Is.EqualTo(8192));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(1));

            for (int i = 0; i < 128; i++)
                Mem.W8(dadosEscrita + (uint)i, (uint)(i ^ 0x5A));
            Assert.That(PsyQ.write(fdEscrita, dadosEscrita, 128), Is.EqualTo(128));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(1));
            Assert.That(PsyQ.close(fdEscrita), Is.EqualTo(fdEscrita));
            fdEscrita = -1;

            EscreverTexto(segundoNomeEndereco, "bu00:" + segundoNome);
            fdSegundo = PsyQ.open(segundoNomeEndereco, 0x200 | 2);
            Assert.That(fdSegundo, Is.GreaterThanOrEqualTo(0));
            Assert.That(PsyQ.close(fdSegundo), Is.EqualTo(fdSegundo));
            fdSegundo = -1;

            fdLeitura = PsyQ.open(nomeEndereco, 1);
            Assert.That(fdLeitura, Is.GreaterThanOrEqualTo(0));
            Assert.That(PsyQ.read(fdLeitura, dadosLeitura, 128), Is.EqualTo(128));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(1));
            for (int i = 0; i < 128; i++)
                Assert.That(Mem.U8(dadosLeitura + (uint)i), Is.EqualTo((byte)(i ^ 0x5A)));

            uint entrada = PsyQ.firstfile2(padraoEndereco, dir);
            bool encontrado = false;
            bool segundoEncontrado = false;
            while (entrada != 0)
            {
                if (Mem.LerTexto(entrada) == nome)
                {
                    Assert.That(Mem.U32(entrada + 0x14), Is.EqualTo(0x50u));
                    Assert.That(Mem.U32(entrada + 0x18), Is.EqualTo(8192u));
                    Assert.That(Mem.U32(entrada + 0x1C), Is.EqualTo(0u));
                    Assert.That(Mem.U32(entrada + 0x20), Is.EqualTo(0u));
                    encontrado = true;
                }
                else if (Mem.LerTexto(entrada) == segundoNome)
                {
                    Assert.That(Mem.U32(entrada + 0x18), Is.EqualTo(0u));
                    segundoEncontrado = true;
                }

                if (encontrado && segundoEncontrado)
                    break;

                entrada = PsyQ.nextfile(unchecked(entrada + 0x28));
            }
            Assert.That(encontrado, Is.True);
            Assert.That(segundoEncontrado, Is.True);

            Assert.That(PsyQ.close(fdLeitura), Is.EqualTo(fdLeitura));
            fdLeitura = -1;
            Assert.That(PsyQ.erase(nomeEndereco), Is.EqualTo(1));
            Assert.That(PsyQ.erase(nomeEndereco), Is.EqualTo(0));
            Assert.That(PsyQ.open(nomeEndereco, 1), Is.EqualTo(-1));
            Assert.That(PsyQ.TestEvent(evento), Is.EqualTo(1));
        }
        finally
        {
            if (fdEscrita >= 0)
                PsyQ.close(fdEscrita);
            if (fdSegundo >= 0)
                PsyQ.close(fdSegundo);
            if (fdLeitura >= 0)
                PsyQ.close(fdLeitura);
            if (File.Exists(caminho))
                File.Delete(caminho);
            if (File.Exists(segundoCaminho))
                File.Delete(segundoCaminho);
            if (Directory.Exists(pasta) && !Directory.EnumerateFileSystemEntries(pasta).Any())
                Directory.Delete(pasta);
            string saves = Path.GetDirectoryName(pasta)!;
            if (Directory.Exists(saves) && !Directory.EnumerateFileSystemEntries(saves).Any())
                Directory.Delete(saves);
        }
    }

    [Test]
    public void Funcoes_de_cartao_disparam_os_eventos_das_duas_portas()
    {
        int[] especificacoes = { 0x0004, 0x8000, 0x0100, 0x2000 };
        var eventos = new uint[especificacoes.Length];
        for (int i = 0; i < especificacoes.Length; i++)
        {
            eventos[i] = PsyQ.OpenEvent(0xF4000001, especificacoes[i], 0x2000, 0);
            Assert.That(PsyQ.EnableEvent(eventos[i]), Is.EqualTo(1));
        }

        Assert.That(PsyQ.InitCARD(0), Is.EqualTo(1));
        Assert.That(PsyQ.StartCARD(), Is.EqualTo(1));
        Assert.That(PsyQ.StopCARD(), Is.EqualTo(1));
        Assert.That(PsyQ._bu_init(), Is.EqualTo(1));

        Assert.That(PsyQ._card_info(0), Is.EqualTo(1));
        AssertEventosCartao(eventos, especificacoes, 0x0004);
        Assert.That(PsyQ._card_load(0x10), Is.EqualTo(1));
        AssertEventosCartao(eventos, especificacoes, 0x8000);
        Assert.That(PsyQ._card_clear(0), Is.EqualTo(1));
        AssertEventosCartao(eventos, especificacoes, 0x0004);
        Assert.That(PsyQ._card_info(0x10), Is.EqualTo(1));
        AssertEventosCartao(eventos, especificacoes, 0x8000);
        Assert.That(PsyQ._card_load(0), Is.EqualTo(1));
        AssertEventosCartao(eventos, especificacoes, 0x0004);
        Assert.That(PsyQ._card_clear(0x10), Is.EqualTo(1));
        AssertEventosCartao(eventos, especificacoes, 0x8000);
    }

    private static void AssertEventosCartao(uint[] eventos, int[] especificacoes, int esperado)
    {
        for (int i = 0; i < eventos.Length; i++)
            Assert.That(PsyQ.TestEvent(eventos[i]), Is.EqualTo(especificacoes[i] == esperado ? 1 : 0));
    }

    [Test]
    public void Save_do_jogo_cria_so_com_FCREAT_e_reabre_para_gravar()
    {
        // Sequência de FUN_8006b22c: open((1 << 16) | 0x200) cria o bloco, close, open(2) e write de 0x2000.
        const uint nomeEndereco = 0x80110000;
        const uint dados = 0x80112000;
        string nome = "T13S" + Guid.NewGuid().ToString("N").Substring(0, 12);
        string caminho = Path.Combine(AppContext.BaseDirectory, "saves", "bu00", nome);
        try
        {
            EscreverTexto(nomeEndereco, "bu00:" + nome);
            int fd = PsyQ.open(nomeEndereco, (1 << 16) | 0x200);
            Assert.That(fd, Is.GreaterThanOrEqualTo(0));
            Assert.That(new FileInfo(caminho).Length, Is.EqualTo(8192));
            Assert.That(PsyQ.close(fd), Is.EqualTo(fd));

            for (int i = 0; i < 0x2000; i++)
                Mem.W8(dados + (uint)i, (uint)(i * 7));
            fd = PsyQ.open(nomeEndereco, 2);
            Assert.That(fd, Is.GreaterThanOrEqualTo(0));
            Assert.That(PsyQ.write(fd, dados, 0x2000), Is.EqualTo(0x2000));
            Assert.That(PsyQ.close(fd), Is.EqualTo(fd));
            byte[] gravado = File.ReadAllBytes(caminho);
            Assert.That(gravado.Length, Is.EqualTo(0x2000));
            Assert.That(gravado[0x1234], Is.EqualTo(unchecked((byte)(0x1234 * 7))));
        }
        finally
        {
            if (File.Exists(caminho))
                File.Delete(caminho);
        }
    }

    private static void EscreverTexto(uint destino, string texto)
    {
        byte[] dados = Encoding.ASCII.GetBytes(texto);
        for (int i = 0; i < dados.Length; i++)
            Mem.W8(unchecked(destino + (uint)i), dados[i]);
        Mem.W8(unchecked(destino + (uint)dados.Length), 0);
    }
}
