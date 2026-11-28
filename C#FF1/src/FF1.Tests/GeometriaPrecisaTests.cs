using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T12.1 — geometria precisa: cache de vértices do GTE e uso só no rasterizador ampliado.
[NonParallelizable]
public class GeometriaPrecisaTests
{
    [SetUp]
    public void Antes()
    {
        GeometriaPrecisa.Ativa = false;
        Gte.Reiniciar();
        Gpu.ConfigurarEscalaInterna(1);
        Array.Clear(Gpu.Vram);
    }

    [TearDown]
    public void Depois()
    {
        GeometriaPrecisa.Ativa = false;
        GeometriaPrecisa.PerspectivaAtiva = false;
        GeometriaPrecisa.Limpar();
        Gpu.ConfigurarEscalaInterna(1);
    }

    [Test]
    public void Desligada_nao_guarda_nem_devolve_vertices()
    {
        GeometriaPrecisa.Registrar(Sxy(10, 20), 10.4, 20.3, 100);
        Assert.Multiple(() =>
        {
            Assert.That(GeometriaPrecisa.Quantidade, Is.Zero);
            Assert.That(GeometriaPrecisa.TentarObter(Sxy(10, 20), out _), Is.False);
        });
    }

    [Test]
    public void Cache_vale_por_quatro_vblanks_e_depois_e_descartado()
    {
        // O jogo monta o pacote e só desenha depois de esperar VBlanks (a lógica não roda a cada VBlank).
        GeometriaPrecisa.Ativa = true;
        GeometriaPrecisa.Registrar(Sxy(10, 20), 10.4, 20.3, 100);
        for (int i = 0; i < GeometriaPrecisa.VBlanksMantidos - 1; i++) GeometriaPrecisa.NovoQuadro();
        Assert.That(GeometriaPrecisa.TentarObter(Sxy(10, 20), out VerticePreciso v), Is.True);
        Assert.That(v, Is.EqualTo(new VerticePreciso(10.4, 20.3, 100)));

        GeometriaPrecisa.NovoQuadro();
        Assert.Multiple(() =>
        {
            Assert.That(GeometriaPrecisa.TentarObter(Sxy(10, 20), out _), Is.False);
            Assert.That(GeometriaPrecisa.Quantidade, Is.Zero, "entradas vencidas saem do cache");
        });
    }

    [Test]
    public void Mesma_palavra_usa_o_registro_mais_recente()
    {
        GeometriaPrecisa.Ativa = true;
        GeometriaPrecisa.Registrar(Sxy(10, 20), 10.4, 20.3, 100);
        GeometriaPrecisa.NovoQuadro();
        GeometriaPrecisa.Registrar(Sxy(10, 20), 10.9, 20.1, 90);
        Assert.That(GeometriaPrecisa.TentarObter(Sxy(10, 20), out VerticePreciso v), Is.True);
        Assert.That(v, Is.EqualTo(new VerticePreciso(10.9, 20.1, 90)));
    }

    [Test]
    public void Sxy_compartilhado_na_fase1_usa_coordenada_inteira_ate_outra_geracao()
    {
        GeometriaPrecisa.Ativa = true;
        // auditoria_grafica, VBlank 3980: duas projeções válidas para a mesma palavra do pacote.
        const uint sxy = 0x005100D4;
        GeometriaPrecisa.Registrar(sxy, 212.74916459830877, 81.99155465299938, 5816.8125, 0x8000FD000000FE00UL);
        GeometriaPrecisa.Registrar(sxy, 212.35066093585272, 81.11783310356013, 6165.5, 0x8000FE000000FF00UL);
        GeometriaPrecisa.NovoQuadro(); // o pacote pode chegar depois da projeção
        Assert.Multiple(() =>
        {
            Assert.That(GeometriaPrecisa.TentarObter(sxy, out _), Is.False);
            Assert.That(GeometriaPrecisa.VeioDoGte(sxy), Is.True, "widescreen ainda recebe a classificação 3D");
            Assert.That(GeometriaPrecisa.Identidade(sxy), Is.Zero);
        });
        GeometriaPrecisa.Registrar(sxy, 212.35, 81.12, 6165.5, 0x8000FE000000FF00UL);
        Assert.That(GeometriaPrecisa.TentarObter(sxy, out _), Is.True);
    }

    [Test]
    public void Valor_distante_do_inteiro_do_hardware_e_descartado()
    {
        GeometriaPrecisa.Ativa = true;
        GeometriaPrecisa.Registrar(Sxy(10, 20), 10.4, 20.3, 100);
        GeometriaPrecisa.Registrar(Sxy(10, 20), 13.0, 20.0, 100); // ex.: saturação do GTE
        GeometriaPrecisa.Registrar(Sxy(5, 5), 5.5, 5.5, 0);       // profundidade inválida
        Assert.Multiple(() =>
        {
            Assert.That(GeometriaPrecisa.TentarObter(Sxy(10, 20), out _), Is.False);
            Assert.That(GeometriaPrecisa.TentarObter(Sxy(5, 5), out _), Is.False);
        });
    }

    [Test]
    public void RTPT_guarda_a_projecao_com_fracao_sem_alterar_registradores()
    {
        // Mesmo caso de GteTests.RTPT_projeta_tres_vertices_e_atualiza_filas: H=256, OFX=160, OFY=120.
        PrepararRtpt();
        Gte.Comando(0x280030);
        uint[] semOpcao = Registradores();

        Gte.Reiniciar();
        GeometriaPrecisa.Ativa = true;
        PrepararRtpt();
        Gte.Comando(0x280030);
        uint[] comOpcao = Registradores();

        Assert.That(comOpcao, Is.EqualTo(semOpcao), "a opção não pode mudar nenhum registrador nem flag do GTE");
        AssertVertice(Sxy(185, 132), 185.6, 132.8, 1000);  // 160 + 256·100/1000, 120 + 256·50/1000
        AssertVertice(Sxy(57, 120), 57.6, 120.0, 500);     // 160 − 256·200/500
        AssertVertice(Sxy(160, 107), 160.0, 107.2, 2000);  // 120 − 256·100/2000
    }

    [Test]
    public void Rasterizador_ampliado_usa_a_fracao_e_a_vram_canonica_nao_muda()
    {
        uint[] triangulo = { 0x200000FFu, Sxy(0, 0), Sxy(10, 0), Sxy(0, 10) };

        Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
        Gpu.ExecutarGp0(triangulo);
        ushort[] canonicaSem = Gpu.Vram.ToArray();
        ushort amostraSem = Gpu.VramAltaResolucao[0 * 2048 + 20];

        Array.Clear(Gpu.Vram);
        Gpu.ConfigurarEscalaInterna(1);
        Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
        GeometriaPrecisa.Ativa = true;
        GeometriaPrecisa.Registrar(Sxy(10, 0), 10.6, 0.0, 100); // o vértice (10,0) era 10,6 no GTE
        Gpu.ExecutarGp0(triangulo);

        Assert.Multiple(() =>
        {
            // Subpixel (20,0) da VRAM 2x = ponto (10,25; 0,25): fora da borda inteira x+y=10, dentro da precisa.
            Assert.That(amostraSem, Is.Zero);
            Assert.That(Gpu.VramAltaResolucao[0 * 2048 + 20], Is.EqualTo(0x001F));
            Assert.That(Gpu.Vram, Is.EqualTo(canonicaSem), "a VRAM canônica (a do jogo) não pode mudar");
        });
    }

    // T12.2 — triângulo texturizado (cru, 15 bits) com profundidades diferentes: (0,0) Z=100 U=0,
    // (100,0) Z=300 U=100, (0,100) Z=100 U=0. Textura: texel(u, v) = u + 1, então o pixel diz qual U foi lido.
    // Subpixel 2x (100,0) = ponto (50,25; 0,25): pesos lineares w1 = 0,5025, w2 = 0,0025 → U linear 50,25;
    // com perspectiva w1' = (0,5025/300) / (0,495/100 + 0,5025/300 + 0,0025/100) = 0,2519 → U 25,19.
    [TestCase(false, true, 51)]
    [TestCase(true, true, 26)]
    [TestCase(true, false, 51)]
    public void Texturas_em_perspectiva_corrigem_o_UV_e_sem_profundidade_usam_o_linear(
        bool perspectiva, bool tresVerticesComZ, int esperado)
    {
        uint[] triangulo =
        {
            0x25000000u, Sxy(0, 0), 0u, Sxy(100, 0), (0x118u << 16) | 100u, Sxy(0, 100), 0u,
        };
        Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
        for (int v = 0; v < 256; v++)
        for (int u = 0; u < 256; u++)
            Gpu.Vram[(256 + v) * 1024 + 512 + u] = (ushort)(u + 1);

        GeometriaPrecisa.Ativa = true;
        GeometriaPrecisa.PerspectivaAtiva = perspectiva;
        GeometriaPrecisa.Registrar(Sxy(0, 0), 0, 0, 100);
        GeometriaPrecisa.Registrar(Sxy(100, 0), 100, 0, 300);
        if (tresVerticesComZ) GeometriaPrecisa.Registrar(Sxy(0, 100), 0, 100, 100);
        ushort[] canonicaAntes = Gpu.Vram.ToArray();
        Gpu.ExecutarGp0(triangulo);
        ushort[] canonicaLinear = Gpu.Vram.ToArray();

        Assert.That(Gpu.VramAltaResolucao[0 * 2048 + 100], Is.EqualTo(esperado));
        // O canônico desenha sempre igual (linear); a opção só atua na VRAM ampliada.
        Assert.That(canonicaLinear[0 * 1024 + 50], Is.EqualTo(51));
        Assert.That(canonicaAntes, Is.Not.EqualTo(canonicaLinear));
    }

    [Test]
    public void Texturas_em_perspectiva_nao_mudam_a_vram_canonica()
    {
        uint[] triangulo = { 0x25000000u, Sxy(0, 0), 0u, Sxy(100, 0), (0x118u << 16) | 100u, Sxy(0, 100), 0u };
        ushort[] Desenhar(bool perspectiva)
        {
            Array.Clear(Gpu.Vram);
            Gpu.ConfigurarEscalaInterna(1);
            Gpu.ConfigurarEscalaInterna(2); ConfigurarAreaTotal();
            for (int u = 0; u < 256; u++) Gpu.Vram[256 * 1024 + 512 + u] = (ushort)(u + 1);
            GeometriaPrecisa.Limpar();
            GeometriaPrecisa.Ativa = true;
            GeometriaPrecisa.PerspectivaAtiva = perspectiva;
            GeometriaPrecisa.Registrar(Sxy(0, 0), 0, 0, 100);
            GeometriaPrecisa.Registrar(Sxy(100, 0), 100, 0, 300);
            GeometriaPrecisa.Registrar(Sxy(0, 100), 0, 100, 100);
            Gpu.ExecutarGp0(triangulo);
            return Gpu.Vram.ToArray();
        }
        Assert.That(Desenhar(true), Is.EqualTo(Desenhar(false)));
    }

    private static void PrepararRtpt()
    {
        Gte.EscreverControle(32, 0x1000);
        Gte.EscreverControle(33, 0);
        Gte.EscreverControle(34, 0x1000);
        Gte.EscreverControle(35, 0);
        Gte.EscreverControle(36, 0x1000);
        Gte.EscreverControle(56, 160 << 16);
        Gte.EscreverControle(57, 120 << 16);
        Gte.EscreverControle(58, 256);
        Gte.EscreverDado(0, Sxy(100, 50)); Gte.EscreverDado(1, 1000);
        Gte.EscreverDado(2, Sxy(-200, 0)); Gte.EscreverDado(3, 500);
        Gte.EscreverDado(4, Sxy(0, -100)); Gte.EscreverDado(5, 2000);
    }

    private static uint[] Registradores()
    {
        var r = new uint[64];
        for (int n = 0; n < 32; n++) r[n] = Gte.LerDado(n);
        for (int n = 32; n < 64; n++) r[n] = Gte.LerControle(n);
        return r;
    }

    private static void AssertVertice(uint sxy, double x, double y, double z)
    {
        Assert.That(GeometriaPrecisa.TentarObter(sxy, out VerticePreciso v), Is.True, $"SXY 0x{sxy:X8}");
        Assert.That(v.X, Is.EqualTo(x).Within(1e-9));
        Assert.That(v.Y, Is.EqualTo(y).Within(1e-9));
        Assert.That(v.Z, Is.EqualTo(z).Within(1e-9));
    }

    private static void ConfigurarAreaTotal() =>
        Gpu.ExecutarGp0(new[] { 0xE3000000u, 0xE407FFFFu, 0xE1000000u, 0xE2000000u, 0xE5000000u, 0xE6000000u });

    private static uint Sxy(int x, int y) => ((uint)(ushort)y << 16) | (ushort)x;
}
