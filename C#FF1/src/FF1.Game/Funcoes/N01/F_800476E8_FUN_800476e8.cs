// PS1 0x800476E8  FUN_800476e8
// Traduzido de: referencia/GAME/800476E8_FUN_800476e8.c
// Acesso parcial DAT_800b4340._2_2_/DAT_800b4348._2_2_: o assembly (800477DC-800477E0) mostra
// lh a0, 0x2(s3) e lh a1, 0xa(s3) com s3 = 0x800B4340, ou seja shorts com sinal em 0x800B4342 e
// 0x800B434A. Os outros dois argumentos de FUN_8001614c saem de s1 = 0x800B4530 (-6 e +2) e o
// ponteiro avança 244 bytes por iteração (addiu s1, s1, 244 = 0x3d words).
// Operador vírgula do C (800478C4-800478DC): iVar2 recebe DAT_80094410-1 só quando
// DAT_800944D8 == 0 e a contagem é do tipo "pular"; o else cai em LAB_800478fc, que grava iVar2.
// O goto interno (0x800478F4) é inalcançável porque ali DAT_80094410 < 1 e foi omitido.
// O goto LAB_8004788c (limpar o bit) virou a flag "limpar", avaliada depois do if.
// 0x8008D490 é lido com lhu (800476F4): o índice é (u16 >> 5) * 2 na tabela de shorts 0x800802D0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800476E8)]
    public static void FUN_800476e8()
    {
        short sVar1;
        int iVar2;
        uint uVar3;
        uint puVar4;   // uint*

        iVar2 = S32(0x80094840) + 0x500;
        if (((S32(Enderecos.g_level) != 0xE) && (S32(0x800940B0) == 1)) && (S8(0x80094104) != 0))
        {
            iVar2 = 0x800;
        }
        uVar3 = 2u;
        puVar4 = 0x800B4530u;
        W32(0x80094660, S32(0x80094004) + ((short)U16(0x800802D0 + (uint)((U16(0x8008D490) >> 5) * 2))) * iVar2);
        W32(0x80094668, S32(0x80094008) - ((short)U16(0x800806D0 + (uint)((U16(0x8008D490) >> 5) * 2))) * iVar2);
        do
        {
            iVar2 = (int)FUN_800196a4((int)uVar3);
            bool limpar = true;
            if (iVar2 == 0)
            {
                sVar1 = (short)FUN_8001614c(S16(0x800B4342), S16(0x800B434A), S16(puVar4 - 6), S16(puVar4 + 2));
                sVar1 = (short)(sVar1 - U16(0x8008D490));
                if ((S32(0x800941A0) < 0x180) &&
                    (((ushort)((uint)sVar1 + 0x17FFu) < 0x2FFF) || (0xD000 < (ushort)((uint)sVar1 + 0x6800u))))
                {
                    W32(0x800944D8, S32(0x800944D8) | (1 << (int)(uVar3 & 0x1Fu)));
                }
                limpar = ((0x200 < S32(0x800941A0)) || ((ushort)((uint)sVar1 + 0xE3FFu) < 0x47FF)) ||
                         ((ushort)((uint)sVar1 + 0x63FFu) < 0x47FF);
            }
            if (limpar)
            {
                W32(0x800944D8, S32(0x800944D8) & ~(1 << (int)(uVar3 & 0x1Fu)));
            }
            uVar3 = uVar3 + 1u;
            puVar4 = puVar4 + 61 * 4;
        } while ((int)uVar3 < 8);
        iVar2 = 0x3C;
        bool gravarContagem = true;
        if (S32(0x800944D8) == 0)
        {
            iVar2 = S32(0x80094410) - 1;
            gravarContagem = S32(0x80094410) >= 1;
        }
        if (gravarContagem)
        {
            W32(0x80094410, iVar2);
        }
        else if (-1 < S32(0x80094198))
        {
            W32(0x80094664, 0xFEC00000u);
            W16(0x800941A6, 0xC00);
            goto LAB_80047950;
        }
        if (S32(Enderecos.g_level) == 0xE)
        {
            W32(0x80094664, 0xFEC00000u);
            W16(0x800941A6, 0xE00);
        }
        else
        {
            W32(0x80094664, 0xFE400000u);
            W16(0x800941A6, 0x1200);
        }
    LAB_80047950:
        if (0 < S32(0x80094198))
        {
            W32(0x80094664, 0xFEC00000u);
            W16(0x800941A6, (ushort)S32(0x80094198));
        }
        return;
    }
}
