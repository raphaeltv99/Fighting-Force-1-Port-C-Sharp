using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

[NonParallelizable]
public class GpuTests
{
    private static uint _argumentoCallback;

    [SetUp]
    public void Antes()
    {
        Gpu.ConfigurarEscalaInterna(1);
        Mem.Zerar();
        Array.Clear(Gpu.Vram);
    }

    [TearDown]
    public void Depois() => Gpu.ConfigurarEscalaInterna(1);

    [Test]
    public void ExecutarLista_executa_pacote_de_preenchimento_GP0()
    {
        const uint ot = 0x80100000;
        Mem.W32(ot, (3u << 24) | 0x00FFFFFF);
        Mem.W32(ot + 4, 0x020000FF);
        Mem.W32(ot + 8, 16);
        Mem.W32(ot + 12, (2u << 16) | 16);

        Gpu.ExecutarLista(ot);

        Assert.That(Gpu.Vram[16], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[1024 + 31], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[2 * 1024 + 16], Is.EqualTo(0));
    }

    [Test]
    public void ExecutarGp0_atualiza_estado_dos_comandos_E1_a_E6()
    {
        Gpu.ExecutarGp0(new[]
        {
            0xE1000FEFu,
            0xE2000000u | (17u << 15) | (9u << 10) | (7u << 5) | 3u,
            0xE3000000u | (12u << 10) | 11u,
            0xE4000000u | (24u << 10) | 23u,
            0xE5000000u | (0x7FDu << 11) | 0x7FEu,
            0xE6000003u
        });

        Assert.That(Gpu.Texpage, Is.EqualTo(0x1EF));
        Assert.That(Gpu.ModoSemitransparencia, Is.EqualTo(3));
        Assert.That(Gpu.ProfundidadeTextura, Is.EqualTo(3));
        Assert.That(Gpu.Dither, Is.True);
        Assert.That(Gpu.DesenharNaAreaExibida, Is.True);
        Assert.That(Gpu.TexturaDesligada, Is.True);
        Assert.That(Gpu.JanelaMascaraX, Is.EqualTo(3));
        Assert.That(Gpu.JanelaMascaraY, Is.EqualTo(7));
        Assert.That(Gpu.JanelaDesvioX, Is.EqualTo(9));
        Assert.That(Gpu.JanelaDesvioY, Is.EqualTo(17));
        Assert.That((Gpu.AreaX1, Gpu.AreaY1, Gpu.AreaX2, Gpu.AreaY2), Is.EqualTo((11, 12, 23, 24)));
        Assert.That((Gpu.OffsetX, Gpu.OffsetY), Is.EqualTo((-2, -3)));
        Assert.That(Gpu.ForcarBitMascara, Is.True);
        Assert.That(Gpu.VerificarBitMascara, Is.True);
    }

    [Test]
    public void Retangulo_solido_converte_cor_e_respeita_area_e_offset()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0xE5000000u,
            0x60FF0000u,
            (10u << 16) | 10u,
            (4u << 16) | 4u
        });

        Assert.That(Gpu.Vram[10 * 1024 + 10], Is.EqualTo(0x7C00));
        Assert.That(Gpu.Vram[13 * 1024 + 13], Is.EqualTo(0x7C00));
        Assert.That(Gpu.Vram[14 * 1024 + 10], Is.EqualTo(0));
    }

    [Test]
    public void Sprite_cru_de_15_bits_copia_os_pixels_da_textura()
    {
        ConfigurarAreaTotal();
        for (int i = 0; i < 4; i++)
            Gpu.Vram[512 + i] = (ushort)(i + 1);

        Gpu.ExecutarGp0(new[]
        {
            0xE1000108u,
            0x65000000u,
            0u,
            0u,
            0x00010004u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(1));
        Assert.That(Gpu.Vram[1], Is.EqualTo(2));
        Assert.That(Gpu.Vram[2], Is.EqualTo(3));
        Assert.That(Gpu.Vram[3], Is.EqualTo(4));
    }

    [Test]
    public void Sprite_cru_de_4_bits_usa_a_paleta_CLUT()
    {
        ConfigurarAreaTotal();
        for (int i = 0; i < 4; i++)
            Gpu.Vram[500 * 1024 + i] = (ushort)(0x1111 * (i + 1));
        Gpu.Vram[640] = 0x3210;

        Gpu.ExecutarGp0(new[]
        {
            0xE100000Au,
            0x65000000u,
            0u,
            0x7D000000u,
            0x00010004u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x1111));
        Assert.That(Gpu.Vram[1], Is.EqualTo(0x2222));
        Assert.That(Gpu.Vram[2], Is.EqualTo(0x3333));
        Assert.That(Gpu.Vram[3], Is.EqualTo(0x4444));
    }

    [Test]
    public void Sprite_de_8_bits_aplica_janela_modulacao_e_transparencia()
    {
        ConfigurarAreaTotal();
        Gpu.Vram[772] = 0x0001;
        Gpu.Vram[500 * 1024 + 1] = 0x03E0;

        Gpu.ExecutarGp0(new[]
        {
            0xE100008Cu,
            0xE2000401u,
            0x64804000u,
            0u,
            0x7D000000u,
            0x00010002u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x01E0));
        Assert.That(Gpu.Vram[1], Is.EqualTo(0));
    }

    [Test]
    public void Triangulo_plano_usa_centros_de_pixel_e_limite_superior_esquerdo()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x200000FFu,
            0u,
            8u,
            8u << 16
        });

        Assert.That(Gpu.Vram[1024 + 1], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[7 * 1024 + 7], Is.EqualTo(0));
        Assert.That(Gpu.Vram.Count(pixel => pixel == 0x001F), Is.InRange(28, 36));
    }

    [Test]
    public void Quadrilatero_plano_cobre_exatamente_dezesseis_pixels()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x280000FFu,
            0u,
            4u,
            4u << 16,
            (4u << 16) | 4u
        });

        Assert.That(Gpu.Vram.Count(pixel => pixel == 0x001F), Is.EqualTo(16));
    }

    [Test]
    public void Triangulo_Gouraud_interpole_a_cor_entre_os_vertices()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x30000000u,
            0u,
            0x00FFFFFFu,
            8u,
            0x00FFFFFFu,
            8u << 16
        });

        Assert.That(Gpu.Vram[0], Is.LessThan(Gpu.Vram[6]));
    }

    [Test]
    public void Quadrilatero_texturizado_cru_de_15_bits_copia_a_textura_4_por_4()
    {
        ConfigurarAreaTotal();
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
                Gpu.Vram[y * 1024 + 512 + x] = (ushort)(y * 4 + x + 1);
        }

        Gpu.ExecutarGp0(new[]
        {
            0x2D000000u,
            0u,
            0u,
            4u,
            0x01080004u,
            4u << 16,
            4u << 8,
            (4u << 16) | 4u,
            (4u << 8) | 4u
        });

        Assert.That(Gpu.Texpage, Is.EqualTo(0x108));
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
                Assert.That(Gpu.Vram[y * 1024 + x], Is.EqualTo(y * 4 + x + 1));
        }
    }

    [Test]
    public void Retangulo_semitransparente_modo_zero_mistura_metade()
    {
        ConfigurarAreaTotal();
        Gpu.Vram[0] = 0x7FFF;

        Gpu.ExecutarGp0(new[]
        {
            0xE1000000u,
            0x62000000u,
            0u,
            0x00010001u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x3DEF));
    }

    [Test]
    public void Retangulo_semitransparente_modo_um_soma_canais()
    {
        ConfigurarAreaTotal();
        Gpu.Vram[0] = 0x0421;

        Gpu.ExecutarGp0(new[]
        {
            0xE1000020u,
            0x62080808u,
            0u,
            0x00010001u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x0842));
    }

    [Test]
    public void Mascara_impede_escrita_sobre_pixel_marcado_e_pode_marcar_o_novo_pixel()
    {
        ConfigurarAreaTotal();
        Gpu.Vram[0] = 0x8001;
        Gpu.ExecutarGp0(new[]
        {
            0xE6000002u,
            0x60FF0000u,
            0u,
            0x00010001u
        });
        Assert.That(Gpu.Vram[0], Is.EqualTo(0x8001));

        Gpu.ExecutarGp0(new[]
        {
            0xE6000001u,
            0x60FF0000u,
            0u,
            0x00010001u
        });
        Assert.That(Gpu.Vram[0], Is.EqualTo(0xFC00));
    }

    [Test]
    public void Textura_semitransparente_so_mistura_com_texel_STP()
    {
        ConfigurarAreaTotal();
        Gpu.Vram[512] = 0x001F;
        Gpu.Vram[0] = 0x7FFF;
        Gpu.ExecutarGp0(new[]
        {
            0xE1000108u,
            0x67000000u,
            0u,
            0u,
            0x00010001u
        });
        Assert.That(Gpu.Vram[0], Is.EqualTo(0x001F));

        Gpu.Vram[512] = 0x801F;
        Gpu.Vram[0] = 0x7FFF;
        Gpu.ExecutarGp0(new[]
        {
            0x67000000u,
            0u,
            0u,
            0x00010001u
        });
        Assert.That(Gpu.Vram[0], Is.EqualTo(0x3DFE));
    }

    [Test]
    public void Linha_Bresenham_inclui_os_dois_extremos()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x400000FFu,
            0u,
            (3u << 16) | 3u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[1024 + 1], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[2 * 1024 + 2], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[3 * 1024 + 3], Is.EqualTo(0x001F));
    }

    [Test]
    public void Polilinha_simples_termina_no_marcador_e_liga_os_segmentos()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x480000FFu,
            0u,
            3u,
            (3u << 16) | 3u,
            0x50005000u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[3], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[3 * 1024 + 3], Is.EqualTo(0x001F));
    }

    [Test]
    public void Linha_Gouraud_interpole_entre_as_cores_dos_extremos()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x500000FFu,
            0u,
            0x00FF0000u,
            (3u << 16) | 3u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[3 * 1024 + 3], Is.EqualTo(0x7C00));
    }

    [Test]
    public void Polilinha_Gouraud_lê_cores_e_vertices_ate_o_marcador()
    {
        ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[]
        {
            0x580000FFu,
            0u,
            0x00FF0000u,
            3u,
            0x0000FF00u,
            (3u << 16) | 3u,
            0x50005000u
        });

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[3], Is.EqualTo(0x7C00));
        Assert.That(Gpu.Vram[3 * 1024 + 3], Is.EqualTo(0x03E0));
    }

    [Test]
    public void LoadImage_e_StoreImage_transferem_oito_pixels_entre_RAM_e_VRAM()
    {
        const uint rect = 0x80100000;
        const uint origem = 0x80100100;
        const uint destino = 0x80100200;
        EscreverRect(rect, 20, 30, 4, 2);
        for (int i = 0; i < 8; i++)
            Mem.W16(origem + (uint)(i * 2), (ushort)(0x1000 + i));

        Assert.That(PsyQ.LoadImage(rect, origem), Is.EqualTo(0u));
        for (int i = 0; i < 8; i++)
            Assert.That(Gpu.Vram[30 * 1024 + 20 + i % 4 + (i / 4) * 1024], Is.EqualTo(0x1000 + i));

        Assert.That(PsyQ.StoreImage(rect, destino), Is.EqualTo(0u));
        for (int i = 0; i < 8; i++)
            Assert.That(Mem.U16(destino + (uint)(i * 2)), Is.EqualTo(0x1000 + i));
    }

    [Test]
    public void MoveImage_preserva_os_dados_ao_sobrepor_a_origem()
    {
        const uint rect = 0x80100000;
        EscreverRect(rect, 10, 20, 3, 1);
        Gpu.Vram[20 * 1024 + 10] = 1;
        Gpu.Vram[20 * 1024 + 11] = 2;
        Gpu.Vram[20 * 1024 + 12] = 3;

        Assert.That(PsyQ.MoveImage(rect, 11, 20), Is.EqualTo(0u));
        Assert.That(Gpu.Vram[20 * 1024 + 11], Is.EqualTo(1));
        Assert.That(Gpu.Vram[20 * 1024 + 12], Is.EqualTo(2));
        Assert.That(Gpu.Vram[20 * 1024 + 13], Is.EqualTo(3));
    }

    [Test]
    public void ClearImage_converte_cor_e_preenche_a_area()
    {
        const uint rect = 0x80100000;
        EscreverRect(rect, 5, 6, 2, 2);

        Assert.That(PsyQ.ClearImage(rect, 255, 0, 0), Is.EqualTo(0u));
        Assert.That(Gpu.Vram[6 * 1024 + 5], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[7 * 1024 + 6], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[8 * 1024 + 5], Is.EqualTo(0));
    }

    [Test]
    public void GP0_A0_copia_palavras_empacotadas_para_VRAM()
    {
        Gpu.ExecutarGp0(new[]
        {
            0xA0000000u,
            (10u << 16) | 10u,
            (2u << 16) | 2u,
            0x22221111u,
            0x44443333u
        });

        Assert.That(Gpu.Vram[10 * 1024 + 10], Is.EqualTo(0x1111));
        Assert.That(Gpu.Vram[10 * 1024 + 11], Is.EqualTo(0x2222));
        Assert.That(Gpu.Vram[11 * 1024 + 10], Is.EqualTo(0x3333));
        Assert.That(Gpu.Vram[11 * 1024 + 11], Is.EqualTo(0x4444));
    }

    [Test]
    public void GP0_80_copia_retangulo_VRAM_com_sobreposicao()
    {
        Gpu.Vram[20] = 1;
        Gpu.Vram[21] = 2;
        Gpu.Vram[22] = 3;

        Gpu.ExecutarGp0(new[]
        {
            0x80000000u,
            20u,
            21u,
            0x00010003u
        });

        Assert.That(Gpu.Vram[21], Is.EqualTo(1));
        Assert.That(Gpu.Vram[22], Is.EqualTo(2));
        Assert.That(Gpu.Vram[23], Is.EqualTo(3));
    }

    [Test]
    public void PutDrawEnv_atualiza_estado_e_limpa_o_clip_quando_isbg_esta_ligado()
    {
        const uint env = 0x80100000;
        EscreverRect(env, 2, 3, 8, 8);
        Mem.W16(env + 8, 5);
        Mem.W16(env + 10, 6);
        EscreverRect(env + 0x0C, 16, 24, 32, 40);
        Mem.W16(env + 0x14, 0x108);
        Mem.W8(env + 0x16, 1);
        Mem.W8(env + 0x17, 1);
        Mem.W8(env + 0x18, 1);
        Mem.W8(env + 0x19, 255);
        Mem.W8(env + 0x1A, 0);
        Mem.W8(env + 0x1B, 0);

        Assert.That(PsyQ.PutDrawEnv(env), Is.EqualTo(env));

        Assert.That((Gpu.AreaX1, Gpu.AreaY1, Gpu.AreaX2, Gpu.AreaY2), Is.EqualTo((2, 3, 9, 10)));
        Assert.That((Gpu.OffsetX, Gpu.OffsetY), Is.EqualTo((5, 6)));
        Assert.That(Gpu.Texpage, Is.EqualTo(0x108));
        Assert.That((Gpu.JanelaMascaraX, Gpu.JanelaMascaraY), Is.EqualTo((2, 3)));
        Assert.That((Gpu.JanelaDesvioX, Gpu.JanelaDesvioY), Is.EqualTo((28, 27)));
        Assert.That(Gpu.Dither, Is.True);
        Assert.That(Gpu.DesenharNaAreaExibida, Is.True);
        for (int y = 3; y < 11; y++)
        {
            for (int x = 2; x < 10; x++)
                Assert.That(Gpu.Vram[y * 1024 + x], Is.EqualTo(0x001F));
        }
        Assert.That(Gpu.Vram[2 * 1024 + 2], Is.EqualTo(0));
    }

    [Test]
    public void PutDispEnv_e_SetDispMask_configuram_a_apresentacao()
    {
        const uint env = 0x80100000;
        EscreverRect(env, 40, 50, 320, 240);
        Mem.W8(env + 0x10, 1);
        Mem.W8(env + 0x11, 1);

        PsyQ.PutDispEnv(env);
        PsyQ.SetDispMask(1);

        Assert.That((Gpu.ExibicaoX, Gpu.ExibicaoY, Gpu.ExibicaoLargura, Gpu.ExibicaoAltura),
            Is.EqualTo((40, 50, 320, 240)));
        Assert.That(Gpu.ExibicaoEntrelaçada, Is.True);
        Assert.That(Gpu.Exibicao24Bits, Is.True);
        Assert.That(Gpu.ExibicaoLigada, Is.True);
    }

    [Test]
    public void ResetGraph_limpa_estado_e_so_limpa_VRAM_no_modo_zero()
    {
        Gpu.Vram[0] = 0x1234;
        PsyQ.PutDispEnv(0x80100000);
        PsyQ.ResetGraph(1);
        Assert.That(Gpu.Vram[0], Is.EqualTo(0x1234));
        Assert.That(Gpu.ExibicaoLargura, Is.EqualTo(0));

        PsyQ.PutDispEnv(0x80100000);
        PsyQ.ResetGraph(0);
        Assert.That(Gpu.Vram[0], Is.EqualTo(0));
        Assert.That(Gpu.ExibicaoLargura, Is.EqualTo(0));
    }

    [Test]
    public void DrawPrim_executa_o_pacote_apos_o_cabecalho()
    {
        const uint prim = 0x80100000;
        ConfigurarAreaTotal();
        Mem.W8(prim + 3, 3);
        Mem.W32(prim + 4, 0x400000FF);
        Mem.W32(prim + 8, 0);
        Mem.W32(prim + 12, (1u << 16) | 1u);

        PsyQ.DrawPrim(prim);

        Assert.That(Gpu.Vram[0], Is.EqualTo(0x001F));
        Assert.That(Gpu.Vram[1025], Is.EqualTo(0x001F));
    }

    [Test]
    public void DrawOTag_chama_o_callback_de_DrawSync_apos_a_lista()
    {
        const uint ot = 0x80100000;
        Mem.W32(ot, (1u << 24) | 0x00FFFFFF);
        Mem.W32(ot + 4, 0u);
        _argumentoCallback = uint.MaxValue;
        Despacho.Limpar();
        Despacho.Registrar(typeof(GpuTests).Assembly);
        PsyQ.DrawSyncCallback(0x80000001);

        try
        {
            PsyQ.DrawOTag(ot);
            Assert.That(_argumentoCallback, Is.EqualTo(0u));
        }
        finally
        {
            PsyQ.ResetGraph(1);
            Despacho.Limpar();
        }
    }

    [Test]
    public void Escala_interna_2x_rasteriza_subpixels_sem_alterar_vram_nativa()
    {
        Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[] { 0x200000FFu, 0x00010001u, 0x00010008u, 0x00080001u });

        Assert.Multiple(() =>
        {
            Assert.That(Gpu.Vram[1024 + 1], Is.EqualTo(0x001F));
            Assert.That(Gpu.VramAltaResolucao.Length, Is.EqualTo(2048 * 1024));
        });
        ReadOnlySpan<ushort> alta = Gpu.VramAltaResolucao;
        bool achouCoberturaSubpixel = false;
        for (int y = 1; y < 8 && !achouCoberturaSubpixel; y++)
        for (int x = 1; x < 8 && !achouCoberturaSubpixel; x++)
        {
            int preenchidos = 0;
            for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                if (alta[(y * 2 + sy) * 2048 + x * 2 + sx] == 0x001F) preenchidos++;
            achouCoberturaSubpixel = preenchidos is > 0 and < 4;
        }
        Assert.That(achouCoberturaSubpixel, Is.True, "a borda deve ganhar cobertura além dos pixels nativos ampliados");
    }

    [Test]
    public void Transferencias_para_vram_sao_espelhadas_na_vram_ampliada()
    {
        Gpu.ConfigurarEscalaInterna(3); ConfigurarAreaTotal();
        Gpu.ExecutarGp0(new[] { 0x020000FFu, 0x00020003u, 0x00010001u });
        ReadOnlySpan<ushort> alta = Gpu.VramAltaResolucao;
        int largura = 3072;
        for (int y = 6; y < 9; y++) for (int x = 9; x < 12; x++)
            Assert.That(alta[y * largura + x], Is.EqualTo(0x001F));
    }

    [Test]
    public void Textura_hd_altera_somente_a_vram_ampliada_e_preserva_a_canonica()
    {
        IJanela anterior = Plataforma.Janela;
        try
        {
            Plataforma.Janela = new JanelaTexturaHdTeste();
            Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
            Gpu.Vram[512] = 0x001F;
            Gpu.ExecutarGp0(new uint[]
            {
                0xE1000108u,
                0x65000000u, 0x000A0000u, 0u, 0x00010001u
            });

            Assert.Multiple(() =>
            {
                Assert.That(Gpu.Vram[10 * 1024], Is.EqualTo(0x001F), "a VRAM canônica usa o texel original");
                Assert.That(Gpu.VramAltaResolucao[20 * 2048], Is.EqualTo(0x03E0),
                    "a apresentação ampliada usa o texel HD verde");
            });
        }
        finally { Plataforma.Janela = anterior; }
    }

    [Test]
    [TestCase(0, 0x001F)]
    [TestCase(128, 0x020F)]
    [TestCase(255, 0x03E0)]
    public void Detalhe_hd_compõe_a_cor_e_mantém_o_texel_canônico(int alfa, int esperado)
    {
        IJanela anterior = Plataforma.Janela;
        try
        {
            Plataforma.Janela = new JanelaTexturaHdTeste(true, (byte)alfa);
            Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
            Gpu.Vram[512] = 0x001F;
            Gpu.ExecutarGp0(new uint[] { 0xE1000108u, 0x65000000u, 0x000A0000u, 0u, 0x00010001u });
            Assert.That(Gpu.Vram[10 * 1024], Is.EqualTo(0x001F));
            Assert.That(Gpu.VramAltaResolucao[20 * 2048], Is.EqualTo(esperado));
        }
        finally { Plataforma.Janela = anterior; }
    }

    [Test]
    public void Renderizador_moderno_recebe_triangulo_e_estado_de_textura_sem_alterar_vram()
    {
        IJanela anterior = Plataforma.Janela;
        var janela = new JanelaModernaTeste();
        try
        {
            Plataforma.Janela = janela;
            PsyQ.ResetGraph(0);
            Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
            Gpu.ExecutarGp0(new[] { 0x200000FFu, 0x00010001u, 0x00010008u, 0x00080001u });

            Assert.That(Gpu.TriangulosModernosPendentes, Is.EqualTo(1));
            Gpu.Apresentar();
            Assert.Multiple(() =>
            {
                Assert.That(janela.Triangulos, Has.Count.EqualTo(1));
                Assert.That(janela.Triangulos[0].V0.X, Is.EqualTo(1));
                Assert.That(janela.Triangulos[0].Texturizado, Is.False);
                Assert.That(Gpu.Vram[1024 + 1], Is.EqualTo(0x001F));
                Assert.That(Gpu.TriangulosModernosPendentes, Is.Zero);
            });
        }
        finally
        {
            Plataforma.Janela = anterior;
        }
    }

    [Ps1(0x80000001)]
    public static void CallbackDrawSyncTeste(uint argumento) => _argumentoCallback = argumento;

    private static void EscreverRect(uint endereco, short x, short y, short largura, short altura)
    {
        Mem.W16(endereco, x);
        Mem.W16(endereco + 2, y);
        Mem.W16(endereco + 4, largura);
        Mem.W16(endereco + 6, altura);
    }

    private static void ConfigurarAreaTotal()
    {
        Gpu.ExecutarGp0(new[]
        {
            0xE3000000u,
            0xE407FFFFu,
            0xE1000000u,
            0xE2000000u,
            0xE5000000u,
            0xE6000000u
        });
    }

    private sealed class JanelaModernaTeste : IJanela, IJanelaRenderizacaoModerna
    {
        public bool RenderizacaoModernaAtiva => true;
        public List<TrianguloRenderizacaoModerna> Triangulos { get; } = new();
        public bool DeveFechar => false;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => false;
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura,
            bool cor24Bits, bool exibicaoLigada) { }
        public void ApresentarQuadroRenderizacaoModerna(ushort[] vramNativa, ushort[] vramAlta,
            int larguraVramAlta, int alturaVramAlta, int x, int y, int largura, int altura,
            bool exibicaoLigada, IReadOnlyList<TrianguloRenderizacaoModerna> triangulos) =>
            Triangulos.AddRange(triangulos);
    }

    private sealed class JanelaTexturaHdTeste(bool detalhe = false, byte alfa = 255)
        : IJanela, IProvedorTexturasHd, ITexturaHdAmostravel
    {
        public bool DeveFechar => false;
        public bool Detalhe => detalhe;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => false;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
        public ITexturaHdAmostravel? ObterTexturaHd(ushort[] vram, int texpage, int profundidade,
            int clutX, int clutY, bool tresD, LimitesUvHd? limites) => this;
        public bool Amostrar(double u, double v, out AmostraTexturaHd amostra)
        {
            amostra = new AmostraTexturaHd(0, 248, 0, alfa);
            return true;
        }
    }
}
