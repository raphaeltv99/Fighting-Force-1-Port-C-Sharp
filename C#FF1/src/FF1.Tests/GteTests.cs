using FF1.Runtime;
using FF1.Psx;
using NUnit.Framework;

namespace FF1.Tests;

[NonParallelizable]
public class GteTests
{
    [SetUp]
    public void Antes() => Gte.Reiniciar();

    [Test]
    public void Registradores_de_dados_preservam_campos_e_sinal()
    {
        Gte.EscreverDado(0, 0xFFFE0003);
        Assert.That(Gte.LerDado(0), Is.EqualTo(0xFFFE0003u));

        Gte.EscreverDado(1, 0x0000FFFF);
        Assert.That(Gte.LerDado(1), Is.EqualTo(0xFFFFFFFFu));
    }

    [Test]
    public void SXYP_empurra_a_fila_de_coordenadas()
    {
        Gte.EscreverDado(15, 0x00010002);
        Gte.EscreverDado(15, 0x00030004);
        Gte.EscreverDado(15, 0x00050006);

        Assert.That(Gte.LerDado(12), Is.EqualTo(0x00010002u));
        Assert.That(Gte.LerDado(13), Is.EqualTo(0x00030004u));
        Assert.That(Gte.LerDado(14), Is.EqualTo(0x00050006u));
        Assert.That(Gte.LerDado(15), Is.EqualTo(0x00050006u));
    }

    [Test]
    public void Registrador_H_armazena_u16_e_estende_sinal_na_leitura()
    {
        Gte.EscreverControle(58, 0x7FFF);
        Assert.That(Gte.LerControle(58), Is.EqualTo(0x00007FFFu));

        Gte.EscreverControle(58, 0x8000);
        Assert.That(Gte.LerControle(58), Is.EqualTo(0xFFFF8000u));
    }

    [Test]
    public void Registradores_de_controle_empacotam_matriz_e_preservam_TR_de_32_bits()
    {
        Gte.EscreverControle(32, 0xFFFE0003);
        Assert.That(Gte.LerControle(32), Is.EqualTo(0xFFFE0003u));

        Gte.EscreverControle(33, 0x0005FFFC);
        Assert.That(Gte.LerControle(33), Is.EqualTo(0x0005FFFCu));

        Gte.EscreverControle(37, 0x89ABCDEF);
        Assert.That(Gte.LerControle(37), Is.EqualTo(0x89ABCDEFu));

        Gte.EscreverControle(36, 0x0000FFFF);
        Assert.That(Gte.LerControle(36), Is.EqualTo(0xFFFFFFFFu));
    }

    [Test]
    public void IRGB_atualiza_IR1_IR2_e_IR3()
    {
        Gte.EscreverDado(28, 0x7FFF);

        Assert.That(Gte.LerDado(9), Is.EqualTo(0xF80u));
        Assert.That(Gte.LerDado(10), Is.EqualTo(0xF80u));
        Assert.That(Gte.LerDado(11), Is.EqualTo(0xF80u));
    }

    [Test]
    public void LZCR_conta_bits_iniciais_iguais_ao_sinal_de_LZCS()
    {
        Gte.EscreverDado(30, 0x00F00000);
        Assert.That(Gte.LerDado(31), Is.EqualTo(8u));

        Gte.EscreverDado(30, 0xFFFFFFFF);
        Assert.That(Gte.LerDado(31), Is.EqualTo(32u));

        Gte.EscreverDado(30, 0);
        Assert.That(Gte.LerDado(31), Is.EqualTo(32u));
    }

    [Test]
    public void Tabela_UNR_tem_os_valores_de_referencia()
    {
        Assert.That(Gte.Unr[0], Is.EqualTo(255));
        Assert.That(Gte.Unr[1], Is.EqualTo(253));
        Assert.That(Gte.Unr[4], Is.EqualTo(247));
        Assert.That(Gte.Unr[256], Is.EqualTo(0));
    }

    [Test]
    public void Divisao_RTPT_usa_UNR_e_sinaliza_saturacao()
    {
        Assert.That(Gte.DividirRTPT(256, 1000), Is.EqualTo(16777));
        Assert.That(Gte.LerControle(63), Is.EqualTo(0u));

        Assert.That(Gte.DividirRTPT(1000, 100), Is.EqualTo(0x1FFFF));
        Assert.That(Gte.LerControle(63), Is.EqualTo(0x80020000u));
    }

    [Test]
    public void Limitadores_atualizam_FLAGS_e_FLAG_geral()
    {
        Assert.That(Gte.LimB1(-0x8001, lm: false), Is.EqualTo(-0x8000));
        Assert.That(Gte.LerControle(63), Is.EqualTo(0x81000000u));

        Gte.Reset();
        Assert.That(Gte.LimC3(0x100), Is.EqualTo(0xFF));
        Assert.That(Gte.LerControle(63), Is.EqualTo(0x00080000u));
    }

    [Test]
    public void MVMVA_sem_translacao_aplica_RT_em_V0()
    {
        PrepararIdentidade();
        EscreverVertice(0, 100, -50, 1000);

        Gte.Comando(0x486012);

        AssertMacIr(100, -50, 1000);
        Assert.That(Gte.LerControle(63), Is.Zero);
    }

    [Test]
    public void MVMVA_com_translacao_aplica_RT_e_TR()
    {
        Gte.Reiniciar();
        Gte.EscreverControle(32, 0xF0000000);
        Gte.EscreverControle(33, 0x10000000);
        Gte.EscreverControle(34, 0);
        Gte.EscreverControle(35, 0);
        Gte.EscreverControle(36, 0x1000);
        Gte.EscreverControle(37, 10);
        Gte.EscreverControle(38, 20);
        Gte.EscreverControle(39, 30);
        EscreverVertice(0, 100, -50, 1000);

        Gte.Comando(0x480012);

        AssertMacIr(60, 120, 1030);
        Assert.That(Gte.LerControle(63), Is.Zero);
    }

    [Test]
    public void RTPT_projeta_tres_vertices_e_atualiza_filas()
    {
        PrepararRtptCaso3();

        Gte.Comando(0x280030);

        Assert.That(Gte.LerDado(12), Is.EqualTo(PackSxy(185, 132)));
        Assert.That(Gte.LerDado(13), Is.EqualTo(PackSxy(57, 120)));
        Assert.That(Gte.LerDado(14), Is.EqualTo(PackSxy(160, 107)));
        Assert.That(Gte.LerDado(17), Is.EqualTo(1000u));
        Assert.That(Gte.LerDado(18), Is.EqualTo(500u));
        Assert.That(Gte.LerDado(19), Is.EqualTo(2000u));
        Assert.That(Gte.LerDado(11), Is.EqualTo(2000u));
        Assert.That(Gte.LerControle(63), Is.Zero);
    }

    [Test]
    public void NCLIP_calcula_area_assinada_do_triangulo()
    {
        PrepararRtptCaso3();
        Gte.Comando(0x280030);

        Gte.Comando(0x140006);

        Assert.That(Gte.LerDado(24), Is.EqualTo(2900u));
    }

    [Test]
    public void OP_calcula_produto_vetorial_com_a_diagonal_de_RT()
    {
        PrepararIdentidade();
        Gte.EscreverDado(9, 100);
        Gte.EscreverDado(10, 200);
        Gte.EscreverDado(11, 300);

        Gte.Comando(0x178000C);

        AssertMacIr(100, -200, 100);
    }

    [Test]
    public void SQR_eleva_IR1_a_IR3_ao_quadrado()
    {
        Gte.EscreverDado(9, 10);
        Gte.EscreverDado(10, unchecked((uint)-20));
        Gte.EscreverDado(11, 30);

        Gte.Comando(0xA00428);

        AssertMacIr(100, 400, 900);
        Assert.That(Gte.LerControle(63), Is.Zero);
    }

    [Test]
    public void GPF_escala_IR_e_satura_cor_preservando_CODE()
    {
        Gte.EscreverDado(8, 0x800);
        Gte.EscreverDado(9, 0x100);
        Gte.EscreverDado(10, 0x200);
        Gte.EscreverDado(11, 0x40);
        Gte.EscreverDado(6, 0x2C000000);

        Gte.Comando(0x190003D);

        AssertMacIr(524288, 1048576, 131072, 32767);
        Assert.That(Gte.LerDado(22), Is.EqualTo(0x2CFFFFFFu));
        Assert.That(Gte.LerControle(63), Is.EqualTo(0x81F80000u));
    }

    [Test]
    public void RTPT_sinaliza_saturacao_da_divisao()
    {
        PrepararIdentidade();
        Gte.EscreverControle(58, 1000);
        EscreverVertice(0, 10, 10, 100);
        EscreverVertice(1, 0, 0, 100);
        EscreverVertice(2, 0, 0, 100);

        Gte.Comando(0x280030);

        Assert.That(Gte.LerDado(12), Is.EqualTo(PackSxy(19, 19)));
        Assert.That(Gte.LerControle(63), Is.EqualTo(0x80020000u));
    }

    [Test]
    public void Ponte_Ghidra_acessa_registrador_COP2_por_registro_deslocado()
    {
        Ghidra.setCopReg(2, 0x4800, 5);

        Assert.That(Ghidra.getCopReg(2, 0x4800), Is.EqualTo(5u));
    }

    [Test]
    public void InitGeom_reinicia_o_GTE_e_aplica_os_controles_da_referencia()
    {
        Gte.EscreverControle(32, 0x12345678);

        PsyQ.InitGeom();

        Assert.That(Gte.LerControle(56), Is.EqualTo(0u));
        Assert.That(Gte.LerControle(57), Is.EqualTo(0u));
        Assert.That(Gte.LerControle(58), Is.EqualTo(1000u));
        Assert.That(Gte.LerControle(59), Is.EqualTo(0xFFFFEF9Eu));
        Assert.That(Gte.LerControle(60), Is.EqualTo(0x01400000u));
        Assert.That(Gte.LerControle(61), Is.EqualTo(0x155u));
        Assert.That(Gte.LerControle(62), Is.EqualTo(0x100u));
    }

    [Test]
    public void Ponte_Ghidra_aceita_indices_diretos_de_dados_e_controle()
    {
        Ghidra.setCopReg(2, 0x19, 0x12345678);
        Ghidra.setCopControlWord(2, 24, 0x23456789);

        Assert.That(Ghidra.getCopReg(2, 0x19), Is.EqualTo(0x12345678u));
        Assert.That(Ghidra.getCopControlWord(2, 24), Is.EqualTo(0x23456789u));
    }

    private static void PrepararIdentidade()
    {
        Gte.Reiniciar();
        Gte.EscreverControle(32, 0x1000);
        Gte.EscreverControle(34, 0x1000);
        Gte.EscreverControle(36, 0x1000);
    }

    private static void PrepararRtptCaso3()
    {
        PrepararIdentidade();
        Gte.EscreverControle(56, 160 << 16);
        Gte.EscreverControle(57, 120 << 16);
        Gte.EscreverControle(58, 256);
        Gte.EscreverControle(59, 0);
        Gte.EscreverControle(60, 0);
        EscreverVertice(0, 100, 50, 1000);
        EscreverVertice(1, -200, 0, 500);
        EscreverVertice(2, 0, -100, 2000);
    }

    private static void EscreverVertice(int indice, int x, int y, int z)
    {
        Gte.EscreverDado(indice * 2, PackSxy(x, y));
        Gte.EscreverDado(indice * 2 + 1, (uint)z);
    }

    private static uint PackSxy(int x, int y) =>
        ((uint)(ushort)y << 16) | (ushort)x;

    private static void AssertMacIr(int mac1, int mac2, int mac3, int? irValor = null)
    {
        Assert.That(Gte.LerDado(25), Is.EqualTo(unchecked((uint)mac1)));
        Assert.That(Gte.LerDado(26), Is.EqualTo(unchecked((uint)mac2)));
        Assert.That(Gte.LerDado(27), Is.EqualTo(unchecked((uint)mac3)));
        Assert.That(Gte.LerDado(9), Is.EqualTo(unchecked((uint)(irValor ?? mac1))));
        Assert.That(Gte.LerDado(10), Is.EqualTo(unchecked((uint)(irValor ?? mac2))));
        Assert.That(Gte.LerDado(11), Is.EqualTo(unchecked((uint)(irValor ?? mac3))));
    }
}
