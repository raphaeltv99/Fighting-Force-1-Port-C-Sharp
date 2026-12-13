using FF1.Runtime;
using FF1.Psx;
using NUnit.Framework;
using System.Diagnostics;
using System.Reflection;

namespace FF1.Tests;

[NonParallelizable]
public class MipsTests
{
    [SetUp]
    public void Antes()
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Mips.LimparRastro();
    }

    [Test]
    public void Rastro_inclui_PC_da_instrucao_invalida()
    {
        const uint inicio = 0x80100000;
        Programa(inicio, 0xFFFFFFFF);

        Assert.Throws<InvalidOperationException>(() =>
        {
            Mips.Chamar(inicio);
        });

        Assert.That(Mips.Rastro(), Does.Contain("0x80100000"));
    }

    [Test]
    public void Chamar_retorna_6_executando_o_delay_slot_de_JR()
    {
        Programa(0x80100000,
            0x24020005,
            0x03E00008,
            0x24420001);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(6u));
    }

    [Test]
    public void Executa_LUI_ORI_e_SRA()
    {
        Programa(0x80100000,
            0x3C081234,
            0x35085678,
            0x00081103,
            0x03E00008,
            0x00000000);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(0x01234567u));
    }

    [Test]
    public void SLTI_e_SLTIU_comparam_com_os_sinais_especificados()
    {
        Programa(0x80100000,
            0x2408FFFF,
            0x29020001,
            0x03E00008,
            0x00000000);
        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(1u));

        Cpu.Reiniciar();
        Programa(0x80100000,
            0x2408FFFF,
            0x2D020001,
            0x03E00008,
            0x00000000);
        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(0u));
    }

    [Test]
    public void LWL_e_LWR_leem_palavra_desalinhada()
    {
        Mem.W32(0x80110000, 0x44332211);
        Mem.W32(0x80110004, 0x88776655);
        Programa(0x80100000,
            0x3C058011,
            0x88A20004,
            0x98A20001,
            0x03E00008,
            0x00000000);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(0x55443322u));
    }

    [Test]
    public void LB_estende_o_sinal_e_LBU_nao()
    {
        Mem.W8(0x80110000, 0x80);
        Programa(0x80100000,
            0x3C058011,
            0x80A20000,
            0x03E00008,
            0x00000000);
        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(0xFFFFFF80u));

        Cpu.Reiniciar();
        Programa(0x80100000,
            0x3C058011,
            0x90A20000,
            0x03E00008,
            0x00000000);
        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(0x80u));
    }

    [Test]
    public void SWL_e_SWR_escrevem_palavra_desalinhada()
    {
        Mem.W32(0x80110000, 0x44332211);
        Mem.W32(0x80110004, 0x88776655);
        Programa(0x80100000,
            0x3C058011,
            0x3C08AABB,
            0x3508CCDD,
            0xA8A80004,
            0xB8A80001,
            0x03E00008,
            0x00000000);

        Mips.Chamar(0x80100000);

        Assert.That(Mem.U32(0x80110000), Is.EqualTo(0xBBCCDD11u));
        Assert.That(Mem.U32(0x80110004), Is.EqualTo(0x887766AAu));
    }

    [Test]
    public void Desvios_com_delay_slot_somam_de_1_a_10()
    {
        Programa(0x80100000,
            0x00001021,
            0x2408000A,
            0x00481021,
            0x2508FFFF,
            0x1500FFFD,
            0x00000000,
            0x03E00008,
            0x00000000);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(55u));
    }

    [Test]
    public void JAL_e_JR_executam_os_delay_slots_e_preservam_o_retorno()
    {
        Programa(0x80100100,
            0x27BDFFE8,
            0xAFBF0010,
            0x0C040080,
            0x24040007,
            0x8FBF0010,
            0x27BD0018,
            0x03E00008,
            0x00000000);
        Programa(0x80100200,
            0x03E00008,
            0x00841021);

        Assert.That(Mips.Chamar(0x80100100), Is.EqualTo(14u));
    }

    [Test]
    public void DIV_atualiza_HI_e_LO_com_divisao_com_sinal()
    {
        Programa(0x80100000,
            0x2408FFF9,
            0x24090002,
            0x0109001A,
            0x00001012,
            0x00001810,
            0x03E00008,
            0x00000000);

        Mips.Chamar(0x80100000);

        Assert.That(Cpu.R[Cpu.V0], Is.EqualTo(0xFFFFFFFDu));
        Assert.That(Cpu.R[Cpu.V1], Is.EqualTo(0xFFFFFFFFu));
        Assert.That(Cpu.Lo, Is.EqualTo(0xFFFFFFFDu));
        Assert.That(Cpu.Hi, Is.EqualTo(0xFFFFFFFFu));
    }

    [Test]
    public void DIVU_por_zero_produz_os_valores_documentados()
    {
        Programa(0x80100000,
            0x24080007,
            0x24090000,
            0x0109001B,
            0x00001012,
            0x00001810,
            0x03E00008,
            0x00000000);

        Mips.Chamar(0x80100000);

        Assert.That(Cpu.R[Cpu.V0], Is.EqualTo(0xFFFFFFFFu));
        Assert.That(Cpu.R[Cpu.V1], Is.EqualTo(7u));
        Assert.That(Cpu.Lo, Is.EqualTo(0xFFFFFFFFu));
        Assert.That(Cpu.Hi, Is.EqualTo(7u));
    }

    [Test]
    public void MULT_separa_o_produto_entre_HI_e_LO()
    {
        Programa(0x80100000,
            0x3C080001,
            0x3C090001,
            0x01090018,
            0x00001012,
            0x00001810,
            0x03E00008,
            0x00000000);

        Mips.Chamar(0x80100000);

        Assert.That(Cpu.R[Cpu.V0], Is.EqualTo(0u));
        Assert.That(Cpu.R[Cpu.V1], Is.EqualTo(1u));
        Assert.That(Cpu.Lo, Is.EqualTo(0u));
        Assert.That(Cpu.Hi, Is.EqualTo(1u));
    }

    [Test]
    public void MTHI_e_MTLO_escrevem_e_MFHI_e_MFLO_leem()
    {
        Programa(0x80100000,
            0x2408FFFF,
            0x01000011,
            0x01000013,
            0x00001010,
            0x00001812,
            0x03E00008,
            0x00000000);

        Mips.Chamar(0x80100000);

        Assert.That(Cpu.R[Cpu.V0], Is.EqualTo(0xFFFFFFFFu));
        Assert.That(Cpu.R[Cpu.V1], Is.EqualTo(0xFFFFFFFFu));
    }

    [Test]
    public void MTC0_e_MFC0_escrevem_e_leem_Cop0()
    {
        Programa(0x80100000,
            0x24080005,
            0x40886000,
            0x40026000,
            0x03E00008,
            0x00000000);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(5u));
        Assert.That(Mips.Cop0[12], Is.EqualTo(5u));
    }

    [Test]
    public void MTC2_e_MFC2_acessam_registrador_de_dados_GTE()
    {
        Gte.Reiniciar();
        Programa(0x80100000,
            0x24080005,
            0x48884800,
            0x48024800,
            0x03E00008,
            0x00000000);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(5u));
    }

    [Test]
    public void CTC2_e_CFC2_mapeiam_rd_para_registrador_de_controle_GTE()
    {
        Gte.Reiniciar();
        Programa(0x80100000,
            0x24081234,
            0x48C82800,
            0x48422800,
            0x03E00008,
            0x00000000);

        Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(0x1234u));
        Assert.That(Gte.LerControle(37), Is.EqualTo(0x1234u));
    }

    [Test]
    public void LWC2_e_SWC2_transferem_dado_entre_memoria_e_GTE()
    {
        Gte.Reiniciar();
        Mem.W32(0x80110000, 0x00001234);
        Programa(0x80100000,
            0x3C058011,
            0xC8A90000,
            0xE8A90004,
            0x03E00008,
            0x00000000);

        Mips.Chamar(0x80100000);

        Assert.That(Gte.LerDado(9), Is.EqualTo(0x1234u));
        Assert.That(Mem.U32(0x80110004), Is.EqualTo(0x1234u));
    }

    [Test]
    public void Chamada_BIOS_invoca_o_callback_e_retorna_em_V0()
    {
        Mips.ChamarBios = (tabela, numero) => tabela == 'B' && numero == 0x32 ? 42u : 0u;
        try
        {
            Programa(0x80100000,
                0x240A00B0,
                0x01400008,
                0x24090032);

            Assert.That(Mips.Chamar(0x80100000), Is.EqualTo(42u));
        }
        finally
        {
            Mips.ChamarBios = null;
        }
    }

    [Test]
    public void Intercepta_JAL_com_CSharp_e_pode_desligar_a_interceptacao()
    {
        Despacho.Limpar();
        Despacho.Registrar(typeof(MipsTests).Assembly);
        Programa(0x80100100,
            0x27BDFFE8,
            0xAFBF0010,
            0x0C040080,
            0x24040007,
            0x8FBF0010,
            0x27BD0018,
            0x03E00008,
            0x00000000);
        Programa(0x80100200,
            0x03E00008,
            0x00841021);

        try
        {
            Assert.That(Mips.Chamar(0x80100100), Is.EqualTo(700u));

            Despacho.Desligar(0x80100200);
            Assert.That(Mips.Chamar(0x80100100), Is.EqualTo(14u));
        }
        finally
        {
            Despacho.Limpar();
        }
    }

    [Ps1(0x80100200)]
    public static int Dobro(int a) => a * 100;

    [Test]
    public void GAME_EXE_executa_srand_e_rand_originais()
    {
        PrepararGame();

        Mips.Chamar(0x8006D378, 1);

        Assert.That(Mips.Chamar(0x8006D348), Is.EqualTo(16838u));
        Assert.That(Mips.Chamar(0x8006D348), Is.EqualTo(5758u));
        Assert.That(Mips.Chamar(0x8006D348), Is.EqualTo(10113u));
    }

    [Test]
    public void PsyQ_srand_e_rand_produzem_a_sequencia_da_referencia()
    {
        PsyQ.srand(1);

        Assert.That(PsyQ.rand(), Is.EqualTo(16838u));
        Assert.That(PsyQ.rand(), Is.EqualTo(5758u));
        Assert.That(PsyQ.rand(), Is.EqualTo(10113u));
    }

    [Test]
    public void GAME_EXE_interpreta_rand_com_a_versao_CSharp_registrada()
    {
        PrepararGame();
        Despacho.Registrar(typeof(PsyQ).Assembly);
        Programa(0x80100000,
            0xAFBF0010,
            0x24040001,
            Jal(0x8006D378),
            0x00000000,
            Jal(0x8006D348),
            0x00000000,
            0x00408021,
            Jal(0x8006D348),
            0x00000000,
            0x00408821,
            Jal(0x8006D348),
            0x00000000,
            0x00409021,
            0x8FBF0010,
            0x03E00008,
            0x00000000);

        try
        {
            Mips.Chamar(0x80100000);

            Assert.That(Cpu.R[16], Is.EqualTo(16838u));
            Assert.That(Cpu.R[17], Is.EqualTo(5758u));
            Assert.That(Cpu.R[18], Is.EqualTo(10113u));
        }
        finally
        {
            Despacho.Limpar();
        }
    }

    [Test]
    public void GAME_EXE_executa_reset_game_vars_original()
    {
        PrepararGame();
        Mem.W16(0x800B4318 + 0x34, 0);
        Mem.W16(0x800B4318 + 0xF4 + 0x34, 0xFFFF);

        Mips.Chamar(0x80014498);

        Assert.That(Mem.U32(0x800941B0), Is.EqualTo(50000u));
        Assert.That(Mem.U16(0x800B4318 + 0x42), Is.EqualTo(0x17Cu));
        Assert.That(Mem.U16(0x800B4318 + 0x48), Is.EqualTo(0x180u));
        Assert.That(Mem.U16(0x800B4318 + 0xF4 + 0x42), Is.EqualTo(0u));
    }

    // T6.7 item 4 (feito junto com a T4.6): a versão C# de reset_game_vars deixa a RAM igual à original.
    [Test]
    public void GAME_EXE_reset_game_vars_CSharp_igual_ao_original()
    {
        PrepararGame();
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            // estado inicial variado: personagens 0, 2 e 5 ativos, os outros inativos, lixo nos campos
            for (uint i = 0; i < 8; i++)
            {
                uint p = 0x800B4318 + i * 0xF4;
                Mem.W16(p + 0x34, (i == 0 || i == 2 || i == 5) ? 0u : 0xFFFFu);
                Mem.W16(p + 0x42, 0x1234); Mem.W16(p + 0x48, 0x5678);
                Mem.W8(p + 0x9D, 0xAA); Mem.W8(p + 0x9F, 0xBB);
            }
            Mem.W32(0x80093E1C, 0xDEADBEEF);
            byte[] inicial = (byte[])Mem.Ram.Clone();

            Despacho.Desligar(0x80014498);
            Mips.Chamar(0x80014498);
            byte[] original = (byte[])Mem.Ram.Clone();
            Despacho.Ligar(0x80014498);

            Array.Copy(inicial, Mem.Ram, inicial.Length);
            Despacho.Chamar(0x80014498);

            // ignora só a área de pilha temporária (abaixo do sp atual)
            uint sp = Cpu.R[Cpu.SP] & 0x1FFFFF;
            for (int k = 0; k < Mem.Ram.Length; k++)
            {
                if (k >= sp - 0x10000 && k < sp + 0x10) continue;
                Assert.That(Mem.Ram[k], Is.EqualTo(original[k]), $"diferença em 0x{0x80000000 + (uint)k:X8}");
            }
            Assert.That(Mem.U16(0x800B4318 + 2 * 0xF4 + 0x48), Is.EqualTo(0x180u));
            Assert.That(Mem.U16(0x800B4318 + 1 * 0xF4 + 0x42), Is.EqualTo(0x1234u));
        }
        finally
        {
            Despacho.Limpar();
        }
    }

    [TestCase(false, 6, 1, 0)]
    [TestCase(true, 6, 1, 0)]
    [TestCase(false, 5, 1, 0)]
    [TestCase(true, 5, 1, 0)]
    [TestCase(false, 6, 0, 0)]
    [TestCase(true, 6, 0, 0)]
    [TestCase(false, 6, 1, 1)]
    [TestCase(true, 6, 1, 1)]
    public void Hud_da_fase_seis_zera_campos_dos_objetos_apontados(bool csharp, int nivel, int ativo, int placar)
    {
        PrepararGame();
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            for (uint i = 0; i < 8; i++)
                Mem.W16(0x800B434C + i * 0xF4, 0xFFFF);
            Mem.W16(0x800B435A, 0);
            Mem.W16(0x800B444E, 0);
            Mem.W32(0x80093D58, (uint)nivel);
            Mem.W32(0x80093D60, (uint)ativo);
            Mem.W32(0x800941B8, (uint)placar);
            Mem.W32(0x80093DD0, 0);
            Mem.W32(0x8009242C, 0x801D0000);
            Mem.W32(0x80092430, 0x801D0000);
            Mem.W32(0x80092434, 0x801D0000);
            Mem.W8(0x801D0000, 0);
            Mem.Preencher(0x800941D4, 0xA5, 12);
            for (uint i = 0; i < 3; i++)
            {
                Mem.W32(0x800941C8 + i * 4, 0x801C0000 + i * 32);
                Mem.Preencher(0x801C0000 + i * 32, 0xA5, 32);
            }

            if (csharp) Despacho.Chamar(0x800620BC);
            else Mips.Chamar(0x800620BC);

            uint esperado = nivel == 6 && ativo != 0 && placar == 0 ? 0xA5A50000u : 0xA5A5A5A5u;
            for (uint i = 0; i < 3; i++)
            {
                Assert.That(Mem.U32(0x801C000C + i * 32), Is.EqualTo(esperado));
                Assert.That(Mem.U32(0x800941C8 + i * 4), Is.EqualTo(0x801C0000 + i * 32));
                Assert.That(Mem.U32(0x800941D4 + i * 4), Is.EqualTo(0xA5A5A5A5u));
            }
        }
        finally
        {
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [TestCase(false, 0)]
    [TestCase(false, 1)]
    [TestCase(true, 0)]
    [TestCase(true, 1)]
    public void Ataque_de_arma_preserva_quarto_word_do_buffer(bool csharp, int retornoHandler)
    {
        PrepararGame();
        var chamarOriginal = Despacho.ChamarOriginal;
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Despacho.ChamarOriginal = Mips.Chamar;
            Mem.W32(0x8008D494, 0x801C1000);
            foreach (uint matriz in new uint[] { 0x801C1000, 0x800BA234 })
            {
                Mem.Preencher(matriz, 0, 32);
                Mem.W16(matriz, 0x1000);
                Mem.W16(matriz + 8, 0x1000);
                Mem.W16(matriz + 16, 0x1000);
            }
            Mem.W8(0x800B4396, 0);
            Mem.W16(0x800B436A, 0);
            Mem.W32(0x8009A3C8, 0x1DD);
            Mem.W16(0x8009A3DE, 2);
            for (uint i = 2; i < 8; i++)
                Mem.W16(0x800B434C + i * 0xF4, 0xFFFF);
            Mem.W32(0x8009479C, 1);
            Mem.Preencher(0x8009EC70, 0, 24);
            Mem.W16(0x8009EC70, 0x8000);
            Mem.W16(0x8009EC72, 0x8000);
            Mem.W16(0x8009EC74, 0x7FFF);
            Mem.W16(0x8009EC76, 0x7FFF);
            Mem.W16(0x8009EC7C, 1);
            Mem.W32(0x80094044, 0x801D0000);
            // O handler sintético observa a2[3] sem depender do quadro de pilha de cada versão.
            Programa(0x801D0000,
                0x8CC2000C,
                0x3C08801D,
                0xAD020100,
                0xAD060104,
                0x03E00008,
                0x24020000u | (uint)retornoHandler);
            Mem.Preencher(Cpu.R[Cpu.SP] - 0x100, 0xA5, 0x100);

            uint resultado = csharp
                ? Despacho.Chamar(0x8001D10C, 0, 0)
                : Mips.Chamar(0x8001D10C, 0, 0);

            Assert.That(resultado, Is.EqualTo((uint)retornoHandler));
            Assert.That(Mem.U32(0x801D0100), Is.EqualTo(1u));
            Assert.That(Mem.U32(Mem.U32(0x801D0104) + 12), Is.EqualTo((uint)retornoHandler));
            Assert.That(Mem.U16(0x8009A3DE), Is.EqualTo(2 - retornoHandler));
        }
        finally
        {
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Vetores_de_efeito_preservam_componentes_transformados(
        [Values(false, true)] bool csharp,
        [Values(0, 1)] int slot,
        [Values(0, 0x4000, 0x6000)] int flags,
        [Values(0, 2)] int bloqueio)
    {
        PrepararGame();
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Mem.W32(0x8008D494, 0x801C1000);
            uint matriz = 0x800BA274 + (uint)slot * 0x1F8;
            foreach (uint endereco in new[] { 0x801C1000u, matriz })
            {
                Mem.Preencher(endereco, 0, 32);
                Mem.W16(endereco, 0x1000);
                Mem.W16(endereco + 8, 0x1000);
                Mem.W16(endereco + 16, 0x1000);
            }
            Mem.W32(matriz + 20, 1 << 16);
            Mem.W32(matriz + 24, 2 << 16);
            Mem.W32(matriz + 28, 3 << 16);
            Mem.W32(0x8008D490, 0);
            Mem.W32(0x8008D4A4, 11 << 16);
            Mem.W32(0x8008D4A8, 12 << 16);
            Mem.W32(0x8008D4AC, 13 << 16);
            int[] vetores = { 100, -20, 30, 0, 4, 5, -6, 0, -40, 50, -60, 0, 7, -8, 9, 0 };
            for (int i = 0; i < vetores.Length; i++)
                Mem.W32(0x80091BAC + (uint)i * 4, (uint)(vetores[i] << 16));
            Mem.W32(0x800B4334 + (uint)slot * 0xF4, (uint)flags);
            Mem.W32(0x800B4400 + (uint)slot * 0xF4, (uint)bloqueio);
            Mem.W32(0x8009D1F4, uint.MaxValue);
            Mem.W32(0x8009D218, uint.MaxValue);
            Mem.Preencher(Cpu.R[Cpu.SP] - 0x100, 0xA5, 0x100);

            if (csharp) Despacho.Chamar(0x80040FAC, (uint)slot);
            else Mips.Chamar(0x80040FAC, (uint)slot);

            bool gerar = (flags & 0x4000) != 0 && bloqueio == 0;
            int[][] posicoes = { new[] { 112, -6, 46 }, new[] { -28, 64, -44 } };
            int[][] velocidades = { new[] { 4, 5, -6 }, new[] { 7, -8, 9 } };
            for (int i = 0; i < 2; i++)
            {
                uint efeito = 0x8009D1F4 + (uint)i * 0x24;
                Assert.That(Mem.U32(efeito), Is.EqualTo(gerar ? 0x36Du : uint.MaxValue));
                if (!gerar) continue;
                for (int eixo = 0; eixo < 3; eixo++)
                {
                    Assert.That(Mem.S32(efeito + 4 + (uint)eixo * 4), Is.EqualTo(posicoes[i][eixo] << 16));
                    Assert.That(Mem.S16(efeito + 0x10 + (uint)eixo * 2), Is.EqualTo(velocidades[i][eixo]));
                }
            }
            Assert.That(Mem.U32(0x800B4400 + (uint)slot * 0xF4),
                Is.EqualTo((uint)(bloqueio | ((flags & 0x2000) != 0 ? 1 : 0))));
            Assert.That(Mem.U32(0x8008D494), Is.EqualTo(0x801C1000u));
        }
        finally
        {
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [TestCase(0x20E, 0x1F, 0x3C00, true, 32)]
    [TestCase(0x20E, 0x1F, 0x3C00, true, 0)]
    [TestCase(0x20D, 0xDB, 0x2400, false, 32)]
    [TestCase(0x217, 0xDD, 0x3C00, false, 32)]
    [TestCase(0x20A, 0xDD, 0x3C00, false, 32)]
    [TestCase(0x1E4, 0xDA, 0x3C00, false, 32)]
    [TestCase(0x1F3, 0xDC, 0x4800, false, 32)]
    [TestCase(0x1F9, 0xDC, 0x4800, false, 32)]
    [TestCase(0x1F1, 0x34, 0x3C00, false, 32)]
    [TestCase(0x1F8, 0xDC, 0x3C00, false, 32)]
    [TestCase(0x1DD, 0xDB, 0x3C00, false, 32)]
    [TestCase(0x1ED, 0xDB, 0x3C00, false, 32)]
    [TestCase(0x208, 0xDB, 0x3C00, false, 32)]
    [TestCase(0x1D9, 0xDE, 0x3C00, true, 32)]
    [TestCase(0x1DE, 0xDE, 0x3C00, true, 32)]
    [TestCase(0x209, 0x1D, 0x3C00, false, 32)]
    [TestCase(0x210, 0x1F, 0x3C00, true, 32)]
    public void Queda_de_arma_preserva_som_e_parada_do_giro(int modelo, int som, int tom, bool pararGiro, int giro)
    {
        foreach (bool csharp in new[] { false, true })
        {
            PrepararGame();
            var chamarOriginal = Despacho.ChamarOriginal;
            try
            {
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                const uint arma = 0x801C0000;
                Mem.Preencher(arma, 0, 0x24);
                Mem.W32(arma, (uint)modelo);
                Mem.W32(arma + 8, 0xA0000);
                Mem.W16(arma + 0x16, 5);
                Mem.W16(arma + 0x18, 4);
                Mem.W16(arma + 0x1A, (ushort)giro);
                Mem.W16(arma + 0x20, 16);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093554, 0);
                Mem.W32(0x8009354C, 0x1000);
                Mem.W8(0x80093D6E, 0xFF);
                Mem.Preencher(0x80094708, 0, 24);
                Mem.Preencher(0x800A79C8, 0, 0x40);
                for (uint i = 0; i < 0x100; i++)
                {
                    Mem.W32(0x800B6AB8 + i * 4, 0x1000 + i * 0x20);
                    Mem.W8(0x800B6F68 + i, 0);
                }

                if (csharp) Despacho.Chamar(0x8002B2E4, arma);
                else Mips.Chamar(0x8002B2E4, arma);

                bool tocar = !pararGiro || giro != 0;
                Assert.That(Mem.U32(0x80093550), Is.EqualTo(tocar ? 1u : 0u), $"C#={csharp}");
                if (tocar)
                {
                    Assert.That(Mem.U32(0x800A79E4), Is.EqualTo((uint)(0x2000 + som * 0x20)), $"C#={csharp}");
                    Assert.That(Mem.U16(0x800A79DE), Is.EqualTo(tom), $"C#={csharp}");
                }
                Assert.That(Mem.S16(arma + 0x1A), Is.EqualTo(pararGiro ? 0 : giro));
                Assert.That(Mem.U16(arma + 0x1E), Is.EqualTo(1));
                Assert.That(Mem.S16(arma + 0x18), Is.EqualTo(1));
                Assert.That(Mem.U32(arma + 8), Is.Zero);
                Assert.That(Mem.U16(arma + 0x20), Is.Zero);
            }
            finally
            {
                Despacho.ChamarOriginal = chamarOriginal;
                Despacho.Limpar();
                Gte.Reiniciar();
            }
        }
    }

    [Test, Combinatorial]
    public void Wrapper_de_deteccao_preserva_retorno_e_vetor(
        [Values(false, true)] bool csharp,
        [Values(0, 1)] int slot,
        [Values(0, 1, 2)] int retornoHandler)
    {
        PrepararGame();
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Despacho.ChamarOriginal = Mips.Chamar;
            Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
            Mem.W32(0x8008D494, 0x801C1000);
            Mem.Preencher(0x801C1000, 0, 32);
            Mem.W16(0x801C1000, 0x1000);
            Mem.W16(0x801C1008, 0x1000);
            Mem.W16(0x801C1010, 0x1000);
            Mem.W32(0x8008D490, 0);
            Mem.W32(0x8008D4A4, 11 << 16);
            Mem.W32(0x8008D4A8, 12 << 16);
            Mem.W32(0x8008D4AC, 13 << 16);
            uint origem = 0x800BA294 + (uint)slot * 0x1F8;
            Mem.W32(origem, 100 << 16);
            Mem.W32(origem + 4, unchecked((uint)(-20 << 16)));
            Mem.W32(origem + 8, 30 << 16);
            Mem.W32(0x8009479C, 1);
            Mem.Preencher(0x8009EC70, 0, 0x24);
            Mem.W16(0x8009EC70, 110);
            Mem.W16(0x8009EC72, 42);
            Mem.W16(0x8009EC74, 112);
            Mem.W16(0x8009EC76, 44);
            Mem.W16(0x8009EC7C, 1);
            Mem.W32(0x80094044, 0x801D0000);
            Programa(0x801D0000,
                0x3C08801D,
                0x8CC90000, 0xAD090100,
                0x8CC90004, 0xAD090104,
                0x8CC90008, 0xAD090108,
                0x8CC9000C, 0xAD09010C,
                0x03E00008, 0x24020000u | (uint)retornoHandler);
            Mem.Preencher(Cpu.R[Cpu.SP] - 0x100, 0xA5, 0x100);
            Mips.InterceptarCSharp = csharp;

            uint retorno = csharp
                ? Despacho.Chamar(0x8001CED0, (uint)slot, 4)
                : Mips.Chamar(0x8001CED0, (uint)slot, 4);

            Assert.That(retorno, Is.EqualTo((uint)retornoHandler));
            Assert.That(Mem.S32(0x801D0100), Is.EqualTo(111 << 16));
            Assert.That(Mem.S32(0x801D0104), Is.EqualTo(-8 << 16));
            Assert.That(Mem.S32(0x801D0108), Is.EqualTo(43 << 16));
            Assert.That(Mem.U32(0x801D010C), Is.Zero);
            Assert.That(Mem.U16(0x800B436A + (uint)slot * 0xF4), Is.EqualTo(0x8000));
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Movimento_vinculado_preserva_vetores_e_limites_de_velocidade(
        [Values(false, true)] bool csharp,
        [Values(2, 4)] int slot,
        [Values(0x110, 0x115, 0x116)] int acao,
        [Values(-4, 0, 95, 96)] int velocidade)
    {
        PrepararGame();
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        Mips.InterceptarCSharp = csharp;
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Despacho.ChamarOriginal = Mips.Chamar;
            Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
            Mem.Preencher(0x8009A3C8, 0, 64 * 0x24);
            Mem.W32(0x800940B0, 1);
            Mem.W16(0x800B435A, 100);
            Mem.W32(0x800B4348, unchecked((uint)(-1000 << 16)));
            uint ator = 0x800B4318 + (uint)slot * 0xF4;
            uint vinculado = ator + 0xF4;
            Mem.W32(ator + 0xC, (uint)acao);
            Mem.W32(ator + 0xD8, (uint)velocidade);
            Mem.W32(ator + 0xDC, 1);
            Mem.W32(ator + 0xE0, 2);
            Mem.W16(ator + 0x58, (ushort)(slot + 1));
            Mem.W16(vinculado + 0x50, 1);
            Mem.W32(0x80093550, 0);
            Mem.W8(0x80093D6E, 0xFF);
            Mem.W32(0x8008D494, 0x801C1000);
            Mem.W32(0x8008D490, 0);
            uint matriz = 0x800BA214 + (uint)slot * 0x1F8;
            foreach (uint endereco in new[] { 0x801C1000u, matriz })
            {
                Mem.Preencher(endereco, 0, 32);
                Mem.W16(endereco, 0x1000);
                Mem.W16(endereco + 8, 0x1000);
                Mem.W16(endereco + 16, 0x1000);
            }
            Mem.W32(matriz + 20, 1 << 16);
            Mem.W32(matriz + 24, 2 << 16);
            Mem.W32(matriz + 28, 3 << 16);
            Mem.W32(0x8008D4A4, 11 << 16);
            Mem.W32(0x8008D4A8, 12 << 16);
            Mem.W32(0x8008D4AC, 13 << 16);
            uint origem = 0x800BA2DC + (uint)slot * 0x1F8;
            Mem.W32(origem, 100 << 16);
            Mem.W32(origem + 4, unchecked((uint)(-20 << 16)));
            Mem.W32(origem + 8, 30 << 16);
            Mem.W32(0x8009D1F4, uint.MaxValue);
            Mem.Preencher(Cpu.R[Cpu.SP] - 0x100, 0xA5, 0x100);

            if (csharp) Despacho.Chamar(0x80055C30, (uint)slot);
            else Mips.Chamar(0x80055C30, (uint)slot);

            Assert.That(Mem.S32(vinculado + 0x28), Is.EqualTo(111 << 16));
            Assert.That(Mem.S32(vinculado + 0x2C), Is.EqualTo(0x680000));
            Assert.That(Mem.S32(vinculado + 0x30), Is.EqualTo(43 << 16));
            int esperada = acao == 0x115 ? (velocidade < 0 ? velocidade + 4 : velocidade < 0x60 ? velocidade + 1 : velocidade)
                : acao == 0x116 && velocidade > 0 ? velocidade - 4 : velocidade;
            Assert.That(Mem.S32(ator + 0xD8), Is.EqualTo(esperada));
            Assert.That(Mem.U32(ator + 0xC), Is.EqualTo((uint)acao));
            Assert.That(Mem.U32(0x8009D1F4), Is.EqualTo(acao == 0x116 ? 0x367u : uint.MaxValue));
            if (acao == 0x116)
            {
                Assert.That(Mem.S32(0x8009D1F8), Is.EqualTo(12 << 16));
                Assert.That(Mem.S32(0x8009D1FC), Is.EqualTo(78 << 16));
                Assert.That(Mem.S32(0x8009D200), Is.EqualTo(-120 << 16));
            }
            Assert.That(Mem.U32(0x8008D494), Is.EqualTo(0x801C1000u));
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Estados_de_movimento_preservam_coordenadas_com_sinal(
        [Values(1, 2, 3, 5)] int estado,
        [Values(-5000, -1000, 100)] int x,
        [Values(-2000, 2000)] int alvoX)
    {
        byte[]? esperado = null;
        foreach (bool csharp in new[] { false, true })
        {
            PrepararGame();
            var chamarOriginal = Despacho.ChamarOriginal;
            bool interceptar = Mips.InterceptarCSharp;
            Mips.InterceptarCSharp = csharp;
            try
            {
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                const uint objeto = 0x801C0000;
                Mem.Preencher(objeto, 0, 0x24);
                Mem.W32(objeto, 0x36);
                Mem.W32(objeto + 4, (uint)(x << 16));
                Mem.W32(objeto + 0xC, unchecked((uint)(-300 << 16)));
                Mem.W16(objeto + 0x10, 0xF800);
                Mem.W16(objeto + 0x12, 0xFE00);
                Mem.W16(objeto + 0x16, 0x7F0);
                Mem.W16(objeto + 0x1A, (ushort)estado);
                Mem.W16(objeto + 0x1C, 1);
                Mem.W16(objeto + 0x20, unchecked((ushort)-20));
                Mem.W32(0x800B4340, (uint)(alvoX << 16));
                Mem.W32(0x800B4348, unchecked((uint)(-2000 << 16)));
                Mem.W32(0x80093D60, 3);
                Mem.W32(0x80093DD0, 1);
                Mem.W32(0x800941A0, 0x1800);
                Mem.W32(0x80093550, 0);
                Mem.W8(0x80093D6E, 0xFF);

                if (csharp) Despacho.Chamar(0x800420F8, objeto);
                else Mips.Chamar(0x800420F8, objeto);

                var atual = Enumerable.Range(0, 0x24).Select(i => Mem.U8(objeto + (uint)i)).ToArray();
                if (esperado is null) esperado = atual;
                else Assert.That(atual, Is.EqualTo(esperado));
                Assert.That(Mem.S32(objeto + 4), Is.EqualTo(Math.Clamp(x << 16, -0x10100000, 0)));
                Assert.That(Mem.U32(0x800947C8), Is.EqualTo(objeto));
            }
            finally
            {
                Mips.InterceptarCSharp = interceptar;
                Despacho.ChamarOriginal = chamarOriginal;
                Despacho.Limpar();
                Gte.Reiniciar();
            }
        }
    }

    [Test, Combinatorial]
    public void Explosao_preserva_contador_tipos_e_vetor_do_handler(
        [Values(false, true)] bool csharp,
        [Values(-2, 0, 1, 2, 32767)] int contador,
        [Values(1, 3, 0x17, 0x18, 0x19)] int tipo)
    {
        PrepararGame();
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Despacho.ChamarOriginal = Mips.Chamar;
            Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
            const uint arma = 0x801C0000;
            Mem.Preencher(arma, 0, 0x24);
            Mem.W32(arma, 0x1F3);
            Mem.W32(arma + 4, 100 << 16);
            Mem.W32(arma + 12, 30 << 16);
            Mem.W16(arma + 0x16, (ushort)contador);
            Mem.W32(0x80093550, 0);
            Mem.W32(0x80093554, 0);
            Mem.W8(0x80093D6E, 0xFF);
            Mem.W32(0x800941A8, 0);
            Mem.W32(0x80094190, 0);
            Mem.W32(0x8009D1F4, uint.MaxValue);
            Mem.W32(0x8009D218, uint.MaxValue);
            Mem.W32(0x8009479C, 1);
            Mem.Preencher(0x8009EC70, 0, 0x24);
            Mem.W16(0x8009EC70, 99);
            Mem.W16(0x8009EC72, 29);
            Mem.W16(0x8009EC74, 101);
            Mem.W16(0x8009EC76, 31);
            Mem.W16(0x8009EC7C, (ushort)tipo);
            Mem.W32(0x80094040 + (uint)tipo * 4, 0x801D0000);
            uint[] programa = {
                0x3C08801D,
                0x8CC90000, 0xAD090100,
                0x8CC90004, 0xAD090104,
                0x8CC90008, 0xAD090108,
                0x03E00008, 0x24020001
            };
            for (int i = 0; i < programa.Length; i++) Mem.W32(0x801D0000 + (uint)i * 4, programa[i]);
            Mem.W32(0x801D0100, 0xDEADBEEF);
            Mem.Preencher(Cpu.R[Cpu.SP] - 0x400, 0xA5, 0x400);
            Mips.InterceptarCSharp = csharp;

            if (csharp) Despacho.Chamar(0x8002BC1C, arma);
            else Mips.Chamar(0x8002BC1C, arma);

            bool explodir = contador == 1;
            bool chamar = explodir && tipo != 0x17 && tipo != 0x18;
            Assert.That(Mem.S16(arma + 0x16), Is.EqualTo(contador == 0 ? -2 : contador - 1));
            Assert.That(Mem.U32(arma), Is.EqualTo(explodir ? uint.MaxValue : 0x1F3u));
            Assert.That(Mem.U32(0x800941A8), Is.EqualTo(explodir ? 16u : 0u));
            Assert.That(Mem.U32(0x80094190), Is.EqualTo(explodir ? 4u : 0u));
            Assert.That(Mem.U32(0x8009D1F4), Is.EqualTo(explodir ? 0x37Cu : uint.MaxValue));
            Assert.That(Mem.U32(0x8009D218), Is.EqualTo(explodir ? 0x25Bu : uint.MaxValue));
            Assert.That(Mem.U32(0x801D0100), Is.EqualTo(chamar ? 100u << 16 : 0xDEADBEEF));
            Assert.That(Mem.S16(0x8009EC80), Is.EqualTo(chamar ? -1 : 0));
            if (chamar)
            {
                Assert.That(Mem.S32(0x801D0104), Is.Zero);
                Assert.That(Mem.S32(0x801D0108), Is.EqualTo(30 << 16));
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Disparos_preservam_altura_angulo_e_tentativas(
        [Values(0x80030310u, 0x80030440u, 0x8004E6ACu)] uint funcao,
        [Values(0, 1)] int slot,
        [Values(0, 0x100, 0x700, 0x7FF)] int angulo,
        [Values(0x1F8, 0x203)] int modelo)
    {
        foreach (bool csharp in new[] { false, true })
        {
            PrepararGame();
            var chamarOriginal = Despacho.ChamarOriginal;
            bool interceptar = Mips.InterceptarCSharp;
            try
            {
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093554, 0);
                Mem.W8(0x80093D6E, 0xFF);
                Mem.W32(0x8008D494, 0x801C1000);
                Mem.Preencher(0x801C1000, 0, 32);
                Mem.W16(0x801C1000, 0x1000);
                Mem.W16(0x801C1008, 0x1000);
                Mem.W16(0x801C1010, 0x1000);
                Mem.W32(0x8008D490, 0);
                Mem.W32(0x8008D4A4, 11 << 16);
                Mem.W32(0x8008D4A8, 12 << 16);
                Mem.W32(0x8008D4AC, 13 << 16);
                foreach (uint baseOrigem in new[] { 0x800BA228u, 0x800BA248u })
                {
                    uint origem = baseOrigem + (uint)slot * 0x1F8;
                    Mem.W32(origem, 100 << 16);
                    Mem.W32(origem + 4, unchecked((uint)(-20 << 16)));
                    Mem.W32(origem + 8, 30 << 16);
                }
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                Mem.W32(ator + 0x28, 100 << 16);
                Mem.W32(ator + 0x2C, unchecked((uint)(-60 << 16)));
                Mem.W32(ator + 0x30, 30 << 16);
                Mem.W16(ator + 0x34, (ushort)(slot == 0 ? 2 : 0));
                Mem.W16(ator + 0x38, (ushort)angulo);
                Mem.W8(ator + 0x7D, 0);
                Mem.W8(ator + 0x7E, (byte)(slot == 0 ? 0xFF : 1));
                Mem.W32(0x8009A3C8 + (uint)slot * 0x24, (uint)modelo);
                uint sp = Cpu.R[Cpu.SP];
                Mem.Preencher(sp - 0x400, 0xA5, 0x400);
                Mips.InterceptarCSharp = csharp;

                uint retorno = csharp ? Despacho.Chamar(funcao, (uint)slot) : Mips.Chamar(funcao, (uint)slot);

                uint arma = sp - (csharp ? 0x20u : 0x58u);
                int final = (ushort)(funcao == 0x8004E6AC ? (angulo + 0x180) << 5
                    : (angulo << 5) + (funcao == 0x80030440 ? 0x180 : 0));
                int x = (100 << 16) + Mem.S16(0x800802D0 + (uint)(final >> 5) * 2) * 0x2000;
                int z = (30 << 16) - Mem.S16(0x800806D0 + (uint)(final >> 5) * 2) * 0x2000;
                Assert.That(retorno, Is.Zero);
                Assert.That(Mem.U32(arma), Is.EqualTo(funcao == 0x8004E6AC || funcao == 0x80030440 && modelo == 0x203 ? 0x1F3u : (uint)modelo));
                Assert.That(Mem.S32(arma + 4), Is.EqualTo(x));
                Assert.That(Mem.S32(arma + 8), Is.EqualTo((funcao == 0x8004E6AC ? -124 : -20) << 16));
                Assert.That(Mem.S32(arma + 12), Is.EqualTo(z));
                Assert.That(Mem.U16(arma + 16), Is.EqualTo(final));
                Assert.That(Mem.S16(arma + 0x1C), Is.EqualTo(slot));
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
            }
            finally
            {
                Mips.InterceptarCSharp = interceptar;
                Despacho.ChamarOriginal = chamarOriginal;
                Despacho.Limpar();
                Gte.Reiniciar();
            }
        }
    }

    [Test]
    [Explicit("Medição de desempenho do interpretador MIPS")]
    public void Velocidade_do_interpretador_em_loop_de_10_milhoes()
    {
        Programa(0x80100000,
            0x00001021,
            0x3C080098,
            0x35089680,
            0x00481021,
            0x2508FFFF,
            0x1500FFFD,
            0x00000000,
            0x03E00008,
            0x00000000);

        long instrucoesAntes = Mips.Instrucoes;
        var cronometro = Stopwatch.StartNew();
        Mips.Chamar(0x80100000);
        cronometro.Stop();

        long executadas = Mips.Instrucoes - instrucoesAntes;
        double milhoesPorSegundo = executadas / cronometro.Elapsed.TotalSeconds / 1_000_000;
        TestContext.Progress.WriteLine($"{milhoesPorSegundo:F2} milhões de instruções/s ({executadas:N0} instruções)");
        Assert.That(executadas, Is.EqualTo(40_000_005));
        Assert.That(milhoesPorSegundo, Is.GreaterThanOrEqualTo(30));
    }

    [Test]
    public void GetGraphType_compara_com_MIPS()
    {
        PrepararGame();
        Mem.W8(0x800872EC, 2);
        CompararComOriginal(0x8006F09C);
    }

    [Test]
    public void GetVideoMode_compara_com_MIPS()
    {
        PrepararGame();
        Mem.W32(0x8008CB18, 0x12345678);
        CompararComOriginal(0x8007675C);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void get_mode_compara_com_MIPS(byte graphType)
    {
        PrepararGame();
        Mem.W8(0x800872EC, graphType);
        CompararComOriginal(0x80070344, 1, 2, 0xFFFFFFFF);
    }

    [Test]
    public void get_tw_nulo_e_nao_nulo_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x80070580, 0);

        const uint tw = 0x801D1000;
        Mem.W8(tw, 0x50);
        Mem.W8(tw + 2, 0xA0);
        Mem.W16(tw + 4, 0x60);
        Mem.W16(tw + 6, 0x40);
        CompararComOriginal(0x80070580, tw);
    }

    [Test]
    public void GetClut_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E4E4, 0x2F3, 0x345);
    }

    [Test]
    public void SetDefDrawEnv_compara_com_MIPS()
    {
        PrepararGame();
        const uint env = 0x801D1000;
        Mem.W32(0x8008CB18, 0);
        Mem.W8(0x800872EC, 0);
        CompararComOriginal(0x8006E310, env, 32, 48, 320, 0x100);

        Mem.W32(0x8008CB18, 1);
        Mem.W8(0x800872EC, 2);
        CompararComOriginal(0x8006E310, env, 40, 56, 320, 0x121);
    }

    [Test]
    public void SetDefDispEnv_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E3E0, 0x801D1000, 20, 40, 320, 240);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void GetTPage_compara_com_MIPS(byte graphType)
    {
        PrepararGame();
        Mem.W8(0x800872EC, graphType);
        CompararComOriginal(0x8006E41C, 2, 3, 0x3FF, 0x300);
    }

    [Test]
    public void SetDrawMode_compara_com_MIPS()
    {
        PrepararGame();
        Mem.W8(0x800872EC, 1);
        const uint prim = 0x801D1000;
        const uint tw = 0x801D1100;
        Mem.W8(tw, 0x40);
        Mem.W8(tw + 2, 0x80);
        Mem.W16(tw + 4, 0x50);
        Mem.W16(tw + 6, 0x30);
        CompararComOriginal(0x80070048, prim, 1, 2, 0x123, tw);
    }

    [TestCase(0)]
    [TestCase(1)]
    public void SetSemiTrans_compara_com_MIPS(int ligado)
    {
        PrepararGame();
        const uint prim = 0x801D1000;
        Mem.W8(prim + 7, 0xA5);
        CompararComOriginal(0x8006E6F8, prim, (uint)ligado);
    }

    [TestCase(0)]
    [TestCase(1)]
    public void SetShadeTex_compara_com_MIPS(int ligado)
    {
        PrepararGame();
        const uint prim = 0x801D1000;
        Mem.W8(prim + 7, 0xA5);
        CompararComOriginal(0x8006E720, prim, (uint)ligado);
    }

    [Test]
    public void SetPolyF3_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E748, 0x801D1000);
    }

    [Test]
    public void SetPolyF4_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E798, 0x801D1000);
    }

    [Test]
    public void SetPolyG4_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E7C0, 0x801D1000);
    }

    [Test]
    public void SetPolyGT4_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E7D4, 0x801D1000);
    }

    [Test]
    public void SetSprt_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E810, 0x801D1000);
    }

    [Test]
    public void SetBlockFill_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x8006E91C, 0x801D1000);
    }

    [Test]
    public void LoadClut_compara_com_MIPS()
    {
        PrepararGame();
        const uint dados = 0x801D2000;
        for (int i = 0; i < 256; i++)
            Mem.W16(dados + (uint)(i * 2), (ushort)(i * 3));
        CompararComOriginal(0x8006E240, dados, 320, 300);
    }

    [Test]
    public void LoadClut2_compara_com_MIPS()
    {
        PrepararGame();
        const uint dados = 0x801D2000;
        for (int i = 0; i < 16; i++)
            Mem.W16(dados + (uint)(i * 2), (ushort)(i * 5));
        CompararComOriginal(0x8006E2A8, dados, 320, 300);
    }

    [Test]
    public void SetGeomOffset_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x80072694, () => { }, 320, unchecked((uint)-240));
    }

    [Test]
    public void SetGeomScreen_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x800726B4, () => { }, 777);
    }

    [Test]
    public void RotTrans_compara_com_MIPS()
    {
        PrepararGame();
        const uint vetor = 0x801D2000;
        const uint resultado = 0x801D2100;
        const uint flag = 0x801D2200;
        Mem.W32(vetor, EmpacotarXY(120, -80));
        Mem.W32(vetor + 4, 450);

        CompararComOriginal(0x800726C4, () =>
        {
            Gte.EscreverControle(32, 0x1000);
            Gte.EscreverControle(34, 0x1000);
            Gte.EscreverControle(36, 0x1000);
        }, vetor, resultado, flag);
    }

    [Test]
    public void FUN_800724f0_compara_com_MIPS()
    {
        PrepararGame();
        CompararComOriginal(0x800724F0, () =>
        {
            Cpu.R[Cpu.T0] = 100;
            Cpu.R[Cpu.T1] = 200;
            Cpu.R[Cpu.T2] = 300;
        });
    }

    [Test]
    public void VectorNormalS_compara_com_MIPS()
    {
        PrepararGame();
        const uint vetor = 0x801D2000;
        const uint resultado = 0x801D2100;
        Mem.W32(vetor, 100);
        Mem.W32(vetor + 4, 200);
        Mem.W32(vetor + 8, 300);

        CompararComOriginal(0x80072480,
            () => Despacho.Desligar(0x800724F0), vetor, resultado);

        Cpu.Reiniciar();
        Gte.Reiniciar();
        PsyQ.VectorNormalS(vetor, resultado);
        Assert.That(new[] { Mem.U16(resultado), Mem.U16(resultado + 2), Mem.U16(resultado + 4) },
            Is.EqualTo(new ushort[] { 1097, 2194, 3291 }));
    }

    [Test]
    public void VectorNormalS_com_vetor_grande_e_negativo_compara_com_MIPS()
    {
        // Comprimento longe de 4096: o deslocamento final de FUN_800724f0 deixa de ser 8, e a entrada
        // negativa de 32 bits não pode ser cortada para 16 bits sem sinal (efeitos das fases finais).
        PrepararGame();
        const uint vetor = 0x801D2000;
        const uint resultado = 0x801D2100;
        Mem.W32(vetor, unchecked((uint)-3000));
        Mem.W32(vetor + 4, 5000);
        Mem.W32(vetor + 8, unchecked((uint)-7000));

        CompararComOriginal(0x80072480,
            () => Despacho.Desligar(0x800724F0), vetor, resultado);
        CompararComOriginal(0x80072480, () => { }, vetor, resultado);
    }

    [Test]
    public void VectorNormalS_com_componentes_negativos_compara_com_MIPS()
    {
        PrepararGame();
        const uint vetor = 0x801D2000;
        const uint resultado = 0x801D2100;
        Mem.W32(vetor, unchecked((uint)(short)-100));
        Mem.W32(vetor + 4, unchecked((uint)(short)-200));
        Mem.W32(vetor + 8, unchecked((uint)(short)-300));

        CompararComOriginal(0x80072480,
            () => Despacho.Desligar(0x800724F0), vetor, resultado);

        Cpu.Reiniciar();
        Gte.Reiniciar();
        PsyQ.VectorNormalS(vetor, resultado);
        Assert.That(new[] { Mem.U16(resultado), Mem.U16(resultado + 2), Mem.U16(resultado + 4) },
            Is.EqualTo(new ushort[]
            {
                unchecked((ushort)-1098),
                unchecked((ushort)-2195),
                unchecked((ushort)-3292)
            }));
    }

    private static IEnumerable<TestCaseData> CasosAcoes()
    {
        foreach (int acao in Enumerable.Range(0, 0xC7))
        foreach (int modelo in new[] { 0, 1, 2, 3 })
        foreach (int slot in new[] { 0, 1 })
            yield return new TestCaseData(acao, modelo, 50, -1, 0, slot, -1);
        foreach (int acao in new[] { 0xA, 0xB, 0xC, 0xD, 0xE, 0xF, 0x10, 0x11, 0x13, 0x14, 0x15, 0x4A, 0xA9 })
        foreach (int modelo in new[] { 0, 1, 2, 3 })
        foreach (int vida in new[] { -32768, 0, 1, 50 })
        foreach (int entrada in new[] { 0, 1, 4, 5 })
        foreach (int quadro in new[] { -1, 0 })
            yield return new TestCaseData(acao, modelo, vida, 4, entrada, 0, quadro);
    }

    [TestCaseSource(nameof(CasosAcoes))]
    public void Acoes_do_jogador_preservam_estado_MIPS(int acao, int modelo, int vidaAlvo, int vinculo, int entrada, int slot, int quadroAtual)
    {
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        byte[]? original = null;
        try
        {
            foreach (bool csharp in new[] { false, true })
            {
                PrepararGame();
                Mips.InterceptarCSharp = csharp;
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                for (uint i = 0; i < 8; i++)
                {
                    uint personagem = 0x800B4318 + i * 0xF4;
                    Mem.W16(personagem + 0x34, -1);
                    Mem.W8(personagem + 0x78, -1);
                    Mem.W8(personagem + 0x7A, -1);
                    Mem.W8(personagem + 0x7D, -1);
                    Mem.W8(personagem + 0x7E, -1);
                }
                for (uint i = 0; i < 64; i++) Mem.W32(0x8009A3C8 + i * 0x24, -1);
                Mem.W32(0x800940B0, slot + 1);
                Mem.W32(0x80093DD0, 1000);
                Mem.W32(0x80093D5C, 0);
                Mem.W32(0x80093E04, 0);
                Mem.W32(0x800941B8, 0);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093A10, 0);
                Mem.W32(0x80093A14, 0);
                Mem.W32(0x80094288, 0);
                Mem.W32(0x8009428C, 1);
                Mem.Preencher(0x80094100, 0, 12);
                Mem.W32(0x80093FF8 + (uint)slot * 4, 0);
                Mem.W8(0x80093D6E, -1);
                // O handler mínimo isola as transições, sem simular avanço da animação.
                Mem.W32(0x801D0000, 0x03E00008);
                Mem.W32(0x801D0004, 0);
                for (uint i = 0; i < 0x200; i++)
                {
                    Mem.W32(0x800BB9B0 + i * 4, 0x801D0000);
                    Mem.W32(0x801C1000 + i * 4, 0x801C2000);
                    Mem.W16(0x800B39A0 + i * 2, 2);
                }
                for (uint i = 0; i < 4; i++) Mem.W32(0x800B3BE8 + i * 4, 0x801C1000);
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                uint alvo = 0x800B4318 + 4 * 0xF4;
                Mem.W16(ator + 0x34, modelo);
                Mem.W16(ator + 0x42, 50);
                Mem.W16(ator + 0x48, 100);
                Mem.W32(ator, 0x801C2000);
                Mem.W32(ator + 4, quadroAtual);
                Mem.W32(ator + 0xC, acao);
                Mem.W16(ator + 0x38, 0x100);
                Mem.W16(ator + 0x3E, 0x2000);
                Mem.W8(ator + 0x7A, vinculo);
                Mem.W8(ator + 0x83, 0);
                Mem.W16(alvo + 0x34, 0);
                Mem.W16(alvo + 0x42, vidaAlvo);
                Mem.W8(alvo + 0x78, slot);
                Mem.W32(alvo + 0x80, 0x77665544);
                if (entrada != 0)
                {
                    if ((entrada & 1) != 0) Mem.W8(0x80094100 + (uint)slot * 6, 2);
                    if ((entrada & 4) != 0) Mem.W8(0x80094102 + (uint)slot * 6, 2);
                }
                Mem.W32(0x8009A3C8, 0x203);
                Mem.W32(0x8009A3D0, 0);
                if (acao is 0x9F or 0xA1 or 0xC5) Mem.W8(ator + 0x7E, 0);
                if (acao == 0xA3) Mem.W8(ator + 0x7D, 0);
                foreach (uint origem in new[] { 0x800BA228u, 0x800BA248u, 0x800BA294u, 0x800BA2DCu })
                {
                    Mem.W32(origem + (uint)slot * 0x1F8, 100 << 16);
                    Mem.W32(origem + (uint)slot * 0x1F8 + 4, -20 << 16);
                    Mem.W32(origem + (uint)slot * 0x1F8 + 8, 30 << 16);
                }
                uint sp = Cpu.R[Cpu.SP];
                if (csharp) FF1.Game.Jogo.FUN_80024008();
                else Mips.Chamar(0x80024008);
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
                if (acao == 0xA9 && modelo == 2 && vinculo == 4 && vidaAlvo > 0 && (entrada & 1) != 0 && quadroAtual == 0)
                    Assert.That(Mem.U32(alvo + 0x80), Is.EqualTo(0x77660044u + (uint)slot * 0x100));
                if (!csharp) original = Mem.Ram[..0x1E0000];
                else
                {
                    var diferencas = Enumerable.Range(0, 0x1E0000).Where(i => original![i] != Mem.Ram[i]).Take(12).Select(i => $"{0x80000000u + i:X8}: {original![i]:X2}/{Mem.Ram[i]:X2}").ToArray();
                    Assert.That(diferencas, Is.Empty, string.Join(", ", diferencas));
                }
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Obstaculo_usa_coordenadas_explicitas_e_retorna_short_com_sinal(
        [Values(false, true)] bool csharp,
        [Values(false, true)] bool dentro,
        [Values(-200, 100)] int x,
        [Values(-32768, 0, 32767)] int altura)
    {
        PrepararGame();
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        Mips.InterceptarCSharp = csharp;
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Despacho.ChamarOriginal = Mips.Chamar;
            const uint objeto = 0x8009EC70;
            Mem.Preencher(objeto, 0, 0x18);
            Mem.W16(objeto, (ushort)(x - 1));
            Mem.W16(objeto + 2, unchecked((ushort)-31));
            Mem.W16(objeto + 4, (ushort)(x + 1));
            Mem.W16(objeto + 6, unchecked((ushort)-29));
            Mem.W16(objeto + 0xC, 3);
            Mem.W16(objeto + 0x12, (ushort)altura);
            Mem.W32(0x8009479C, 1);
            Mem.W32(0x80093D04, uint.MaxValue);
            Cpu.R[Cpu.A0] = 0x12340000;
            Cpu.R[Cpu.A1] = 0x56780000;
            int entradaX = (dentro ? x : x + 1) << 16;
            int resultado = csharp
                ? FF1.Game.Jogo.FUN_80023fd0(entradaX, -30 << 16)
                : (int)Mips.Chamar(0x80023FD0, (uint)entradaX, unchecked((uint)(-30 << 16)));
            Assert.That(resultado, Is.EqualTo(dentro ? altura : 0));
            Assert.That(Mem.U32(0x80093D04), Is.EqualTo(dentro ? objeto : uint.MaxValue));
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Efeitos_de_disparo_preservam_seis_vetores_transformados(
        [Values(false, true)] bool csharp,
        [Values(0, 1)] int slot,
        [Values(0, 0x2000, 0x4000, 0x8000, 0xE000)] int flags,
        [Values(0, 2)] int bloqueio)
    {
        PrepararGame();
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        Mips.InterceptarCSharp = csharp;
        try
        {
            Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
            Despacho.ChamarOriginal = Mips.Chamar;
            Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
            Mem.W32(0x8009479C, 0);
            Mem.W32(0x80093550, 0);
            Mem.W8(0x80093D6E, 0xFF);
            Mem.W32(0x8008D494, 0x801C1000);
            uint matriz = 0x800BA254 + (uint)slot * 0x1F8;
            foreach (uint endereco in new[] { 0x801C1000u, matriz })
            {
                Mem.Preencher(endereco, 0, 32);
                Mem.W16(endereco, 0x1000);
                Mem.W16(endereco + 8, 0x1000);
                Mem.W16(endereco + 16, 0x1000);
            }
            Mem.W32(matriz + 20, 1 << 16);
            Mem.W32(matriz + 24, 2 << 16);
            Mem.W32(matriz + 28, 3 << 16);
            Mem.W32(0x8008D490, 0);
            Mem.W32(0x8008D4A4, 11 << 16);
            Mem.W32(0x8008D4A8, 12 << 16);
            Mem.W32(0x8008D4AC, 13 << 16);
            int[] vetores = { 100, -20, 30, 0, 4, 5, -6, 0, -40, 50, -60, 0, 7, -8, 9, 0, 11, 12, 13, 0, -14, 15, -16, 0 };
            for (int i = 0; i < vetores.Length; i++)
                Mem.W32(0x800923B4 + (uint)i * 4, (uint)(vetores[i] << 16));
            Mem.W32(0x800B4334 + (uint)slot * 0xF4, (uint)flags);
            Mem.W32(0x800B4400 + (uint)slot * 0xF4, (uint)bloqueio);
            for (uint i = 0; i < 4; i++) Mem.W32(0x8009D1F4 + i * 0x24, uint.MaxValue);
            Mem.Preencher(Cpu.R[Cpu.SP] - 0x200, 0xA5, 0x200);

            if (csharp) Despacho.Chamar(0x8004E7E8, (uint)slot);
            else Mips.Chamar(0x8004E7E8, (uint)slot);

            uint efeito = 0x8009D1F4;
            int[] tipos = { 0x6C, 0x6A, 0x6B };
            int[] translacao = { 12, 14, 16 };
            for (int par = 0; par < 3; par++)
            {
                if (bloqueio != 0 || (flags & (0x2000 << par)) == 0) continue;
                Assert.That(Mem.U32(efeito), Is.EqualTo(0x36Eu));
                Assert.That(Mem.U16(efeito + 0x16), Is.EqualTo(tipos[par]));
                for (int eixo = 0; eixo < 3; eixo++)
                {
                    Assert.That(Mem.S32(efeito + 4 + (uint)eixo * 4), Is.EqualTo((vetores[par * 8 + 4 + eixo] + translacao[eixo]) << 16));
                    Assert.That(Mem.S16(efeito + 0x10 + (uint)eixo * 2), Is.EqualTo(vetores[par * 8 + eixo] - vetores[par * 8 + 4 + eixo]));
                }
                Assert.That(Mem.U32(efeito + 0x18), Is.EqualTo(0x1000080u));
                Assert.That(Mem.U32(efeito + 0x1C), Is.EqualTo(0xC0C0C0u));
                efeito += 0x24;
            }
            Assert.That(Mem.U32(efeito), Is.EqualTo(uint.MaxValue));
            Assert.That(Mem.U32(0x800B43C4 + (uint)slot * 0xF4), Is.Zero);
            Assert.That(Mem.U32(0x8008D494), Is.EqualTo(0x801C1000u));
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    [Test, Combinatorial]
    public void Agarro_do_inimigo_preserva_estado_MIPS(
        [Values(0x8004CB88u, 0x8004CD5Cu, 0x8004CE48u)] uint endereco,
        [Values(2, 3)] int slot,
        [Values(-1, 1, 4)] int vinculo,
        [Values(-3000, -1216, 0)] int x,
        [Values(0, 0x400, 0x7FF)] int angulo,
        [Values(-1, 0)] int quadro,
        [Values(0, 4)] int pesoAcao)
    {
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        byte[]? original = null;
        try
        {
            foreach (bool csharp in new[] { false, true })
            {
                PrepararGame();
                Mips.InterceptarCSharp = csharp;
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                for (uint i = 0; i < 8; i++)
                {
                    uint personagem = 0x800B4318 + i * 0xF4;
                    Mem.W16(personagem + 0x34, 0);
                    Mem.W16(personagem + 0x42, 50);
                    Mem.W8(personagem + 0x78, -1);
                    Mem.W8(personagem + 0x7A, -1);
                    Mem.W8(personagem + 0x7D, -1);
                    Mem.W8(personagem + 0x7E, -1);
                    Mem.W32(personagem + 0x80, 0x77665544);
                    Mem.W32(personagem + 0xA8, 1);
                    Mem.W32(personagem + 0xC8, 0x45);
                    Mem.W32(personagem + 0xB4, 0x801C0000);
                }
                Mem.W32(0x800940B0, 2);
                Mem.W32(0x80093DD0, 1000);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093A10, 0);
                Mem.W32(0x80093A14, 0);
                Mem.W8(0x80093D6E, -1);
                Mem.W32(0x80092380, 3);
                // As tabelas de IA são carregadas por 8004C1CC, não pelo GAME.EXE.
                Mem.W32(0x80084F84, 1);
                Mem.W32(0x80084F88, 0x801C0010);
                Mem.W32(0x80084F8C, 0x801C0020);
                Mem.W32(0x801C0010, 1);
                Mem.W32(0x801C0020, pesoAcao);
                Mem.W32(0x801C0024, 0x45);
                Mem.W32(0x801C0028, 50);
                for (uint i = 0; i < 0x200; i++)
                {
                    Mem.W32(0x801C1000 + i * 4, 0x801C2000);
                    Mem.W16(0x800B39A0 + i * 2, 2);
                }
                Mem.W32(0x800B3BE8, 0x801C1000);
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                Mem.W32(ator + 4, quadro);
                Mem.W32(ator + 0xC, 0x45);
                Mem.W32(ator + 0x28, x << 16);
                Mem.W32(ator + 0x30, 0x1B0 << 16);
                Mem.W16(ator + 0x38, angulo);
                Mem.W16(ator + 0x5A, -31);
                Mem.W16(ator + 0x5C, 47);
                Mem.W8(ator + 0x7A, vinculo);
                Cpu.R[Cpu.A0] = 0x12340000;
                uint sp = Cpu.R[Cpu.SP];
                if (csharp)
                {
                    switch (endereco)
                    {
                        case 0x8004CB88: FF1.Game.Jogo.FUN_8004cb88(slot); break;
                        case 0x8004CD5C: FF1.Game.Jogo.FUN_8004cd5c(slot); break;
                        case 0x8004CE48: FF1.Game.Jogo.FUN_8004ce48(slot); break;
                    }
                }
                else Mips.Chamar(endereco, (uint)slot);
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
                if (vinculo >= 0)
                    Assert.That(Mem.U32(0x800B4398 + (uint)vinculo * 0xF4) & 0xFFFF00FFu, Is.EqualTo(0x77660044u));
                if (!csharp) original = Mem.Ram[..0x1E0000];
                else
                {
                    var diferencas = Enumerable.Range(0, 0x1E0000).Where(i => original![i] != Mem.Ram[i]).Take(12).Select(i => $"{0x80000000u + i:X8}: {original![i]:X2}/{Mem.Ram[i]:X2}").ToArray();
                    Assert.That(diferencas, Is.Empty, string.Join(", ", diferencas));
                }
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    private static IEnumerable<TestCaseData> CasosEstadosInimigos()
    {
        uint[] tabelas = { 0x800849A4, 0x80082E8C, 0x80083794, 0x80082A08, 0x80084520, 0x801C1000 };
        foreach (uint endereco in new[] { 0x80054598u, 0x800547B8u, 0x80054840u, 0x80054900u, 0x80054988u, 0x80054A40u })
        foreach (int slot in new[] { 2, 3 })
        foreach (int vinculo in new[] { -1, 4 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (uint tabela in tabelas)
        foreach (uint semente in new[] { 0u, 1u, 3u, 4u })
            yield return new TestCaseData(endereco, slot, vinculo, quadro, tabela, semente, 0x1C, 0);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (uint tabela in tabelas)
        foreach (int acao in new[] { 0x33, 0x35 })
        foreach (int flags in new[] { 0x1000, 0x2000, 0x3000 })
            yield return new TestCaseData(0x80054A40u, slot, -1, quadro, tabela, 0u, acao, flags);
    }

    [TestCaseSource(nameof(CasosEstadosInimigos))]
    public void Estados_do_inimigo_preservam_modelo_sorteio_e_flags_MIPS(uint endereco, int slot, int vinculo, int quadro, uint tabela, uint semente, int acao, int flags)
    {
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        byte[]? original = null;
        try
        {
            foreach (bool csharp in new[] { false, true })
            {
                PrepararGame();
                Mips.InterceptarCSharp = csharp;
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                for (uint i = 0; i < 8; i++)
                {
                    uint personagem = 0x800B4318 + i * 0xF4;
                    Mem.W16(personagem + 0x34, 0);
                    Mem.W16(personagem + 0x42, 50);
                    Mem.W8(personagem + 0x78, -1);
                    Mem.W8(personagem + 0x7A, -1);
                    Mem.W8(personagem + 0x7D, -1);
                    Mem.W8(personagem + 0x7E, -1);
                    Mem.W32(personagem + 0x80, 0x77665544);
                    Mem.W32(personagem + 0xA8, 1);
                    Mem.W32(personagem + 0xC8, 0x45);
                    Mem.W32(personagem + 0xB4, 0x801C0000);
                }
                Mem.W32(0x800940B0, 2);
                Mem.W32(0x80093DD0, 1000);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093A10, 0);
                Mem.W32(0x80093A14, 0);
                Mem.W8(0x80093D6E, -1);
                Mem.W32(0x80094E88, semente);
                Mem.W32(0x80084F84, 1);
                Mem.W32(0x80084F88, 0x801C0010);
                Mem.W32(0x80084F8C, 0x801C0020);
                Mem.W32(0x801C0010, 1);
                Mem.W32(0x801C0020, 0);
                Mem.W32(0x801C0024, 0x45);
                Mem.W32(0x801C0028, 50);
                // Mantém a identidade da tabela usada nos testes de modelo, com animações sintéticas.
                for (uint i = 0; i < 0x100; i++)
                {
                    Mem.W32(tabela + i * 4, 0x801C2000);
                    Mem.W16(0x800B39A0 + i * 2, 2);
                }
                Mem.W32(0x800B3BE8, tabela);
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                Mem.W32(ator + 4, quadro);
                Mem.W32(ator + 0xC, acao);
                Mem.W32(ator + 0x1C, flags);
                Mem.W32(ator + 0x28, -1216 << 16);
                Mem.W32(ator + 0x30, 0x1B0 << 16);
                Mem.W16(ator + 0x38, 0x200);
                Mem.W8(ator + 0x7A, vinculo);
                Mem.W32(ator + 0x9C, 0xAABBCC11);
                Cpu.R[Cpu.A0] = 0x12340000;
                uint sp = Cpu.R[Cpu.SP];
                if (csharp)
                {
                    switch (endereco)
                    {
                        case 0x80054598: FF1.Game.Jogo.FUN_80054598(slot); break;
                        case 0x800547B8: FF1.Game.Jogo.FUN_800547b8(slot); break;
                        case 0x80054840: FF1.Game.Jogo.FUN_80054840(slot); break;
                        case 0x80054900: FF1.Game.Jogo.FUN_80054900(slot); break;
                        case 0x80054988: FF1.Game.Jogo.FUN_80054988(slot); break;
                        case 0x80054A40: FF1.Game.Jogo.FUN_80054a40(slot); break;
                    }
                }
                else Mips.Chamar(endereco, (uint)slot);
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
                if (vinculo >= 0)
                    Assert.That(Mem.U32(0x800B4398 + (uint)vinculo * 0xF4) & 0xFFFF00FFu, Is.EqualTo(0x77660044u));
                if (endereco == 0x80054A40)
                    Assert.That(Mem.U32(ator + 0x9C), Is.EqualTo(acao is 0x33 or 0x35 && flags == 0x3000 ? 0xAABBCC19u : 0xAABBCC11u));
                if (!csharp) original = Mem.Ram[..0x1E0000];
                else
                {
                    var diferencas = Enumerable.Range(0, 0x1E0000).Where(i => original![i] != Mem.Ram[i]).Take(12).Select(i => $"{0x80000000u + i:X8}: {original![i]:X2}/{Mem.Ram[i]:X2}").ToArray();
                    Assert.That(diferencas, Is.Empty, string.Join(", ", diferencas));
                }
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    private static IEnumerable<TestCaseData> CasosTransicoesN12()
    {
        foreach (uint endereco in new[] { 0x8004D288u, 0x8004EC48u, 0x8004EC94u, 0x8004EF18u, 0x8004EF6Cu, 0x8004F000u, 0x8004F038u, 0x80053278u })
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int flags in new[] { 0, 0x4000 })
        foreach (int jogadores in new[] { 0, 2 })
            yield return new TestCaseData(endereco, slot, quadro, 0x45, flags, 0, 0, 0, 1000, jogadores);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int acao in new[] { 0xFE, 0xFF, 0x100, 0x101, 0x102, 0x103, 0x10A, 0x45 })
        foreach (int velocidade in new[] { -366, -365, 0, 293, 294 })
        foreach (int prazo in new[] { 999, 1000, 1001 })
        foreach (int categoria in new[] { 1, 4 })
            yield return new TestCaseData(0x8004D2D4u, slot, quadro, acao, 0, 0, categoria, velocidade, prazo, 2);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
            yield return new TestCaseData(0x8004D2D4u, slot, quadro, 0xFF, 0, 0, 0, 0, 1000, 0);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int flags in new[] { 0, 0x1000, 0x1800, 0x2000, 0x4000, 0x8000, 0xE000, 0xF000, 0xF800 })
        foreach (int bloqueio in new[] { 0, 2 })
            yield return new TestCaseData(0x8004D914u, slot, quadro, 0x45, flags, bloqueio, 0, 0, 1000, 0);
    }

    [TestCaseSource(nameof(CasosTransicoesN12))]
    public void Transicoes_N12_preservam_argumentos_limites_e_vetores_MIPS(uint endereco, int slot, int quadro, int acao, int flags, int bloqueio, int categoria, int velocidade, int prazo, int jogadores)
    {
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        byte[]? original = null;
        try
        {
            foreach (bool csharp in new[] { false, true })
            {
                PrepararGame();
                Mips.InterceptarCSharp = csharp;
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                for (uint i = 0; i < 8; i++)
                {
                    uint personagem = 0x800B4318 + i * 0xF4;
                    Mem.W16(personagem + 0x34, 0);
                    Mem.W16(personagem + 0x42, 50);
                    Mem.W8(personagem + 0x78, -1);
                    Mem.W8(personagem + 0x7A, -1);
                    Mem.W8(personagem + 0x7D, -1);
                    Mem.W8(personagem + 0x7E, -1);
                    Mem.W32(personagem + 0xC8, 0x45);
                    Mem.W32(personagem + 0xB4, 0x801C0000);
                }
                Mem.W32(0x800940B0, jogadores);
                Mem.W32(0x80093DD0, 1000);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093A10, 0);
                Mem.W32(0x80093A14, 0);
                Mem.W8(0x80093D6E, -1);
                Mem.W32(0x80094E88, 3);
                Mem.W32(0x80084F84, 1);
                Mem.W32(0x80084F88, 0x801C0010);
                Mem.W32(0x80084F8C, 0x801C0020);
                Mem.W32(0x801C0010, 1);
                Mem.W32(0x801C0020, 0);
                Mem.W32(0x801C0024, 0x45);
                Mem.W32(0x801C0028, 50);
                for (uint i = 0; i < 0x200; i++)
                {
                    Mem.W32(0x801C1000 + i * 4, 0x801C2000);
                    Mem.W16(0x800B39A0 + i * 2, 2);
                }
                Mem.W32(0x800B3BE8, 0x801C1000);
                Mem.W32(0x800B4340, 384 << 16);
                Mem.W32(0x8009A3C8, 0x203);
                Mem.W32(0x8009A3CC, 384 << 16);
                Mem.W32(0x8009A3D4, 0);
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                Mem.W32(ator + 4, quadro);
                Mem.W32(ator + 0xC, acao);
                Mem.W32(ator + 0x1C, flags);
                Mem.W32(ator + 0xA4, categoria);
                Mem.W32(ator + 0xA8, 0);
                Mem.W32(ator + 0xDC, velocidade);
                Mem.W32(ator + 0xE0, prazo);
                Mem.W32(ator + 0xE8, bloqueio);
                Mem.W32(0x8008D494, 0x801C3000);
                uint matriz = 0x800BA254 + (uint)slot * 0x1F8;
                foreach (uint baseMatriz in new[] { 0x801C3000u, matriz })
                {
                    Mem.Preencher(baseMatriz, 0, 32);
                    Mem.W16(baseMatriz, 0x1000);
                    Mem.W16(baseMatriz + 8, 0x1000);
                    Mem.W16(baseMatriz + 16, 0x1000);
                }
                Mem.W32(matriz + 20, 1 << 16);
                Mem.W32(matriz + 24, 2 << 16);
                Mem.W32(matriz + 28, 3 << 16);
                Mem.W32(0x8008D490, 0);
                Mem.W32(0x8008D4A4, 11 << 16);
                Mem.W32(0x8008D4A8, 12 << 16);
                Mem.W32(0x8008D4AC, 13 << 16);
                Mem.W32(0x80092384, 100 << 16);
                Mem.W32(0x80092388, -20 << 16);
                Mem.W32(0x8009238C, 30 << 16);
                for (uint i = 0; i < 8; i++) Mem.W32(0x8009D1F4 + i * 0x24, uint.MaxValue);
                Mem.Preencher(Cpu.R[Cpu.SP] - 0x400, 0xA5, 0x400);
                Cpu.R[Cpu.A0] = 0x12340000;
                uint sp = Cpu.R[Cpu.SP];
                if (csharp)
                {
                    switch (endereco)
                    {
                        case 0x8004D288: FF1.Game.Jogo.FUN_8004d288(slot); break;
                        case 0x8004D2D4: FF1.Game.Jogo.FUN_8004d2d4(slot); break;
                        case 0x8004D914: FF1.Game.Jogo.FUN_8004d914(slot); break;
                        case 0x8004EC48: FF1.Game.Jogo.FUN_8004ec48(slot); break;
                        case 0x8004EC94: FF1.Game.Jogo.FUN_8004ec94(slot); break;
                        case 0x8004EF18: FF1.Game.Jogo.FUN_8004ef18(slot); break;
                        case 0x8004EF6C: FF1.Game.Jogo.FUN_8004ef6c(slot); break;
                        case 0x8004F000: FF1.Game.Jogo.FUN_8004f000(slot); break;
                        case 0x8004F038: FF1.Game.Jogo.FUN_8004f038(slot); break;
                        case 0x80053278: FF1.Game.Jogo.FUN_80053278(slot); break;
                    }
                }
                else Mips.Chamar(endereco, (uint)slot);
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
                if (endereco == 0x8004D2D4 && categoria != 0)
                    Assert.That(Mem.S32(ator + 0xDC), Is.EqualTo(velocidade + (-velocidade >> 3)));
                if (endereco == 0x8004D914)
                    Assert.That(Mem.U32(0x8008D494), Is.EqualTo(0x801C3000u));
                if (!csharp) original = Mem.Ram[..0x1E0000];
                else
                {
                    var diferencas = Enumerable.Range(0, 0x1E0000).Where(i => original![i] != Mem.Ram[i]).Take(12).Select(i => $"{0x80000000u + i:X8}: {original![i]:X2}/{Mem.Ram[i]:X2}").ToArray();
                    Assert.That(diferencas, Is.Empty, string.Join(", ", diferencas));
                }
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    private static IEnumerable<TestCaseData> CasosRecuperacaoN12()
    {
        foreach (uint endereco in new[] { 0x80053298u, 0x80053CA0u, 0x80053DD0u, 0x80054474u })
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int acao in new[] { 0x45, 0x96 })
            yield return new TestCaseData(endereco, slot, quadro, acao, 0x801C1000u, 50, 0, -1, 1000, -1, 0u, 0, -1);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int arma in new[] { -1, 0, 498, 499, 500, 503, 504, -2 })
        foreach (uint semente in new[] { 0u, 1u, 3u, 4u })
            yield return new TestCaseData(0x80053A70u, slot, quadro, 0x45, 0x801C1000u, 50, 0, -1, 1000, arma, semente, 0, -1);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int vinculo in new[] { -1, 4 })
        foreach (int hp in new[] { -1, 0, 1, 50 })
        foreach (int contador in new[] { -1, 32, 33, 34 })
            yield return new TestCaseData(0x80053E1Cu, slot, quadro, 0x45, 0x801C1000u, hp, contador, vinculo, 1000, -1, 0u, 0, -1);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (uint tabela in new[] { 0x80082A08u, 0x80082E8Cu, 0x80083794u, 0x800849A4u, 0x801C1000u })
        foreach (int acao in new[] { 0xB5, 0xB7, 0x8E, 0x8C, 0x9A, 0xB6, 0xF1, 0xB8, 0x8D, 0xBC, 0x94, 0xBD, 0x119, 0x45 })
            yield return new TestCaseData(0x80053FC4u, slot, quadro, acao, tabela, 50, 0, 4, 1000, -1, 0u, 0, -1);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int vinculo in new[] { -1, 4 })
        foreach (int hp in new[] { -1, 0, 1, 50, 100 })
        foreach (int prazo in new[] { 999, 1000, 1001 })
            yield return new TestCaseData(0x80053FC4u, slot, quadro, 0xB5, 0x801C1000u, hp, 0, vinculo, prazo, -1, 0u, 0, -1);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int categoria in new[] { 0, 1, 4 })
        foreach (int alvo in new[] { -1, 4 })
        foreach (int angulo in new[] { 0, 0x3FF, 0x7FF })
            yield return new TestCaseData(0x800544E4u, slot, quadro, 0x45, 0x801C1000u, 50, angulo, -1, 1000, -1, 0u, categoria, alvo);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int acao in new[] { 0x39, 0x3A, 0x3B, 0x3C, 0x3D, 0x3E, 0x3F, 0x40, 0x45 })
            yield return new TestCaseData(0x80055100u, slot, quadro, acao, 0x801C1000u, 50, 0, -1, 1000, -1, 0u, 0, -1);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int acao in new[] { 0xD0, 0xD1, 0xD2, 0x45 })
        foreach (int categoria in new[] { 0, 1, 4 })
        foreach (int alvo in new[] { -1, 4 })
        foreach (int acaoAlvo in new[] { 0x43, 0x44 })
            yield return new TestCaseData(0x800551F0u, slot, quadro, acao, 0x801C1000u, 50, acaoAlvo, -1, 1000, -1, 0u, categoria, alvo);
    }

    [TestCaseSource(nameof(CasosRecuperacaoN12))]
    public void Recuperacao_N12_preserva_armas_vida_prazos_e_modelos_MIPS(uint endereco, int slot, int quadro, int acao, uint tabela, int hp, int contador, int vinculo, int prazo, int arma, uint semente, int categoria, int alvo)
    {
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        byte[]? original = null;
        try
        {
            foreach (bool csharp in new[] { false, true })
            {
                PrepararGame();
                Mips.InterceptarCSharp = csharp;
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                for (uint i = 0; i < 8; i++)
                {
                    uint personagem = 0x800B4318 + i * 0xF4;
                    Mem.W16(personagem + 0x34, 0);
                    Mem.W16(personagem + 0x42, 50);
                    Mem.W16(personagem + 0x48, 100);
                    Mem.W8(personagem + 0x78, -1);
                    Mem.W8(personagem + 0x7A, -1);
                    Mem.W8(personagem + 0x7D, -1);
                    Mem.W8(personagem + 0x7E, -1);
                    Mem.W32(personagem + 0xC8, 0x45);
                    Mem.W32(personagem + 0xB4, 0x801C0000);
                    Mem.W32(personagem + 0xB8, 1);
                }
                Mem.W8(0x801C000A, 37);
                Mem.W32(0x800940B0, 0);
                Mem.W32(0x80093DD0, 1000);
                Mem.W32(0x80093D24, 10);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093A10, 0);
                Mem.W32(0x80093A14, 0);
                Mem.W8(0x80093D6E, -1);
                Mem.W32(0x80094E88, semente);
                Mem.W32(0x80084F84, 1);
                Mem.W32(0x80084F88, 0x801C0010);
                Mem.W32(0x80084F8C, 0x801C0020);
                Mem.W32(0x801C0010, 1);
                Mem.W32(0x801C0020, 0);
                Mem.W32(0x801C0024, 0x45);
                Mem.W32(0x801C0028, 50);
                for (uint i = 0; i < 0x100; i++)
                {
                    Mem.W32(tabela + i * 4, 0x801C2000);
                    Mem.W16(0x800B39A0 + i * 2, 2);
                }
                Mem.W32(0x800B3BE8, tabela);
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                Mem.W32(ator + 4, quadro);
                Mem.W32(ator + 0xC, acao);
                Mem.W32(ator + 0x28, -300 << 16);
                Mem.W32(ator + 0x2C, -90 << 16);
                Mem.W32(ator + 0x30, 200 << 16);
                Mem.W16(ator + 0x38, endereco == 0x800544E4 ? contador : 0x123);
                Mem.W16(ator + 0x42, hp);
                Mem.W16(ator + 0x4A, contador);
                Mem.W8(ator + 0x7A, vinculo);
                Mem.W32(ator + 0xA4, categoria);
                Mem.W32(ator + 0xA8, alvo);
                Mem.W32(ator + 0xB0, prazo);
                if (vinculo >= 0) Mem.W8(0x800B4390 + (uint)vinculo * 0xF4, slot);
                if (alvo >= 0)
                {
                    uint outro = 0x800B4318 + (uint)alvo * 0xF4;
                    Mem.W32(outro + 0xC, contador);
                    Mem.W32(outro + 0x28, 500 << 16);
                    Mem.W32(outro + 0x30, -700 << 16);
                }
                if (arma != -1)
                {
                    Mem.W8(ator + 0x7E, 3);
                    Mem.W32(0x8009A3C8 + 3 * 0x24, arma == -2 ? uint.MaxValue : (uint)arma);
                }
                Cpu.R[Cpu.A0] = 0x12340000;
                uint sp = Cpu.R[Cpu.SP];
                if (csharp)
                {
                    switch (endereco)
                    {
                        case 0x80053298: FF1.Game.Jogo.FUN_80053298(slot); break;
                        case 0x80053A70: FF1.Game.Jogo.FUN_80053a70(slot); break;
                        case 0x80053CA0: FF1.Game.Jogo.FUN_80053ca0(slot); break;
                        case 0x80053DD0: FF1.Game.Jogo.FUN_80053dd0(slot); break;
                        case 0x80053E1C: FF1.Game.Jogo.FUN_80053e1c(slot); break;
                        case 0x80053FC4: FF1.Game.Jogo.FUN_80053fc4(slot); break;
                        case 0x80054474: FF1.Game.Jogo.FUN_80054474(slot); break;
                        case 0x800544E4: FF1.Game.Jogo.FUN_800544e4(slot); break;
                        case 0x80055100: FF1.Game.Jogo.FUN_80055100(slot); break;
                        case 0x800551F0: FF1.Game.Jogo.FUN_800551f0(slot); break;
                    }
                }
                else Mips.Chamar(endereco, (uint)slot);
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
                if (endereco is 0x80053E1C or 0x80053FC4)
                {
                    Assert.That(Mem.S8(ator + 0x7A), Is.EqualTo(-1));
                    if (vinculo >= 0) Assert.That(Mem.S8(0x800B4390 + (uint)vinculo * 0xF4), Is.EqualTo(-1));
                    Assert.That(Mem.S32(0x80093D24), Is.EqualTo(endereco == 0x80053FC4 || quadro == -1 && hp < 1 ? 11 : 10));
                }
                if (endereco == 0x80053FC4 && quadro == -1 && hp > 0 && prazo < 1000)
                    Assert.That(Mem.S32(ator + 0xB0), Is.EqualTo(1001 + 37 * (100 - hp) / 100));
                if (!csharp) original = Mem.Ram[..0x1E0000];
                else
                {
                    var diferencas = Enumerable.Range(0, 0x1E0000).Where(i => original![i] != Mem.Ram[i]).Take(12).Select(i => $"{0x80000000u + i:X8}: {original![i]:X2}/{Mem.Ram[i]:X2}").ToArray();
                    Assert.That(diferencas, Is.Empty, string.Join(", ", diferencas));
                }
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    private static IEnumerable<TestCaseData> CasosRegeneracaoN12()
    {
        foreach (uint endereco in new[] { 0x800553A4u, 0x80055528u, 0x80055918u })
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
            yield return new TestCaseData(endereco, slot, quadro, 0x45, 50, 100, 0, 1000);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int contador in new[] { -32768, -5, -4, -1, 0, 1, 3, 4, 32767 })
            yield return new TestCaseData(0x80055574u, slot, quadro, 0x45, 50, 100, contador, 1000);
        foreach (int slot in new[] { 2, 3 })
        foreach (int quadro in new[] { -1, 0 })
        foreach (int acao in new[] { 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0xEE, 0xEF, 0xF0 })
        foreach (var vida in new[] { (-1, 100), (1, 100), (68, 100), (69, 100), (100, 100), (32767, 32767) })
        foreach (int prazo in new[] { 999, 1000, 1001 })
            yield return new TestCaseData(0x80055770u, slot, quadro, acao, vida.Item1, vida.Item2, 0, prazo);
    }

    [TestCaseSource(nameof(CasosRegeneracaoN12))]
    public void Regeneracao_N12_preserva_divisao_signed_truncamento_e_prazo_MIPS(uint endereco, int slot, int quadro, int acao, int hp, int hpMax, int contador, int prazo)
    {
        var chamarOriginal = Despacho.ChamarOriginal;
        bool interceptar = Mips.InterceptarCSharp;
        byte[]? original = null;
        try
        {
            foreach (bool csharp in new[] { false, true })
            {
                PrepararGame();
                Mips.InterceptarCSharp = csharp;
                Despacho.Registrar(typeof(FF1.Game.Jogo).Assembly);
                Despacho.ChamarOriginal = Mips.Chamar;
                Mem.Preencher(0x800B4318, 0, 8 * 0xF4);
                for (uint i = 0; i < 8; i++)
                {
                    uint personagem = 0x800B4318 + i * 0xF4;
                    Mem.W16(personagem + 0x34, 0);
                    Mem.W16(personagem + 0x42, 50);
                    Mem.W8(personagem + 0x78, -1);
                    Mem.W8(personagem + 0x7A, -1);
                    Mem.W8(personagem + 0x7D, -1);
                    Mem.W8(personagem + 0x7E, -1);
                    Mem.W32(personagem + 0xC8, 0x45);
                    Mem.W32(personagem + 0xB4, 0x801C0000);
                    Mem.W32(personagem + 0xB8, 1);
                }
                Mem.W8(0x801C000A, 37);
                Mem.W32(0x800940B0, 0);
                Mem.W32(0x80093DD0, 1000);
                Mem.W32(0x8009479C, 0);
                Mem.W32(0x80093550, 0);
                Mem.W32(0x80093A10, 0);
                Mem.W32(0x80093A14, 0);
                Mem.W8(0x80093D6E, -1);
                Mem.W32(0x80094E88, 3);
                Mem.W32(0x80084F84, 1);
                Mem.W32(0x80084F88, 0x801C0010);
                Mem.W32(0x80084F8C, 0x801C0020);
                Mem.W32(0x801C0010, 1);
                Mem.W32(0x801C0020, 0);
                Mem.W32(0x801C0024, 0x45);
                Mem.W32(0x801C0028, 50);
                for (uint i = 0; i < 0x100; i++)
                {
                    Mem.W32(0x801C1000 + i * 4, 0x801C2000);
                    Mem.W16(0x800B39A0 + i * 2, 2);
                }
                Mem.W32(0x800B3BE8, 0x801C1000);
                uint ator = 0x800B4318 + (uint)slot * 0xF4;
                Mem.W32(ator + 4, quadro);
                Mem.W32(ator + 0xC, acao);
                Mem.W16(ator + 0x42, hp);
                Mem.W16(ator + 0x48, hpMax);
                Mem.W16(ator + 0x4A, contador);
                Mem.W32(ator + 0xA8, 4);
                Mem.W32(ator + 0xB0, prazo);
                Cpu.R[Cpu.A0] = 0x12340000;
                uint sp = Cpu.R[Cpu.SP];
                if (csharp)
                {
                    switch (endereco)
                    {
                        case 0x800553A4: FF1.Game.Jogo.FUN_800553a4(slot); break;
                        case 0x80055528: FF1.Game.Jogo.FUN_80055528(slot); break;
                        case 0x80055574: FF1.Game.Jogo.FUN_80055574(slot); break;
                        case 0x80055770: FF1.Game.Jogo.FUN_80055770(slot); break;
                        case 0x80055918: FF1.Game.Jogo.FUN_80055918(slot); break;
                    }
                }
                else Mips.Chamar(endereco, (uint)slot);
                Assert.That(Cpu.R[Cpu.SP], Is.EqualTo(sp));
                if (endereco == 0x80055574)
                    Assert.That(Mem.S32(ator + 0xB0), Is.EqualTo(quadro == -1 ? 1000 + (contador >> 2) : prazo));
                if (endereco == 0x80055770 && quadro == -1)
                {
                    if (acao is 0xEA or 0xEB)
                    {
                        Assert.That(Mem.S32(ator + 0xB0), Is.EqualTo(1001 + 37 * (hpMax - hp) / hpMax));
                        Assert.That(Mem.S32(ator + 0xA8), Is.EqualTo(-1));
                    }
                    if (acao == 0xEE && prazo <= 1000)
                        Assert.That(Mem.S16(ator + 0x42), Is.EqualTo(Math.Min((short)(hp + 32), hpMax)));
                }
                if (!csharp) original = Mem.Ram[..0x1E0000];
                else
                {
                    var diferencas = Enumerable.Range(0, 0x1E0000).Where(i => original![i] != Mem.Ram[i]).Take(12).Select(i => $"{0x80000000u + i:X8}: {original![i]:X2}/{Mem.Ram[i]:X2}").ToArray();
                    Assert.That(diferencas, Is.Empty, string.Join(", ", diferencas));
                }
            }
        }
        finally
        {
            Mips.InterceptarCSharp = interceptar;
            Despacho.ChamarOriginal = chamarOriginal;
            Despacho.Limpar();
            Gte.Reiniciar();
        }
    }

    private static void PrepararGame()
    {
        Mem.Zerar();
        Cpu.Reiniciar();
        Gte.Reiniciar();
        Despacho.Limpar();
        CarregadorExe.Carregar(CarregadorExeTests.CaminhoGameExe());
    }

    private static void CompararComOriginal(uint endereco, params uint[] argumentos)
    {
        CompararComOriginal(endereco, null, argumentos);
    }

    private static void CompararComOriginal(uint endereco, Action? prepararEstado, params uint[] argumentos)
    {
        const uint chamador = 0x801D0000;
        Programa(chamador,
            Jal(endereco),
            0,
            0x02000008,
            0);
        byte[] ramInicial = (byte[])Mem.Ram.Clone();
        byte[] scratchInicial = (byte[])Mem.Scratch.Clone();
        ushort[] vramInicial = (ushort[])Gpu.Vram.Clone();

        Despacho.Limpar();
        Despacho.Registrar(typeof(PsyQ).Assembly);
        try
        {
            Despacho.Desligar(endereco);
            Cpu.Reiniciar();
            Gte.Reiniciar();
            prepararEstado?.Invoke();
            Cpu.R[16] = Mips.Sentinela;
            uint resultadoOriginal = Mips.Chamar(chamador, argumentos);
            byte[] ramOriginal = (byte[])Mem.Ram.Clone();
            byte[] scratchOriginal = (byte[])Mem.Scratch.Clone();
            ushort[] vramOriginal = (ushort[])Gpu.Vram.Clone();
            uint[] estadoGteOriginal = CapturarEstadoGte();

            Array.Copy(ramInicial, Mem.Ram, Mem.Ram.Length);
            Array.Copy(scratchInicial, Mem.Scratch, Mem.Scratch.Length);
            Array.Copy(vramInicial, Gpu.Vram, Gpu.Vram.Length);
            Cpu.Reiniciar();
            Gte.Reiniciar();
            prepararEstado?.Invoke();
            Cpu.R[16] = Mips.Sentinela;
            Despacho.Ligar(endereco);
            uint resultadoCSharp = Mips.Chamar(chamador, argumentos);
            uint[] estadoGteCSharp = CapturarEstadoGte();

            MethodInfo metodo = typeof(PsyQ).GetMethods()
                .Single(m => m.GetCustomAttribute<Ps1Attribute>()?.Endereco == endereco);
            if (metodo.ReturnType != typeof(void))
                Assert.That(resultadoCSharp, Is.EqualTo(resultadoOriginal));
            // Os quadros temporários das versões MIPS e C# podem ocupar offsets diferentes na pilha.
            int fimRamComparavel = (int)(Cpu.TopoDaPilha & 0x1FFFFF) - 0x100;
            Assert.That(Mem.Ram.AsSpan(0, fimRamComparavel).ToArray(),
                Is.EqualTo(ramOriginal.AsSpan(0, fimRamComparavel).ToArray()));
            Assert.That(Mem.Scratch, Is.EqualTo(scratchOriginal));
            Assert.That(Gpu.Vram, Is.EqualTo(vramOriginal));
            Assert.That(estadoGteCSharp, Is.EqualTo(estadoGteOriginal));
        }
        finally
        {
            Array.Copy(ramInicial, Mem.Ram, Mem.Ram.Length);
            Array.Copy(scratchInicial, Mem.Scratch, Mem.Scratch.Length);
            Array.Copy(vramInicial, Gpu.Vram, Gpu.Vram.Length);
            Gte.Reiniciar();
            Despacho.Limpar();
        }
    }

    private static uint[] CapturarEstadoGte()
    {
        var estado = new uint[64];
        for (int i = 0; i < 32; i++)
        {
            estado[i] = Gte.LerDado(i);
            estado[i + 32] = Gte.LerControle(i + 32);
        }

        return estado;
    }

    private static uint EmpacotarXY(short x, short y) =>
        ((uint)(ushort)y << 16) | (ushort)x;

    private static void Programa(uint inicio, params uint[] palavras)
    {
        for (int i = 0; i < palavras.Length; i++)
            Mem.W32(inicio + (uint)(i * 4), palavras[i]);
    }

    private static uint Jal(uint endereco) => 0x0C000000u | ((endereco >> 2) & 0x03FFFFFFu);
}
