using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T12.6 — ligação da GPU emulada com o renderizador na placa de vídeo (sem OpenGL: renderizador falso).
[NonParallelizable]
public class RenderizadorGpuTests
{
    private sealed class PlacaFalsa : IJanela, IRenderizadorGpu
    {
        public readonly List<TrianguloGpu> Triangulos = new();
        public readonly List<(int X, int Y, int L, int A)> Sincronizacoes = new();
        public readonly List<(int X, int Y, int L, int A, bool Ligada)> Apresentacoes = new();
        public bool RenderizadorGpuAtivo { get; set; } = true;
        public void GpuSincronizarRegiao(ushort[] vram, int x, int y, int largura, int altura) => Sincronizacoes.Add((x, y, largura, altura));
        public void GpuDesenharTriangulo(in TrianguloGpu triangulo, ushort[] vram) => Triangulos.Add(triangulo);
        public void GpuApresentar(int x, int y, int largura, int altura, bool exibicaoLigada) => Apresentacoes.Add((x, y, largura, altura, exibicaoLigada));
        public bool DeveFechar => false;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => porta == 0;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) =>
            throw new AssertionException("com a placa ativa a apresentação não passa pela CPU");
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
    }

    private PlacaFalsa _placa = null!;

    [SetUp]
    public void Antes()
    {
        Array.Clear(Gpu.Vram);
        Gpu.ConfigurarEscalaInterna(1);
        Gpu.ConfigurarEscalaInterna(2);
        _placa = new PlacaFalsa();
        Plataforma.Janela = _placa;
        Gpu.ExecutarGp0(new[] { 0xE3000000u, 0xE407FFFFu, 0xE1000000u, 0xE2000000u, 0xE5000000u, 0xE6000000u });
        _placa.Sincronizacoes.Clear();
        Array.Clear(Gpu.BlocosAlterados);
    }

    [TearDown]
    public void Depois()
    {
        Plataforma.Janela = new JanelaNula();
        GeometriaPrecisa.Ativa = false;
        GeometriaPrecisa.PerspectivaAtiva = false;
        GeometriaPrecisa.Limpar();
        Gpu.ConfigurarEscalaInterna(1);
        Array.Clear(Gpu.Vram);
        Gpu.MarcarTudoAlteradoPublico();
    }

    [Test]
    public void Triangulo_vai_para_a_placa_a_canonica_continua_e_a_cpu_nao_desenha_o_ampliado()
    {
        Gpu.ExecutarGp0(new[] { 0x220000FFu, Sxy(0, 0), Sxy(10, 0), Sxy(0, 10) }); // semitransparente, vermelho
        Assert.Multiple(() =>
        {
            Assert.That(_placa.Triangulos, Has.Count.EqualTo(1));
            TrianguloGpu t = _placa.Triangulos[0];
            Assert.That(t.Semitransparente, Is.True);
            Assert.That(t.Texturizado, Is.False);
            Assert.That((t.V1.X, t.V1.Y, t.V1.W, t.V1.R), Is.EqualTo((10f, 0f, 1f, (byte)0xFF)));
            Assert.That((t.AreaX2, t.AreaY2), Is.EqualTo((1023, 511)));
            Assert.That(Gpu.Vram[1 * 1024 + 1], Is.Not.Zero, "a VRAM canônica (a do jogo) continua desenhada pela CPU");
            Assert.That(Gpu.VramAltaResolucao[2 * 2048 + 2], Is.Zero, "o ampliado em CPU não roda com a placa ativa");
            Assert.That(Gpu.BlocosAlterados[0], Is.True, "o bloco escrito fica marcado para reenvio");
            Assert.That(Gpu.BlocosAlterados[1], Is.False);
        });
    }

    [Test]
    public void Retangulo_vira_dois_triangulos_com_uv_nas_bordas()
    {
        Gpu.ExecutarGp0(new[] { 0x65808080u, Sxy(4, 6), (0x0010u << 16) | (3u << 8) | 2u, (8u << 16) | 16u });
        Assert.That(_placa.Triangulos, Has.Count.EqualTo(2));
        TrianguloGpu a = _placa.Triangulos[0], b = _placa.Triangulos[1];
        Assert.Multiple(() =>
        {
            Assert.That((a.V0.X, a.V0.Y, a.V0.U, a.V0.V), Is.EqualTo((4f, 6f, 2f, 3f)));
            Assert.That((b.V1.X, b.V1.Y, b.V1.U, b.V1.V), Is.EqualTo((20f, 14f, 18f, 11f)));
            Assert.That(a.Texturizado && a.Crua, Is.True);
            Assert.That(a.Clut, Is.EqualTo(0x0010));
        });
    }

    [Test]
    public void Bit_de_mascara_e_envio_cpu_para_vram_viram_sincronizacao_da_regiao()
    {
        Gpu.ExecutarGp0(new[] { 0xE6000001u, 0x200000FFu, Sxy(0, 0), Sxy(10, 0), Sxy(0, 10) });
        Gpu.ExecutarGp0(new[] { 0xA0000000u, Sxy(1020, 100), (2u << 16) | 8u, 0x11112222u, 0x33334444u, 0x55556666u, 0x77778888u,
            0x11112222u, 0x33334444u, 0x55556666u, 0x77778888u });
        Assert.Multiple(() =>
        {
            Assert.That(_placa.Triangulos, Is.Empty, "a placa não reproduz o bit de máscara: copia da canônica");
            Assert.That(_placa.Sincronizacoes, Is.EqualTo(new[] { (0, 0, 10, 10), (1020, 100, 8, 2) }));
            Assert.That(Gpu.BlocosAlterados[1 * Gpu.BlocosX + 15], Is.True, "o envio marca o bloco final");
            Assert.That(Gpu.BlocosAlterados[1 * Gpu.BlocosX + 0], Is.True, "e o bloco do outro lado (dá a volta em x)");
        });
    }

    [Test]
    public void Apresentar_mostra_a_area_exibida_pela_placa()
    {
        Gpu.Apresentar();
        Assert.That(_placa.Apresentacoes, Has.Count.EqualTo(1));
        Assert.That(_placa.Apresentacoes[0], Is.EqualTo((Gpu.ExibicaoX, Gpu.ExibicaoY, Gpu.ExibicaoLargura, Gpu.ExibicaoAltura, Gpu.ExibicaoLigada)));
    }

    [Test]
    public void Geometria_precisa_e_perspectiva_chegam_a_placa_com_fracao_e_profundidade()
    {
        GeometriaPrecisa.Ativa = true;
        GeometriaPrecisa.PerspectivaAtiva = true;
        GeometriaPrecisa.Registrar(Sxy(0, 0), 0, 0, 100);
        GeometriaPrecisa.Registrar(Sxy(10, 0), 10.6, 0, 300);
        GeometriaPrecisa.Registrar(Sxy(0, 10), 0, 10.25, 100);
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(0, 0), Sxy(10, 0), Sxy(0, 10) });
        TrianguloGpu t = _placa.Triangulos.Single();
        Assert.Multiple(() =>
        {
            Assert.That(t.V1.X, Is.EqualTo(10.6f).Within(1e-4));
            Assert.That(t.V2.Y, Is.EqualTo(10.25f).Within(1e-4));
            Assert.That((t.V0.W, t.V1.W, t.V2.W), Is.EqualTo((100f, 300f, 100f)));
        });

        GeometriaPrecisa.PerspectivaAtiva = false;
        _placa.Triangulos.Clear();
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(0, 0), Sxy(10, 0), Sxy(0, 10) });
        Assert.That(_placa.Triangulos.Single().V1.W, Is.EqualTo(1f), "sem perspectiva a interpolação é linear (W = 1)");
    }

    [Test]
    public void Placa_inativa_mantem_o_desenho_ampliado_na_cpu()
    {
        _placa.RenderizadorGpuAtivo = false;
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(0, 0), Sxy(10, 0), Sxy(0, 10) });
        Assert.That(_placa.Triangulos, Is.Empty);
        Assert.That(Gpu.VramAltaResolucao[2 * 2048 + 2], Is.Not.Zero);
    }

    private static uint Sxy(int x, int y) => ((uint)(ushort)y << 16) | (ushort)x;
}
