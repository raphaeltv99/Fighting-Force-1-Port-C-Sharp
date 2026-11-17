// PS1 0x8006A1B4  FUN_8006a1b4
// Traduzido de: referencia/GAME/8006A1B4_FUN_8006a1b4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// uVar7 usa deslocamento aritmetico: o assembly faz "sra s4, s4, 3" (8006A218), por isso
// (S32+x + S32+y) >> 3 com sinal, mesmo o C declarando uint.
// local_20/local_1e (sp+0x20/0x22) sao escritos por VectorNormalS; o conferir_traducao acusa
// as duas leituras do C# sem par no C (C:65/C:81) porque o C as ve como variaveis locais e nao
// modela o alias escrito pela funcao chamada (mesmo caso de 0x800614F4).
// param_3 entra como base da tabela 0x800A8768: param_3*0xC e offset em bytes (sll/addu, 8006A1E0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006A1B4)]
    public static void FUN_8006a1b4(uint param_1, uint param_2, int param_3)   // param_1: int*, param_2: int*
    {
        using var quadro = new Quadro(64);   // frame inteiro: local_30/2c/28 em +0x10/14/18 e local_20 em +0x20
        int iVar1;
        short sVar2;
        short sVar3;
        int iVar4;
        int iVar5;
        uint puVar6;   // uint*
        uint uVar7;
        int iVar8;

        iVar4 = S32(0x8008D4B0);
        param_3 = param_3 * 0xC;
        puVar6 = 0x800A8768 + (uint)param_3;
        uVar7 = (uint)((S32(param_2 + 2 * 4) + S32(param_1 + 2 * 4)) >> 3);
        if ((U32(puVar6) & 1u) != 0u)
        {
            W32(0x8008D4BC, S32(0x8008D4BC) | 0x2000000);
        }
        W32((uint)(S32(0x8008D4B0) + 4), S32(0x8008D4BC));
        W32((uint)(iVar4 + 0xC), U32(puVar6) & 0xFFFFFFFEu);
        W32(0x8008D4BC, 0x2D000000u);
        if (uVar7 < 0x800u)
        {
            W32(quadro.Endereco + 0x10, S32(param_2) - S32(param_1));
            W32(quadro.Endereco + 0x14, S32(param_2 + 1 * 4) - S32(param_1 + 1 * 4));
            W32(quadro.Endereco + 0x18, 0u);
            VectorNormalS(quadro.Endereco + 0x10, quadro.Endereco + 0x20);
            W32(0x8008D4B0, S32(0x8008D4B0) + 0x28);
            W32((uint)(iVar4 + 0x14), U32(0x800A876C + (uint)param_3));
            W16((uint)(iVar4 + 0x1C), U16(0x800A8770 + (uint)param_3));
            W16((uint)(iVar4 + 0x24), U16(0x800A8772 + (uint)param_3));
            if (U32(0x8008D4C0) != 0u)
            {
                W16((uint)(iVar4 + 0x16), ((U16((uint)(iVar4 + 0x16))) & 0xFF9F) | ((((short)U32(0x8008D4C0)) + -1) * 0x20));
                W32((uint)(iVar4 + 4), (U32((uint)(iVar4 + 4))) | 0x2000000u);
            }
            iVar1 = ((((int)((sbyte)(U8(0x800A876C + (uint)param_3)))) - ((int)((sbyte)U32(puVar6)))) >> 1) * S32(param_1 + 3 * 4);
            iVar5 = S32(param_1 + 2 * 4);
            iVar8 = iVar1 / iVar5;
            if (iVar5 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar5 == -1) && ((uint)iVar1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            sVar2 = (short)((iVar8 * S16(quadro.Endereco + 0x22)) >> 0xC);
            W16((uint)(iVar4 + 8), ((short)S32(param_1)) - sVar2);
            sVar3 = (short)((iVar8 * (-((int)S16(quadro.Endereco + 0x20)))) >> 0xC);
            W16((uint)(iVar4 + 0xA), ((short)S32(param_1 + 1 * 4)) - sVar3);
            W16((uint)(iVar4 + 0x10), ((short)S32(param_1)) + sVar2);
            W16((uint)(iVar4 + 0x12), ((short)S32(param_1 + 1 * 4)) + sVar3);
            iVar1 = ((((int)((sbyte)(U8(0x800A8772 + (uint)param_3)))) - ((int)((sbyte)(U8(0x800A8770 + (uint)param_3))))) >> 1) * S32(param_2 + 3 * 4);
            iVar5 = S32(param_2 + 2 * 4);
            iVar8 = iVar1 / iVar5;
            if (iVar5 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar5 == -1) && ((uint)iVar1 == 0x80000000u))
            {
                trap(0x1800u);
            }
            sVar2 = (short)((iVar8 * S16(quadro.Endereco + 0x22)) >> 0xC);
            W16((uint)(iVar4 + 0x18), ((short)S32(param_2)) - sVar2);
            sVar3 = (short)((iVar8 * (-((int)S16(quadro.Endereco + 0x20)))) >> 0xC);
            W16((uint)(iVar4 + 0x1A), ((short)S32(param_2 + 1 * 4)) - sVar3);
            W16((uint)(iVar4 + 0x20), ((short)S32(param_2)) + sVar2);
            W16((uint)(iVar4 + 0x22), ((short)S32(param_2 + 1 * 4)) + sVar3);
            FUN_80011e28((uint)(((((int)(((uint)(U16(U32(0x8008D4D8) + uVar7 * 2u))) << 0x10)) >> 0x12) * 4) + S32(0x8008D4B4)), (uint)iVar4, 0x9000000u);
        }
        return;
    }
}
