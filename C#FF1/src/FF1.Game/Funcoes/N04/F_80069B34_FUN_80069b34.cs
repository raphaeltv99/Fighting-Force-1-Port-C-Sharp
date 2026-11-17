// PS1 0x80069B34  FUN_80069b34
// Traduzido de: referencia/GAME/80069B34_FUN_80069b34.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80069B34)]
    public static void FUN_80069b34()
    {
        uint uVar1;
        uint uVar2;
        int iVar3;

        DrawSync(0);
        FUN_80061448(2, 0x116000);
        FUN_80060394(0);
        FUN_800645e8();
        FUN_80011ccc(unchecked((int)0xFFFFFF00), unchecked((int)0xFFFFFF00), unchecked((int)0xFFFFFF00));
        FUN_80063870(0x18);
        W32(0x80093DD0u, 0);
        while (true)
        {
            if (S32(0x80093DD0u) < 0x21)
            {
                FUN_8005ee58(S32(0x80093DD0u) << 3);
            }
            FUN_800697a4();
            FUN_80061adc(0x80093C58u, 0xD6);
            FUN_80067358();
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0u) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
            if ((uVar1 & 0x80) != 0 && 0 < S32(0x80093D70u))
            {
                W32(0x80093D70u, (uint)(S32(0x80093D70u) - 1));
            }
            if ((uVar1 & 0x20) != 0 && S32(0x80093D70u) < 2)
            {
                W32(0x80093D70u, (uint)(S32(0x80093D70u) + 1));
            }
            iVar3 = 0x100;
            if ((uVar1 & 0x4000) != 0)
                break;
            W32(0x80093DD0u, (uint)(S32(0x80093DD0u) + 1));
        }
        do
        {
            W32(0x80093DD0u, (uint)(S32(0x80093DD0u) + 1));
            FUN_8005ee58(iVar3);
            iVar3 = iVar3 - 8;
            FUN_800697a4();
            FUN_80067358();
        } while (0 < iVar3);
        FUN_8005ed78();
        return;
    }
}
