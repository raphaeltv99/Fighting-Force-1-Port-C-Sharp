using System.Buffers.Binary;
using FF1.App;
using FF1.Psx;

namespace FF1.Tests;

public sealed class TexturasHdTests
{
    [Test]
    public void Recorte_depende_de_clut_e_nao_vaza_para_a_faixa_vizinha()
    {
        var entrada = CriarRecorte(new(96, 80, 127, 111));
        var recortes = new RecortesTexturasHd(new[] { entrada });
        Assert.That(recortes.Procurar(entrada.Hash, 254, 0, 501, new(96, 80, 127, 111), out var alvo), Is.True);
        Assert.That(alvo, Is.SameAs(entrada));
        Assert.That(recortes.Procurar(entrada.Hash, 254, 0, 501, new(96, 112, 127, 143), out alvo), Is.True);
        Assert.That(alvo, Is.Null);
        Assert.That(recortes.Procurar(entrada.Hash, 254, 16, 501, new(96, 80, 127, 111), out alvo), Is.False);
        Assert.That(alvo, Is.Null);
        Assert.That(recortes.Procurar(entrada.Hash, 254, 0, 501, null, out alvo), Is.True);
        Assert.That(alvo, Is.Null);
    }

    [Test]
    public void Primitiva_que_cruza_recorte_ou_tem_duas_correspondencias_mantem_original()
    {
        var entrada = CriarRecorte(new(96, 80, 127, 111));
        var recortes = new RecortesTexturasHd(new[] { entrada, CriarRecorte(new(100, 90, 115, 110)) });
        foreach (var uv in new LimitesUvHd[] { new(96, 80, 127, 112), new(100, 90, 115, 110), new(94, 85, 110, 95) })
        {
            Assert.That(recortes.Procurar(entrada.Hash, 254, 0, 501, uv, out var alvo), Is.True);
            Assert.That(alvo, Is.Null);
        }
    }

    [Test]
    public void Manifesto_recusa_caminho_externo_e_recorte_invertido()
    {
        var entrada = CriarRecorte(new(96, 80, 127, 111));
        Assert.Throws<InvalidDataException>(() => new RecortesTexturasHd(
            new[] { entrada with { Arquivo = "../textura.png" } }));
        Assert.Throws<InvalidDataException>(() => new RecortesTexturasHd(
            new[] { CriarRecorte(new(127, 80, 96, 111)) }));
    }

    private static EntradaRecorteHd CriarRecorte(RecorteUvHd recorte) =>
        new(new string('a', 64), 254, 0, 501, recorte, "carro.png", 64, 64, "carro", "teste", "teste");

    [TestCase(false)]
    [TestCase(true)]
    public void Pacote_indisponivel_mantem_textura_original_sem_criar_pasta(bool caminhoOcupado)
    {
        string caminho = Path.Combine(Path.GetTempPath(), $"ff1-hd-{Guid.NewGuid():N}");
        if (caminhoOcupado) File.WriteAllText(caminho, "arquivo no lugar da pasta");
        try
        {
            using var catalogo = new CatalogoTexturasHd(new ConfiguracaoVideo
                { TexturasHd = true, PastaTexturasHd = caminho }, null);
            var vram = new ushort[1024 * 512];
            Assert.That(catalogo.ObterTexturaGpu(vram, 0, 0, false, null), Is.Null);
            Assert.That(Directory.Exists(caminho), Is.False);
        }
        finally { if (caminhoOcupado) File.Delete(caminho); }
    }

    [Test]
    public void Substituicao_contextual_2d_nao_atinge_a_mesma_pagina_em_3d()
    {
        string pasta = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"texturas-{Guid.NewGuid():N}");
        Directory.CreateDirectory(pasta);
        string somenteHud = Path.Combine(pasta, "pagina.2d.png");
        File.WriteAllBytes(somenteHud, new byte[] { 1 });
        try
        {
            Assert.Multiple(() =>
            {
                Assert.That(CatalogoTexturasHd.EncontrarSubstituicao(pasta, "pagina", false), Is.EqualTo(somenteHud));
                Assert.That(CatalogoTexturasHd.EncontrarSubstituicao(pasta, "pagina", true), Is.Null,
                    "uma página de HUD não pode trocar um modelo ou cenário com o mesmo hash");
            });
        }
        finally { Directory.Delete(pasta, true); }
    }

    [Test]
    public void Pacote_antigo_sem_contexto_continua_compativel()
    {
        string pasta = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"texturas-{Guid.NewGuid():N}");
        Directory.CreateDirectory(pasta);
        string legado = Path.Combine(pasta, "pagina.png");
        File.WriteAllBytes(legado, new byte[] { 1 });
        try
        {
            Assert.Multiple(() =>
            {
                Assert.That(CatalogoTexturasHd.EncontrarSubstituicao(pasta, "pagina", false), Is.EqualTo(legado));
                Assert.That(CatalogoTexturasHd.EncontrarSubstituicao(pasta, "pagina", true), Is.EqualTo(legado));
            });
        }
        finally { Directory.Delete(pasta, true); }
    }

    [Test]
    public void Decodificador_4_bits_gera_rgba_e_hash_dependente_da_paleta()
    {
        var vram = new ushort[1024 * 512];
        vram[0] = 0x1111;
        vram[300 * 1024 + 1] = 0x001F;

        TexturaPs1Decodificada primeira = DecodificadorTexturaPs1.Decodificar(vram, 0, 0, 0, 300);
        Assert.Multiple(() =>
        {
            Assert.That(primeira.Rgba[..4], Is.EqualTo(new byte[] { 248, 0, 0, 255 }));
            Assert.That(primeira.Hash, Has.Length.EqualTo(64));
        });

        vram[300 * 1024 + 1] = 0x03E0;
        TexturaPs1Decodificada segunda = DecodificadorTexturaPs1.Decodificar(vram, 0, 0, 0, 300);
        Assert.That(segunda.Hash, Is.Not.EqualTo(primeira.Hash));
    }

    [Test]
    public void Gravador_png_rgba_produz_assinatura_e_dimensoes_validas()
    {
        string caminho = Path.Combine(TestContext.CurrentContext.WorkDirectory,
            $"textura-{Guid.NewGuid():N}.png");
        try
        {
            PngRgba.Salvar(caminho, 2, 1, new byte[] { 255, 0, 0, 255, 0, 255, 0, 0 });
            byte[] bytes = File.ReadAllBytes(caminho);
            Assert.Multiple(() =>
            {
                Assert.That(bytes[..8], Is.EqualTo(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }));
                Assert.That(BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4)), Is.EqualTo(2));
                Assert.That(BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4)), Is.EqualTo(1));
            });
        }
        finally
        {
            if (File.Exists(caminho)) File.Delete(caminho);
        }
    }
}
