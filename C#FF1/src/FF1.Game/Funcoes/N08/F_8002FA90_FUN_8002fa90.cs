// PS1 0x8002FA90  FUN_8002fa90
// Traduzido de: referencia/GAME/8002FA90_FUN_8002fa90.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002FA90)]
    public static void FUN_8002fa90(uint param_1)   // param_1: uint*
    {
        short sVar1;
        short sVar2;
        short sVar3;
        ushort uVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        uint uVar8;
        int iVar9;
        int iVar10;

        FUN_80016654(0x23F, (int)U32(param_1 + 1 * 4), (int)U32(param_1 + 2 * 4), (int)U32(param_1 + 3 * 4));
        if ((S16((uint)(((int)param_1) + 0x1A))) != -1)
        {
            iVar5 = (S16((uint)(((int)param_1) + 0x1A))) * 0xF4;
            uVar4 = (ushort)(FUN_8001614c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), (int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar5) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar5) + 2)))));
            W16(param_1 + 4 * 4, uVar4);
        }
        iVar10 = (int)S16(param_1 + 6 * 4);
        sVar1 = (short)(U16(0x800802D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)));
        sVar2 = (short)(U16(0x800802D0 + (uint)(((U16((uint)(((int)param_1) + 0x12))) >> 5) * 2)));
        sVar3 = (short)(U16(0x800806D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)));
        iVar7 = (int)U32(param_1 + 1 * 4);
        iVar9 = (int)U32(param_1 + 2 * 4);
        iVar5 = (int)U32(param_1 + 3 * 4);
        uVar8 = 0u;
        do
        {
            if (0x64 < S16(param_1 + 6 * 4))
            {
                iVar6 = FUN_800199ac(iVar7, iVar5);
                if (-1 < iVar6)
                {
                    FUN_80056670(0x13, 0xFF, 0x1800);
                    FUN_80031c50(0x37Du, (uint)iVar7, U32(param_1 + 2 * 4), (uint)iVar5);
                    W32(0x800941A8, 0x10u);
                    W32(0x80094190, 8u);
                    FUN_8001f004(iVar6, param_1);
                    damage_enemies(iVar7, iVar5, param_1);
                    W32(param_1, 0xFFFFFFFFu);
                    return;
                }
                iVar6 = weap_enemy(iVar7, iVar5, (int)param_1);
                if ((-1 < iVar6) || (0 < ((int)U32(param_1 + 2 * 4))))
                {
                    FUN_80056670(0x13, 0xFF, 0x1800);
                    FUN_80031c50(0x37Du, (uint)iVar7, U32(param_1 + 2 * 4), (uint)iVar5);
                    W32(0x800941A8, 0x10u);
                    W32(0x80094190, 8u);
                    damage_enemies(iVar7, iVar5, param_1);
                    W32(param_1, 0xFFFFFFFFu);
                    if (((int)U32(param_1 + 2 * 4)) < 1)
                    {
                        return;
                    }
                    FUN_80031c50(0x25Bu, U32(param_1 + 1 * 4), 0u, U32(param_1 + 3 * 4));
                    return;
                }
            }
            iVar7 = iVar7 + ((iVar10 * sVar1) >> 2);
            iVar9 = iVar9 - ((iVar10 * sVar2) >> 2);
            iVar5 = iVar5 - ((iVar10 * sVar3) >> 2);
            W32(param_1 + 1 * 4, iVar7);
            W32(param_1 + 2 * 4, iVar9);
            W32(param_1 + 3 * 4, iVar5);
            if ((uVar8 & 1u) != 0u)
            {
                FUN_80016654(0x23F, (int)U32(param_1 + 1 * 4), (int)U32(param_1 + 2 * 4), iVar5);
            }
            uVar8 = uVar8 + 1u;
            if (3 < ((int)uVar8))
            {
                sVar1 = S16(param_1 + 8 * 4);
                W16(param_1 + 8 * 4, (uint)sVar1 - 4u);
                W32(param_1 + 2 * 4, U32(param_1 + 2 * 4) - (uint)(((int)(((uint)((ushort)((uint)sVar1 - 4u))) << 0x10)) >> 1));
                W16(param_1 + 6 * 4, S16(param_1 + 6 * 4) + 0x40);
                return;
            }
        } while (true);
    }
}
