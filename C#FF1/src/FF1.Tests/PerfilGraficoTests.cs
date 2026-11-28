using System.Buffers.Binary;
using FF1.App;
using FF1.Psx;
using FF1.Runtime;

namespace FF1.Tests;

[TestFixture]
public sealed class PerfilGraficoTests
{
    [TestCase(FiltroVideo.Nearest, false, FiltroVideo.Nearest)]
    [TestCase(FiltroVideo.Bilinear, false, FiltroVideo.Bilinear)]
    [TestCase(FiltroVideo.Bicubico, false, FiltroVideo.Bilinear)]
    [TestCase(FiltroVideo.Fxaa, false, FiltroVideo.Bilinear)]
    [TestCase(FiltroVideo.Bicubico, true, FiltroVideo.Bicubico)]
    [TestCase(FiltroVideo.Fxaa, true, FiltroVideo.Fxaa)]
    public void Filtro_de_saida_tem_retorno_bilinear_quando_o_shader_falha(
        FiltroVideo pedido, bool disponivel, FiltroVideo esperado) =>
        Assert.That(JanelaRaylib.FiltroComFallback(pedido, disponivel), Is.EqualTo(esperado));

    [Test]
    public void Limite_do_framebuffer_equivale_ao_centro_dos_texels_de_borda()
    {
        var fonte = new Raylib_cs.Rectangle(1280, 4, 1280, 1024);
        Assert.That(JanelaRaylib.LimitesDaFonte(fonte), Is.EqualTo(new System.Numerics.Vector4(
            1280.5f, 4.5f, 2559.5f, 1027.5f)));
    }

    [Test]
    public void Fiel_restaura_apresentacao_sem_mudar_janela_ou_pasta_hd()
    {
        var v = new ConfiguracaoVideo
        {
            Modo = ModoTela.SemBorda,
            Largura = 2560,
            Altura = 1440,
            VSync = false,
            PastaTexturasHd = Path.GetFullPath("pacote-hd"),
            TexturasHd = true,
            EscalaInterna = 8,
            GeometriaPrecisa = true,
            TexturasPerspectiva = true,
            Widescreen = true,
            Interpolar60 = true,
            Filtro = FiltroVideo.Fxaa
        };

        v.AplicarPerfil(PerfilGrafico.Fiel);

        Assert.Multiple(() =>
        {
            Assert.That(v.PerfilAtual, Is.EqualTo(PerfilGrafico.Fiel));
            Assert.That(v.EscalaInterna, Is.EqualTo(1));
            Assert.That(v.RenderizadorModerno, Is.True);
            Assert.That(v.TexturasHd, Is.False);
            Assert.That(v.GeometriaPrecisa || v.TexturasPerspectiva || v.Widescreen || v.Interpolar60, Is.False);
            Assert.That(v.Filtro, Is.EqualTo(FiltroVideo.Nearest));
            Assert.That(v.Proporcao, Is.EqualTo(ProporcaoVideo.Original4Por3));
            Assert.That((v.Modo, v.Largura, v.Altura, v.VSync), Is.EqualTo((ModoTela.SemBorda, 2560, 1440, false)));
            Assert.That(v.PastaTexturasHd, Does.EndWith("pacote-hd"));
        });
    }

    [Test]
    public void Moderno_usa_opcoes_existentes_e_ajuste_individual_vira_personalizado()
    {
        var v = new ConfiguracaoVideo { TexturasHd = true };
        v.AplicarPerfil(PerfilGrafico.Moderno);

        Assert.Multiple(() =>
        {
            Assert.That(v.PerfilAtual, Is.EqualTo(PerfilGrafico.Moderno));
            Assert.That(v.EscalaInterna, Is.EqualTo(4));
            Assert.That(v.RenderizadorModerno, Is.True);
            Assert.That(v.GeometriaPrecisa, Is.True);
            Assert.That(v.TexturasPerspectiva, Is.True);
            Assert.That(v.Widescreen, Is.False, "widescreen altera a RAM e continua como ajuste independente");
            Assert.That(v.Filtro, Is.EqualTo(FiltroVideo.Fxaa));
            Assert.That(v.Interpolar60, Is.False, "T15.1 excluiu 60 FPS do perfil enquanto houver triângulos pretos");
            Assert.That(v.TexturasHd, Is.True, "pacote externo continua independente do perfil");
        });

        v.EscalaInterna = 8;
        Assert.That(v.PerfilAtual, Is.EqualTo(PerfilGrafico.Personalizado));
        Assert.Throws<ArgumentException>(() => v.AplicarPerfil(PerfilGrafico.Personalizado));
    }

    [Test]
    public void Linha_de_comando_aplica_perfil_antes_dos_ajustes_explicitos()
    {
        var c = new ConfiguracaoUsuario();
        Opcoes.Ler(new[] { "--sem-janela", "--perfil-grafico", "moderno", "--escala-interna", "2", "--60fps" })
            .AplicarConfiguracao(c);

        Assert.Multiple(() =>
        {
            Assert.That(c.Video.EscalaInterna, Is.EqualTo(2));
            Assert.That(c.Video.Interpolar60, Is.True);
            Assert.That(c.Video.PerfilAtual, Is.EqualTo(PerfilGrafico.Personalizado));
        });
        Assert.Throws<ArgumentException>(() => Opcoes.Ler(new[] { "--perfil-grafico", "personalizado" }));
    }

    [Test]
    public void Configuracao_v3_migra_sem_sobrescrever_opcoes_individuais()
    {
        string pasta = Path.Combine(Path.GetTempPath(), "ff1_perfil_migracao", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pasta);
        try
        {
            string caminho = Path.Combine(pasta, "configuracao.json");
            File.WriteAllText(caminho,
                "{\"Versao\":3,\"Video\":{\"EscalaInterna\":3,\"RenderizadorModerno\":true," +
                "\"GeometriaPrecisa\":true,\"TexturasPerspectiva\":false,\"Widescreen\":false," +
                "\"Interpolar60\":false,\"Filtro\":1}}");
            ConfiguracaoUsuario c = ArmazenamentoConfiguracao.Carregar(caminho);
            Assert.Multiple(() =>
            {
                Assert.That(c.Versao, Is.EqualTo(4));
                Assert.That(c.Video.EscalaInterna, Is.EqualTo(3));
                Assert.That(c.Video.GeometriaPrecisa, Is.True);
                Assert.That(c.Video.Filtro, Is.EqualTo(FiltroVideo.Bilinear));
                Assert.That(c.Video.PerfilAtual, Is.EqualTo(PerfilGrafico.Personalizado));
            });
        }
        finally { Directory.Delete(pasta, true); }
    }

    [Test]
    public void Perfis_desenham_a_mesma_vram_canonica_e_nao_tocam_ram()
    {
        Mem.W32(0x80001000, 0x12345678);
        byte[] ram = (byte[])Mem.Ram.Clone();
        var fiel = new ConfiguracaoVideo(); fiel.AplicarPerfil(PerfilGrafico.Fiel);
        var moderno = new ConfiguracaoVideo(); moderno.AplicarPerfil(PerfilGrafico.Moderno);
        try
        {
            PsyQ.ResetGraph(0);
            Gpu.ConfigurarEscalaInterna(fiel.EscalaInterna);
            Gpu.ExecutarGp0(new[] { 0x200000FFu, 0x00010001u, 0x00010008u, 0x00080001u });
            ushort[] vramFiel = (ushort[])Gpu.Vram.Clone();

            PsyQ.ResetGraph(0);
            Gpu.ConfigurarEscalaInterna(moderno.EscalaInterna);
            Gpu.ExecutarGp0(new[] { 0x200000FFu, 0x00010001u, 0x00010008u, 0x00080001u });

            Assert.Multiple(() =>
            {
                Assert.That(Gpu.Vram, Is.EqualTo(vramFiel));
                Assert.That(Mem.Ram, Is.EqualTo(ram));
            });
        }
        finally { PsyQ.ResetGraph(0); Gpu.ConfigurarEscalaInterna(1); }
    }

    [Test]
    public void Comparador_gera_painel_e_metricas_deterministas()
    {
        string pasta = Path.Combine(Path.GetTempPath(), "ff1_comparar_capturas", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(pasta);
        try
        {
            string a = Path.Combine(pasta, "a.png"), b = Path.Combine(pasta, "b.png"), saida = Path.Combine(pasta, "comparacao.png");
            PngRgba.Salvar(a, 2, 1, new byte[] { 0, 0, 0, 255, 255, 0, 0, 255 });
            PngRgba.Salvar(b, 2, 1, new byte[] { 0, 0, 0, 255, 0, 255, 0, 255 });

            MetricasCapturas m = ComparadorCapturas.Comparar(a, b, saida);
            byte[] png = File.ReadAllBytes(saida);
            Assert.Multiple(() =>
            {
                Assert.That(m.PixelsDiferentes, Is.EqualTo(50).Within(0.001));
                Assert.That(m.DiferencaMedia, Is.EqualTo(85).Within(0.001));
                Assert.That(m.DiferencaMaxima, Is.EqualTo(255));
                Assert.That(m.PixelsAcima24, Is.EqualTo(50).Within(0.001));
                Assert.That(BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4)), Is.EqualTo(6),
                    "painel = primeira + segunda + diferença");
                Assert.That(BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4)), Is.EqualTo(1));
            });
        }
        finally { Directory.Delete(pasta, true); }
    }
}
