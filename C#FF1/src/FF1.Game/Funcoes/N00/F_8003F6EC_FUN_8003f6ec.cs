// PS1 0x8003F6EC  FUN_8003f6ec
// Traduzido de: referencia/GAME/8003F6EC_FUN_8003f6ec.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F6EC)]
    public static void FUN_8003f6ec(int param_1)
    {
        short sVar1;
        ushort uVar2;
        uint uVar3;

        if ((S16((uint)(param_1 + 0x1E))) == 1)
        {
            uVar3 = (uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15);
            W32((uint)(param_1 + 4), (S32((uint)(param_1 + 4))) - (((int)(S16((uint)(param_1 + 0x18)))) * ((int)((short)(U16(0x800802D0 + (uVar3 & 0x7FFu) * 2))))));
            sVar1 = (short)(U16(0x800802D0 + ((uVar3 + 0x200u) & 0x7FFu) * 2));
            uVar2 = (ushort)((S16((uint)(param_1 + 0x16))) - 1);
            W16((uint)(param_1 + 0x16), uVar2);
            W32((uint)(param_1 + 0xC), (S32((uint)(param_1 + 0xC))) + (((int)(S16((uint)(param_1 + 0x18)))) * ((int)sVar1)));
            if (((int)(((uint)uVar2) << 0x10)) < 0)
            {
                W16((uint)(param_1 + 0x1E), (ushort)0);
            }
        }
        else
        {
            uVar3 = (uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15);
            W32((uint)(param_1 + 4), (S32((uint)(param_1 + 4))) + (((int)(S16((uint)(param_1 + 0x18)))) * ((int)((short)(U16(0x800802D0 + (uVar3 & 0x7FFu) * 2))))));
            W32((uint)(param_1 + 0xC), (S32((uint)(param_1 + 0xC))) - (((int)(S16((uint)(param_1 + 0x18)))) * ((int)((short)(U16(0x800802D0 + ((uVar3 + 0x200u) & 0x7FFu) * 2))))));
            if ((S16((uint)(param_1 + 0x18))) < 0x1E)
            {
                W16((uint)(param_1 + 0x18), (S16((uint)(param_1 + 0x18))) + 2);
            }
        }
        return;
    }
}
