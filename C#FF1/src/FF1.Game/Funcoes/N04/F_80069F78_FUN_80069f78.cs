// PS1 0x80069F78  FUN_80069f78
// Traduzido de: referencia/GAME/80069F78_FUN_80069f78.c
// Tela do "PRESS START": retorna true (DAT_80093dd0 == 600) se o tempo acabou sem START.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80069F78)]
    public static bool FUN_80069f78()
    {
        uint uVar1;
        uint uVar2;
        int iVar3;

        W32(0x80094190u, 0);
        W32(0x800941A8u, 0);
        FUN_800575f8();
        DrawSync(0);
        FUN_80061448(0xAA, 0x116000);
        FUN_80060394(0);
        FUN_800645e8();
        FUN_80011ccc(unchecked((int)0xFFFFFF00), unchecked((int)0xFFFFFF00), unchecked((int)0xFFFFFF00));
        FUN_80063870(0x18);
        W32(0x80092790u, 0xFFFFFFFF);
        W32(0x80093DD0u, 0);
        while (true)
        {
            int contador = S32(0x80093DD0u);
            if (contador < 0x11)
            {
                FUN_8005ee58(contador << 4);
            }
            FUN_80069cc8();
            if ((contador & 0x10) != 0)
            {
                FUN_80061adc(U32(0x80092444u), 0xAA);
            }
            FUN_80067358();
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0u) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
            if ((uVar1 & 8) != 0 || contador == 600)
                break;
            W32(0x80093DD0u, (uint)(contador + 1));
        }

        iVar3 = 0x100;
        do
        {
            FUN_8005ee58(iVar3);
            iVar3 = iVar3 + -0x10;
            FUN_80069cc8();
            FUN_80067358();
        } while (0 < iVar3);
        FUN_8005ed78();
        return U32(0x80093DD0u) == 600;
    }
}
