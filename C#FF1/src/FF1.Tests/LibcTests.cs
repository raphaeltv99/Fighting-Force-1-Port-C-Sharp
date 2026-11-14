using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

[NonParallelizable]
public class LibcTests
{
    [SetUp]
    public void Antes() => Mem.Zerar();

    [Test]
    public void Memset_preenche_e_retorna_dst_e_a_variante_void_escreve()
    {
        const uint destino = 0x80010000;

        Assert.That(PsyQ.memset(destino, 0x1AB, 3), Is.EqualTo(destino));
        Assert.That(Mem.U8(destino), Is.EqualTo(0xAB));
        Assert.That(Mem.U8(destino + 1), Is.EqualTo(0xAB));
        Assert.That(Mem.U8(destino + 2), Is.EqualTo(0xAB));

        PsyQ.memset_80071B4C(destino + 3, 0x5C, 2);
        Assert.That(Mem.U8(destino + 3), Is.EqualTo(0x5C));
        Assert.That(Mem.U8(destino + 4), Is.EqualTo(0x5C));
    }

    [Test]
    public void Memcpy_copia_bytes_e_as_variantes_tem_os_retornos_da_referencia()
    {
        const uint origem = 0x80010000;
        const uint destino = 0x80010100;
        Mem.W8(origem, 0x12);
        Mem.W8(origem + 1, 0x34);
        Mem.W8(origem + 2, 0x56);

        Assert.That(PsyQ.memcpy(destino, origem, 3), Is.EqualTo(destino));
        Assert.That(Mem.U8(destino), Is.EqualTo(0x12));
        Assert.That(Mem.U8(destino + 2), Is.EqualTo(0x56));

        PsyQ.memcpy_80075320(destino + 8, origem, 3);
        Assert.That(Mem.U8(destino + 8), Is.EqualTo(0x12));
        Assert.That(Mem.U8(destino + 10), Is.EqualTo(0x56));
    }

    [Test]
    public void Memmove_trata_sobreposicao_nas_duas_direcoes()
    {
        const uint buffer = 0x80010000;
        Mem.EscreverTexto(buffer, "ABCDE");

        Assert.That(PsyQ.memmove(buffer + 1, buffer, 4), Is.EqualTo(buffer + 1));
        Assert.That(Mem.LerTexto(buffer), Is.EqualTo("AABCD"));

        Assert.That(PsyQ.memmove(buffer, buffer + 1, 5), Is.EqualTo(buffer));
        Assert.That(Mem.LerTexto(buffer), Is.EqualTo("ABCD"));
    }

    [Test]
    public void Memcmp_compara_bytes_sem_sinal_e_preserva_o_do_while_da_referencia()
    {
        const uint a = 0x80010000;
        const uint b = 0x80010100;
        Mem.W8(a, 0x7F);
        Mem.W8(b, 0x80);
        Assert.That(PsyQ.memcmp(a, b, 1), Is.EqualTo(-1));

        Mem.W8(a, 0x81);
        Assert.That(PsyQ.memcmp(a, b, 1), Is.EqualTo(1));

        Mem.W8(a, 0x80);
        Assert.That(PsyQ.memcmp(a, b, 3), Is.EqualTo(0));
        Mem.W8(a, 0x7F);
        Assert.That(PsyQ.memcmp(a, b, 0), Is.EqualTo(-1));
    }

    [Test]
    public void Strcpy_strcat_e_strlen_formam_ABCDE()
    {
        const uint origem = 0x80010000;
        const uint destino = 0x80010100;
        Mem.EscreverTexto(origem, "ABC");
        Mem.EscreverTexto(origem + 0x20, "DE");

        Assert.That(PsyQ.strcpy(destino, origem), Is.EqualTo(destino));
        Assert.That(PsyQ.strcat(destino, origem + 0x20), Is.EqualTo(destino));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("ABCDE"));
        Assert.That(PsyQ.strlen(destino), Is.EqualTo(5));
    }

    [Test]
    public void Memchr_strcmp_e_strncmp_comparam_textos_e_bytes()
    {
        const uint a = 0x80010000;
        const uint b = 0x80010100;
        Mem.EscreverTexto(a, "ABx");
        Mem.EscreverTexto(b, "ABy");

        Assert.That(PsyQ.memchr(a, 'B', 3), Is.EqualTo(a + 1));
        Assert.That(PsyQ.memchr(a, 'Z', 3), Is.EqualTo(0u));
        Assert.That(PsyQ.strcmp(a, b), Is.LessThan(0));
        Assert.That(PsyQ.strncmp(a, b, 2), Is.EqualTo(0));
        Assert.That(PsyQ.strncmp(a, b, 3), Is.LessThan(0));
    }

    [Test]
    public void Sprintf_formata_valores_textos_largura_precisao_e_retorno()
    {
        const uint destino = 0x80010100;
        const uint formato = 0x80010200;
        const uint texto = 0x80010300;

        Mem.EscreverTexto(formato, "%d");
        Assert.That(PsyQ.sprintf(destino, formato, unchecked((uint)-5)), Is.EqualTo(2));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("-5"));

        Mem.EscreverTexto(formato, "%04x");
        Assert.That(PsyQ.sprintf(destino, formato, 0xAB), Is.EqualTo(4));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("00ab"));

        Mem.EscreverTexto(formato, "%3d|");
        Assert.That(PsyQ.sprintf(destino, formato, 7), Is.EqualTo(4));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("  7|"));

        Mem.EscreverTexto(texto, "HAWK");
        Mem.EscreverTexto(formato, "%s-%c");
        Assert.That(PsyQ.sprintf(destino, formato, texto, 0x41), Is.EqualTo(6));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("HAWK-A"));

        Mem.EscreverTexto(formato, "%2.2x");
        Assert.That(PsyQ.sprintf(destino, formato, 5), Is.EqualTo(2));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("05"));

        Mem.EscreverTexto(formato, "%08x");
        Assert.That(PsyQ.sprintf(destino, formato, 0xAB), Is.EqualTo(8));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("000000ab"));

        Mem.EscreverTexto(texto, "HA");
        Mem.EscreverTexto(formato, "%-4s");
        Assert.That(PsyQ.sprintf(destino, formato, texto), Is.EqualTo(4));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("HA  "));

        Mem.EscreverTexto(formato, "%%");
        Assert.That(PsyQ.sprintf(destino, formato), Is.EqualTo(1));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("%"));

        Mem.EscreverTexto(formato, "%p");
        Assert.That(PsyQ.sprintf(destino, formato, 0xAB), Is.EqualTo(8));
        Assert.That(Mem.LerTexto(destino), Is.EqualTo("000000AB"));
    }

    [Test]
    public void Sprintf_despacho_encaminha_argumentos_da_pilha_e_formato_desconhecido_para_na_referencia()
    {
        const uint enderecoSprintf = 0x8006D4A4;
        const uint destino = 0x80010100;
        const uint formato = 0x80010200;

        Despacho.Limpar();
        try
        {
            Despacho.Registrar(typeof(PsyQ).Assembly);
            Assert.That(Despacho.QuantidadeDeParametros(enderecoSprintf), Is.EqualTo(8));

            Mem.EscreverTexto(formato, "%d%d%d%d%d%d");
            Assert.That(Despacho.Chamar(enderecoSprintf, destino, formato, 1, 2, 3, 4, 5, 6), Is.EqualTo(6u));
            Assert.That(Mem.LerTexto(destino), Is.EqualTo("123456"));

            Mem.EscreverTexto(formato, "antes%qdepois");
            Assert.That(Despacho.Chamar(enderecoSprintf, destino, formato), Is.EqualTo(5u));
            Assert.That(Mem.LerTexto(destino), Is.EqualTo("antes"));
        }
        finally
        {
            Despacho.Limpar();
        }
    }
}
