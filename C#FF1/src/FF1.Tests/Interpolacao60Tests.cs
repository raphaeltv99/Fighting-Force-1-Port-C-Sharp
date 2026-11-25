using FF1.App;
using FF1.Psx;
using FF1.Runtime;
using NUnit.Framework;

namespace FF1.Tests;

// T12.8 — 60 FPS por interpolação: o que a emulação entrega à placa para redesenhar o quadro intermediário.
[NonParallelizable]
public class Interpolacao60Tests
{
    private sealed class PlacaGravadora : IJanela, IRenderizadorGpu
    {
        public readonly List<TrianguloGpu> Triangulos = new();
        public readonly List<(int X, int Y, int L, int A, ushort Cor)> Preenchimentos = new();
        public bool RenderizadorGpuAtivo => true;
        public void GpuSincronizarRegiao(ushort[] vram, int x, int y, int largura, int altura) { }
        public void GpuDesenharTriangulo(in TrianguloGpu triangulo, ushort[] vram) => Triangulos.Add(triangulo);
        public void GpuPreencher(ushort[] vram, int x, int y, int largura, int altura, ushort cor) => Preenchimentos.Add((x, y, largura, altura, cor));
        public void GpuApresentar(int x, int y, int largura, int altura, bool exibicaoLigada) { }
        public bool DeveFechar => false;
        public void ProcessarEventos() { }
        public bool ControleConectado(int porta) => porta == 0;
        public void ApresentarQuadro(ushort[] vram, int x, int y, int largura, int altura, bool cor24Bits, bool exibicaoLigada) { }
        public ushort LerBotoes(int porta) => 0;
        public void EnviarAudio(short[] amostras, int quadros) { }
    }

    [TearDown]
    public void Depois()
    {
        CamadaPc.Desligar();
        GeometriaPrecisa.Ativa = false;
        GeometriaPrecisa.Limpar();
        Plataforma.Janela = new JanelaNula();
        Gpu.ConfigurarEscalaInterna(1);
        Gte.Reiniciar();
        Mem.Zerar();
    }

    [Test]
    public void RTPT_da_a_cada_vertice_a_identidade_do_modelo_e_vertices_espelhados_sao_distintos()
    {
        GeometriaPrecisa.Ativa = true;
        Gte.EscreverControle(32, 0x1000); Gte.EscreverControle(34, 0x1000); Gte.EscreverControle(36, 0x1000);
        Gte.EscreverControle(56, 160 << 16); Gte.EscreverControle(57, 120 << 16); Gte.EscreverControle(58, 256);
        Gte.EscreverDado(0, Sxy(100, 50)); Gte.EscreverDado(1, 1000);
        Gte.EscreverDado(2, Sxy(-100, 50)); Gte.EscreverDado(3, 1000);   // espelho em X
        Gte.EscreverDado(4, Sxy(100, 50)); Gte.EscreverDado(5, 2000);
        Gte.Comando(0x280030);
        ulong a = GeometriaPrecisa.Identidade(Gte.LerDado(12));
        ulong b = GeometriaPrecisa.Identidade(Gte.LerDado(13));
        Assert.Multiple(() =>
        {
            Assert.That(a, Is.Not.Zero);
            Assert.That(b, Is.Not.EqualTo(a), "perna esquerda e direita (espelhadas) não se confundem");
            Assert.That(GeometriaPrecisa.Identidade(Sxy(1, 1)), Is.Zero, "palavra que não saiu do GTE");
        });
    }

    [Test]
    public void Placa_recebe_triangulos_3D_com_identidade_e_a_limpeza_do_fundo_com_a_cor()
    {
        var placa = new PlacaGravadora();
        Plataforma.Janela = placa;
        Gpu.ConfigurarEscalaInterna(2);
        Gpu.ExecutarGp0(new[] { 0xE3000000u, 0xE407FFFFu, 0xE1000000u, 0xE2000000u, 0xE5000000u, 0xE6000000u });
        GeometriaPrecisa.Ativa = true;
        CamadaPc.Interpolar60 = true;
        GeometriaPrecisa.Registrar(Sxy(100, 50), 100, 50, 500, 11);
        GeometriaPrecisa.Registrar(Sxy(140, 50), 140, 50, 500, 12);
        GeometriaPrecisa.Registrar(Sxy(100, 90), 100, 90, 500, 13);
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(100, 50), Sxy(140, 50), Sxy(100, 90) });   // 3D
        Gpu.ExecutarGp0(new[] { 0x200000FFu, Sxy(0, 0), Sxy(40, 0), Sxy(0, 10) });            // 2D (HUD)
        Gpu.ExecutarGp0(new[] { 0x02102030u, Sxy(0, 0), (240u << 16) | 320u });               // limpeza do fundo

        Assert.Multiple(() =>
        {
            Assert.That(placa.Triangulos[0].TresD, Is.True);
            Assert.That((placa.Triangulos[0].V0.Id, placa.Triangulos[0].V1.Id, placa.Triangulos[0].V2.Id), Is.EqualTo((11UL, 12UL, 13UL)));
            Assert.That(placa.Triangulos[1].TresD, Is.False, "o HUD não é interpolado");
            Assert.That(placa.Preenchimentos, Has.Count.EqualTo(1));
            Assert.That(placa.Preenchimentos[0].Cor, Is.EqualTo((ushort)((0x10 >> 3) << 10 | (0x20 >> 3) << 5 | (0x30 >> 3))));
        });
    }

    [Test]
    public void Opcao_60fps_e_persistente_e_liga_gpu_e_geometria()
    {
        var configuracao = new ConfiguracaoUsuario();
        Assert.That(configuracao.Video.Interpolar60, Is.False);
        configuracao.Video.RenderizadorModerno = false;
        configuracao.Video.Interpolar60 = true;
        configuracao.Normalizar();
        Assert.Multiple(() =>
        {
            Assert.That(configuracao.Video.RenderizadorModerno, Is.True);
            Assert.That(configuracao.Video.GeometriaPrecisa, Is.True);
            Assert.That(configuracao.Video.EscalaInterna, Is.GreaterThanOrEqualTo(2));
        });
        var limpa = new ConfiguracaoUsuario();
        Opcoes.Ler(new[] { "--sem-janela", "--60fps" }).AplicarConfiguracao(limpa);
        Assert.That(limpa.Video.Interpolar60, Is.True);
    }

    [Test]
    public void Camera_em_movimento_interpola_triangulo_inteiro_e_mantem_as_cores_novas()
    {
        var pareamento = new Pareamento60();
        var anterior = Triangulo(0, 10);
        var novo = Triangulo(256, 22);
        pareamento.RegistrarAnterior(anterior, 0);
        pareamento.RegistrarNovo(novo, 0);

        Assert.That(pareamento.Avaliar((0, 0), (0, 256)), Is.EqualTo((1, 1, false)));
        Assert.That(pareamento.TentarInterpolar(novo, 0, (0, 0), (0, 256), out var meio), Is.True);
        Assert.Multiple(() =>
        {
            Assert.That((meio.V0.X, meio.V1.X, meio.V2.X), Is.EqualTo((16f, 36f, 16f)));
            Assert.That(meio.V0.Y, Is.EqualTo(novo.V0.Y));
            Assert.That(meio.V0.R, Is.EqualTo(novo.V0.R));
            Assert.That(meio.V1.U, Is.EqualTo(novo.V1.U));
        });
    }

    [Test]
    public void Desaparecimento_e_instancias_repetidas_impedem_pareamento_parcial()
    {
        var pareamento = new Pareamento60();
        var anterior = Triangulo(0, 10);
        var novo = Triangulo(0, 20);
        var incompleto = anterior with { V2 = anterior.V2 with { Id = 0 } };
        pareamento.RegistrarAnterior(incompleto, 0);
        pareamento.RegistrarNovo(novo, 0);
        Assert.That(pareamento.Avaliar(default, default), Is.EqualTo((1, 0, true)));
        Assert.That(pareamento.TentarInterpolar(novo, 0, default, default, out var saida), Is.False);
        Assert.That(saida, Is.EqualTo(novo));

        pareamento.RegistrarAnterior(anterior, 0);
        pareamento.RegistrarAnterior(Triangulo(0, 120), 0);
        Assert.That(pareamento.TentarInterpolar(novo, 0, default, default, out saida), Is.False);
        Assert.That(saida, Is.EqualTo(novo));

        pareamento.Limpar();
        pareamento.RegistrarAnterior(anterior, 0);
        pareamento.RegistrarNovo(novo, 0);
        pareamento.RegistrarNovo(Triangulo(0, 150), 0);
        Assert.That(pareamento.Avaliar(default, default), Is.EqualTo((0, 0, true)));
        Assert.That(pareamento.TentarInterpolar(novo, 0, default, default, out _), Is.False);
    }

    [Test]
    public void Transparencia_HUD_e_mudanca_de_material_usam_o_quadro_novo()
    {
        var pareamento = new Pareamento60();
        var anterior = Triangulo(0, 10);
        var novo = Triangulo(0, 20);
        pareamento.RegistrarAnterior(anterior, 0);
        foreach (var semPar in new[] { novo with { Semitransparente = true }, novo with { TresD = false },
                     novo with { Clut = 17 }, novo with { V1 = novo.V1 with { U = 11 } } })
        {
            pareamento.RegistrarNovo(semPar, 0);
            Assert.That(pareamento.TentarInterpolar(semPar, 0, default, default, out var saida), Is.False);
            Assert.That(saida, Is.EqualTo(semPar));
        }
    }

    [Test]
    public void Corte_considera_pares_distantes_e_primitiva_invertida_e_recusada()
    {
        var pareamento = new Pareamento60();
        var anterior = Triangulo(0, 0);
        var distante = Triangulo(0, 180);
        pareamento.RegistrarAnterior(anterior, 0);
        pareamento.RegistrarNovo(distante, 0);
        Assert.That(pareamento.Avaliar(default, default), Is.EqualTo((1, 1, true)));
        Assert.That(pareamento.TentarInterpolar(distante, 0, default, default, out _), Is.False);

        pareamento.Limpar();
        var invertido = anterior with { V1 = anterior.V1 with { X = -20 } };
        pareamento.RegistrarAnterior(anterior, 0);
        pareamento.RegistrarNovo(invertido, 0);
        Assert.That(pareamento.TentarInterpolar(invertido, 0, default, default, out var saida), Is.False);
        Assert.That(saida, Is.EqualTo(invertido));
    }

    private static TrianguloGpu Triangulo(int y, int x) => new(
        new(x, y, 4200, (byte)x, 100, 80, 0, 0, 11),
        new(x + 20, y, 4200, 25, 100, 80, 10, 0, 12),
        new(x, y + 20, 4200, 30, 100, 80, 0, 10, 13),
        true, false, false, 0, 0, 16, 0, 0, y, 320, y + 240, true);

    private static uint Sxy(int x, int y) => ((uint)(ushort)y << 16) | (ushort)x;
}
