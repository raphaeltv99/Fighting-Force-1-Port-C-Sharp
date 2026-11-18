// PS1 0x80041B54  FUN_80041b54
// Traduzido de: referencia/GAME/80041B54_FUN_80041b54.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80041B54)]
    public static void FUN_80041b54(uint param_1)   // param_1: uint*
    {
        short sVar1;
        ushort uVar2;
        int iVar3;

        FUN_80016654(0x23F, (int)U32(param_1 + 1 * 4), (int)U32(param_1 + 2 * 4), (int)U32(param_1 + 3 * 4));
        if ((S16((uint)(((int)param_1) + 0x1A))) != -1)
        {
            iVar3 = (S16((uint)(((int)param_1) + 0x1A))) * 0xF4;
            uVar2 = (ushort)(FUN_8001614c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), (int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar3) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar3) + 2)))));
            W16(param_1 + 4 * 4, uVar2);
        }
        sVar1 = (short)(U16(0x800806D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)));
        W32(param_1 + 1 * 4, (uint)(((int)S16(param_1 + 6 * 4)) * ((int)((short)(U16(0x800802D0 + (uint)((U16(param_1 + 4 * 4) >> 5) * 2)))))) + U32(param_1 + 1 * 4));
        W32(param_1 + 3 * 4, U32(param_1 + 3 * 4) - (uint)(((int)S16(param_1 + 6 * 4)) * ((int)sVar1)));
        iVar3 = FUN_800199ac((int)U32(param_1 + 1 * 4), (int)U32(param_1 + 3 * 4));
        if (iVar3 < 0)
        {
            iVar3 = weap_enemy((int)U32(param_1 + 1 * 4), (int)U32(param_1 + 3 * 4), (int)param_1);
            if (iVar3 < 0)
            {
                sVar1 = S16(param_1 + 8 * 4);
                W16(param_1 + 8 * 4, (uint)sVar1 - 1u);
                iVar3 = (int)(U32(param_1 + 2 * 4) - (uint)(((int)(((uint)((ushort)((uint)sVar1 - 1u))) << 0x10)) >> 1));
                W32(param_1 + 2 * 4, iVar3);
                if (iVar3 < 1)
                {
                    return;
                }
            }
            else
            {
                FUN_80056670(0x13, 0xFF, 0x1800);
                FUN_80031c50(0x37Du, U32(param_1 + 1 * 4), U32(param_1 + 2 * 4), U32(param_1 + 3 * 4));
                W32(0x800941A8, 0x10u);
                W32(0x80094190, 8u);
                damage_enemies((int)U32(param_1 + 1 * 4), (int)U32(param_1 + 3 * 4), param_1);
            }
        }
        else
        {
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37Du, U32(param_1 + 1 * 4), U32(param_1 + 2 * 4), U32(param_1 + 3 * 4));
            W32(0x800941A8, 0x10u);
            W32(0x80094190, 8u);
            FUN_8001f004(iVar3, param_1);
            damage_enemies((int)U32(param_1 + 1 * 4), (int)U32(param_1 + 3 * 4), param_1);
        }
        W32(param_1, 0xFFFFFFFFu);
        return;
    }
}
