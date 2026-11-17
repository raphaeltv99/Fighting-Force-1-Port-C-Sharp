// PS1 0x8001DA84  FUN_8001da84
// Traduzido de: referencia/GAME/8001DA84_FUN_8001da84.c
// Avanca a cena de camera (0x80093D60) ao terminar cada trecho, calcula o pan horizontal/vertical
// (0x80094674 / 0x80094794, limite 0x40) pela proximidade dos 8 personagens (0x800B4348, passo 0xF4)
// e atualiza os primitivos de 0x800941E8/0x800941EC/0x800941F0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001DA84)]
    public static void FUN_8001da84()
    {
        bool iVar2 = false;
        int iVar3 = 0;
        int iVar7 = 0;
        if (S32(0x80093D60u) == 0)
        {
            if (U8(0x80093DD9u) != 0)
            {
                W16(U32(0x800941DCu) + 0xC, 0);
            }
            iVar2 = FUN_800473b0(unchecked((int)0xED180000u));
            iVar3 = S32(0x800941D0u);
        }
        else if (S32(0x80093D60u) == 1)
        {
            if (U8(0x80093DD9u) != 0)
            {
                W16(U32(0x800941E0u) + 0xC, 0);
            }
            iVar2 = FUN_800473b0(unchecked((int)0xFA610000u));
            iVar3 = S32(0x800941D4u);
        }
        else if (S32(0x80093D60u) == 2)
        {
            if (U8(0x80093DD9u) != 0)
            {
                W16(U32(0x800941E4u) + 0xC, 0);
            }
            iVar2 = FUN_800473b0(0x7C10000);
            iVar3 = S32(0x800941D8u);
        }
        if (iVar2)
        {
            W8(0x80093DD9u, 0);
            W32(0x80093D60u, S32(0x80093D60u) + 1);
            W16((uint)iVar3 + 0xC, 3);
        }
        // LAB_8001dbb0: modos fora de 0..2 pulam o avanco de cena
        int iVar6 = -2;
        int iVar5 = -2;
        iVar3 = 0;
        int iVar0 = 0;
        do
        {
            if (0 < S16(0x800B435Au + (uint)iVar0))
            {
                int iVar4 = S16(0x800B4348u + (uint)iVar0 + 2);
                if ((unchecked((uint)(iVar4 + 0x12FE)) < 0x37Eu) ||
                    (unchecked((uint)(iVar4 - 0x7C2)) < 0x3BEu))
                {
                    iVar5 = 2;
                }
                if (unchecked((uint)(iVar4 + 0x59E)) < 0x39Eu)
                {
                    iVar6 = 2;
                }
            }
            iVar3 = iVar3 + 1;
            iVar0 = iVar0 + 0xF4;
        } while (iVar3 < 8);
        if ((S32(0x80094674u) == 0) && (0 < iVar5))
        {
            iVar7 = 2;
        }
        if ((S32(0x80094674u) == 0x40) && (iVar5 < 0))
        {
            iVar7 = 2;
        }
        W32(0x80094674u, S32(0x80094674u) + iVar5);
        if (S32(0x80094674u) < 0)
        {
            W32(0x80094674u, 0);
        }
        if (0x40 < S32(0x80094674u))
        {
            W32(0x80094674u, 0x40);
        }
        if ((S32(0x80094794u) == 0) && (0 < iVar6))
        {
            iVar7 = 1;
        }
        if ((S32(0x80094794u) == 0x40) && (iVar6 < 0))
        {
            iVar7 = 1;
        }
        W32(0x80094794u, S32(0x80094794u) + iVar6);
        if (S32(0x80094794u) < 0)
        {
            W32(0x80094794u, 0);
        }
        if (0x40 < S32(0x80094794u))
        {
            W32(0x80094794u, 0x40);
        }
        if (iVar7 != 0)
        {
            FUN_80056670(0x7C, 0xFF, 0x1700);
        }
        FUN_80058374();
        iVar3 = S32(0x80094794u);
        int iVar8 = S32(0x800941E8u);
        ushort uVar1 = unchecked((ushort)(-(S32(0x80094674u) != 0x40 ? 1 : 0) & 3));
        W16(U32(0x800941F0u) + 0xC, uVar1);
        W16((uint)iVar8 + 0xC, uVar1);
        W16(U32(0x800941ECu) + 0xC,
            unchecked((ushort)(-(iVar3 != 0x40 ? 1 : 0) & 3)));
    }
}
