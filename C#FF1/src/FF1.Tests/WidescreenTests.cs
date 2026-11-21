using FF1.App;
using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T12.7 — widescreen 16:9 (Hor+): RAM extra para os buffers de pacotes, projeção comprimida no GTE,
// 2D comprimido na placa (HUD em 4:3) e saída 16:9.
[NonParallelizable]
public class WidescreenTests
{
    [TearDown]
    public void Depois()
    {
        CamadaPc.Desligar();
        GeometriaPrecisa.Ativa = false;
        GeometriaPrecisa.Limpar();
        Plataforma.Janela = new JanelaNula();
        Gpu.ConfigurarEscalaInterna(1);
        Mem.Zerar();
        Gte.Reiniciar();
    }

    [Test]
    public void Ram_extra_so_existe_ligada_e_desligada_os_espelhos_sao_os_do_ps1()
    {
        Mem.Zerar();
        Mem.W32(0x80000010, 0x11111111);
        Assert.That(Mem.U32(0x80200010), Is.EqualTo(0x11111111u), "desligada: 0x200000 espelha a RAM de 2 MB");

        Mem.RamExtraAtiva = true;
        Mem.W32(0x80200010, 0x22222222);
        Mem.W32(0x8027FFFC, 0x33333333);
        Assert.Multiple(() =>
        {
            Assert.That(Mem.U32(0x80200010), Is.EqualTo(0x22222222u));
            Assert.That(Mem.U32(0x80000010), Is.EqualTo(0x11111111u), "a RAM do jogo não é tocada");
            Assert.That(Mem.RamExtra[0x10], Is.EqualTo(0x22));
            Mem.W32(0x80080010, 0x44444444);
            Assert.That(Mem.U32(0x80280010), Is.EqualTo(0x44444444u), "depois dos 512 KB, os espelhos de sempre (0x280010 → 0x080010)");
        });
    }

    [Test]
    public void Buffers_de_pacotes_vao_para_a_ram_extra_so_com_a_opcao()
    {
        Mem.Zerar();
        FF1.Game.Jogo.FUN_80064684();
        Assert.That(Mem.U32(0x8008D4B0), Is.EqualTo(0xE9140u), "desligado: o endereço original");
        Mem.W32(0x8008D4C4, 1);
        FF1.Game.Jogo.FUN_80064684();
        Assert.That(Mem.U32(0x8008D4B0), Is.EqualTo(0xFF8A0u));

        CamadaPc.BuffersPacotesNaRamExtra = true;
        FF1.Game.Jogo.FUN_80064684();
        Assert.That(Mem.U32(0x8008D4B0), Is.EqualTo(CamadaPc.BufferPacotesB));
        Mem.W32(0x8008D4C4, 0);
        FF1.Game.Jogo.FUN_80064684();
        Assert.Multiple(() =>
        {
            Assert.That(Mem.U32(0x8008D4B0), Is.EqualTo(CamadaPc.BufferPacotesA));
            Assert.That(CamadaPc.BufferPacotesB + CamadaPc.TamanhoBufferPacotes, Is.LessThanOrEqualTo(0x200000u + Mem.TamanhoRamExtra));
            Assert.That(Mem.U32(0x8008D4B8), Is.EqualTo(0xE7140u), "as tabelas de ordenação não mudam");
        });
    }

    [Test]
    public void RTPT_comprime_o_x_em_tres_quartos_em_volta_do_centro()
    {
        // Mesmo caso de GteTests: H=256, OFX=160, OFY=120; (100,50,1000) → x = 160 + 25,6 (normal).
        PrepararRtpt();
        Gte.Comando(0x280030);
        uint normal = Gte.LerDado(12);
        Gte.Reiniciar();
        CamadaPc.Widescreen = true;
        GeometriaPrecisa.Ativa = true;
        PrepararRtpt();
        Gte.Comando(0x280030);
        uint largo = Gte.LerDado(12);
        Assert.Multiple(() =>
        {
            Assert.That((short)normal, Is.EqualTo(185));
            Assert.That((short)largo, Is.EqualTo(179), "160 + 25,6 × 3/4 = 179,2");
            Assert.That((short)(largo >> 16), Is.EqualTo((short)(normal >> 16)), "o Y não muda");
            Assert.That(GeometriaPrecisa.TentarObter(largo, out VerticePreciso v), Is.True);
            Assert.That(v.X, Is.EqualTo(179.2).Within(1e-9));
            Assert.That(GeometriaPrecisa.VeioDoGte(largo), Is.True);
        });
    }

    [Test]
    public void Na_placa_o_hud_e_comprimido_o_3d_nao_e_a_tela_inteira_tambem_nao()
    {
        var placa = new PlacaGravadora();
        Plataforma.Janela = placa;
        Gpu.ConfigurarEscalaInterna(2);
        Gpu.ExecutarGp0(new[] { 0xE3000000u, 0xE407FFFFu, 0xE1000000u, 0xE2000000u, 0xE5000000u, 0xE6000000u });
        GeometriaPrecisa.Ativa = true;
        CamadaPc.Widescreen = true;

        // 2D (HUD): x 0..40 → em volta do centro 160: 160 + (0−160)·0,75 = 40 e 160 + (40−160)·0,75 = 70.
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(0, 0), Sxy(40, 0), Sxy(0, 10) });
        // 3D: os três vértices saíram do GTE → sem nova compressão.
        GeometriaPrecisa.Registrar(Sxy(100, 50), 100, 50, 500);
        GeometriaPrecisa.Registrar(Sxy(140, 50), 140, 50, 500);
        GeometriaPrecisa.Registrar(Sxy(100, 90), 100, 90, 500);
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(100, 50), Sxy(140, 50), Sxy(100, 90) });
        // Tela inteira (escurecimento): 0..320 → não comprime.
        Gpu.ExecutarGp0(new[] { 0x6000000Fu, Sxy(0, 0), (240u << 16) | 320u });

        Assert.Multiple(() =>
        {
            Assert.That(placa.Triangulos[0].V0.X, Is.EqualTo(40f));
            Assert.That(placa.Triangulos[0].V1.X, Is.EqualTo(70f));
            Assert.That(placa.Triangulos[1].V1.X, Is.EqualTo(140f), "3D já veio comprimido do GTE");
            Assert.That(placa.Triangulos[2].V0.X, Is.EqualTo(0f));
            Assert.That(placa.Triangulos[2].V1.X, Is.EqualTo(320f), "o retângulo da tela inteira não comprime");
        });
    }

    [Test]
    public void Saida_16_por_9_e_opcao_persistente_que_liga_gpu_e_geometria()
    {
        var video = new ConfiguracaoVideo();
        Raylib_cs.Rectangle normal = ApresentacaoVideo.CalcularDestino(1920, 1080, video);
        Raylib_cs.Rectangle largo = ApresentacaoVideo.CalcularDestino(1920, 1080, video, largo: true);
        Assert.Multiple(() =>
        {
            Assert.That((normal.Width, normal.Height), Is.EqualTo((1440f, 1080f)));
            Assert.That((largo.X, largo.Width, largo.Height), Is.EqualTo((0f, 1920f, 1080f)));
        });

        var configuracao = new ConfiguracaoUsuario();
        Assert.That(configuracao.Video.Widescreen, Is.False);
        configuracao.Video.RenderizadorModerno = false;
        configuracao.Video.Widescreen = true;
        configuracao.Normalizar();
        Assert.Multiple(() =>
        {
            Assert.That(configuracao.Video.RenderizadorModerno, Is.True);
            Assert.That(configuracao.Video.GeometriaPrecisa, Is.True);
            Assert.That(configuracao.Video.EscalaInterna, Is.GreaterThanOrEqualTo(2));
        });
        var limpa = new ConfiguracaoUsuario();
        Opcoes.Ler(new[] { "--sem-janela", "--widescreen" }).AplicarConfiguracao(limpa);
        Assert.That(limpa.Video.Widescreen, Is.True);
    }

    private sealed class PlacaGravadora : IJanela, IRenderizadorGpu
    {
        public readonly List<TrianguloGpu> Triangulos = new();
        public bool RenderizadorGpuAtivo => true;
        public void GpuSincronizarRegiao(ushort[] vram, int x, int y, int largura, int altura) { }
        public void GpuDesenharTriangulo(in TrianguloGpu triangulo, ushort[] vram) => Triangulos.Add(triangulo);
        public void GpuApresentar(int x, int y, int largura, int altura, bool exibicaoLigada) { }
        public bool DeveFechar => false;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => porta == 0;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
    }

    private static void PrepararRtpt()
    {
        Gte.EscreverControle(32, 0x1000); Gte.EscreverControle(33, 0); Gte.EscreverControle(34, 0x1000);
        Gte.EscreverControle(35, 0); Gte.EscreverControle(36, 0x1000);
        Gte.EscreverControle(56, 160 << 16); Gte.EscreverControle(57, 120 << 16); Gte.EscreverControle(58, 256);
        Gte.EscreverDado(0, Sxy(100, 50)); Gte.EscreverDado(1, 1000);
        Gte.EscreverDado(2, Sxy(-200, 0)); Gte.EscreverDado(3, 500);
        Gte.EscreverDado(4, Sxy(0, -100)); Gte.EscreverDado(5, 2000);
    }

    private static uint Sxy(int x, int y) => ((uint)(ushort)y << 16) | (ushort)x;
}
