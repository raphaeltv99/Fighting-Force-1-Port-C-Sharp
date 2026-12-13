// PS1 0x80023A48  FUN_80023a48
// Traduzido de: referencia/GAME/80023A48_FUN_80023a48.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Blocos de personagem em 0x800B4318 (g_chars) com passo 0xF4. No C, iVar3 vale sempre 0x3D * iVar5
// (0x20*4-3*2 na primeira volta; 0x10*v*4-3v nas seguintes), que e o mesmo que s0 = g_chars + 0xF4*iVar5
// do assembly (80023AB0-80023ACC). Os campos usados saem de s0: +0xC estado, +0x2A/+0x32 posicao,
// +0x38 direcao, +0x42 vida e, no personagem alvo, +0x5A/+0x5C/+0x5E/+0x60.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80023A48)]
    public static void FUN_80023a48(int param_1)
    {
        ushort uVar1;
        int iVar2;
        int iVar3;
        int iVar5;
        int iVar6;
        int iVar8;
        short sVar4;
        short sVar7;
        uint uVar9;

        iVar2 = param_1 * 0xF4;
        iVar8 = (int)S16(0x800B434C + (uint)((param_1 * 0x7A) * 2));
        uVar9 = U32(0x800B3BE8 + (uint)(iVar8 * 4));
        iVar6 = -1;
        sVar7 = 0x2000;
        iVar5 = 2;
        iVar3 = 0x20;
        do
        {
            iVar3 = iVar3 * 4 + iVar5 * -3;
            if ((0 < S16(0x800B435A + (uint)((iVar3 * 2) * 2))) && ((uint)(S32(0x800B4324 + (uint)(iVar3 * 4)) - 0xFC) < 2u)) // sltiu (0x80023AEC): sem sinal
            {
                iVar3 = FUN_8001614c((int)S16(0x800B4340 + (uint)iVar2 + 2), (int)S16(0x800B4348 + (uint)iVar2 + 2),
                                     (int)S16(0x800B4340 + (uint)(iVar3 * 4) + 2), (int)S16(0x800B4348 + (uint)(iVar3 * 4) + 2));
                iVar3 = iVar3 + (int)((uint)(ushort)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 0xFFFFFFE0u);
                sVar4 = (short)iVar3;
                if (S32(0x800941A0) < 0x201)
                {
                    if (iVar3 * 0x10000 < 0)
                    {
                        sVar4 = (short)(-sVar4);
                    }
                    if (sVar4 < sVar7)
                    {
                        iVar6 = iVar5;
                        sVar7 = sVar4;
                    }
                }
            }
            iVar5 = iVar5 + 1;
            iVar3 = iVar5 * 0x10;
        } while (iVar5 < 8);
        if (iVar6 != -1)
        {
            iVar6 = iVar6 * 0xF4;
            uVar1 = (ushort)FUN_8001627c((int)S16(0x800B4340 + (uint)iVar2 + 2), (int)S16(0x800B4348 + (uint)iVar2 + 2),
                                         (int)S16(0x800B4340 + (uint)iVar6 + 2), (int)S16(0x800B4348 + (uint)iVar6 + 2));
            W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), uVar1);
            W16(0x800B4372 + (uint)iVar2,
                (short)(((int)S16(0x800B4340 + (uint)iVar6 + 2) + (int)S16(0x800B4340 + (uint)iVar2 + 2)) >> 1));
            W16(0x800B4374 + (uint)iVar2,
                (short)(((int)S16(0x800B4348 + (uint)iVar6 + 2) + (int)S16(0x800B4348 + (uint)iVar2 + 2)) >> 1));
            uVar1 = (ushort)FUN_80016478((int)S16(0x800B4340 + (uint)iVar2 + 2), (int)S16(0x800B4348 + (uint)iVar2 + 2),
                                         (int)S16(0x800B4340 + (uint)iVar6 + 2), (int)S16(0x800B4348 + (uint)iVar6 + 2));
            W16(0x800B4376 + (uint)iVar2, uVar1);
            if (iVar8 == 0)
            {
                iVar5 = 9;
            }
            else if (iVar8 == 1)
            {
                iVar5 = 0xF;
            }
            else if (iVar8 == 2)
            {
                iVar5 = 0xD;
            }
            else if (iVar8 == 3)
            {
                iVar5 = 0xE;
            }
            W16(0x800B4378 + (uint)iVar2, (short)iVar5);
            FUN_800237cc((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), uVar9, 0x41);
        }
        return;
    }
}
