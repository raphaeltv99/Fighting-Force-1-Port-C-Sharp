// PS1 0x800524B0  FUN_800524b0
// Traduzido de: referencia/GAME/800524B0_FUN_800524b0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800524B0)]
    public static void FUN_800524b0()
    {
        uint piVar1;   // int*
        int iVar2;

        FUN_8004f520();
        W32(0x80093DD0, S32(0x80093DD0) + 1);
        W16(0x80093D34, U16(0x8008D490));
        W16(0x80093D36, U16(0x8008D492));
        W32(0x80093D28, S32(0x8008D4A4));
        W32(0x80093D2C, S32(0x8008D4A8));
        W32(0x80093D30, S32(0x8008D4AC));
        iVar2 = 0;
        FUN_80058634();
        FUN_8001e168();
        FUN_80050cc8();
        FUN_80058e24(0x8009277Cu, S32(0x80092784));
        piVar1 = 0x800B89F0u;
        if (0 < S32(0x8009403C))
        {
            do
            {
                if ((U32(0x800BBF78 + (uint)(S32(piVar1) * 4))) != 0u)
                {
                    Despacho.Chamar(U32(0x800BBF78 + (uint)(S32(piVar1) * 4)), piVar1);
                }
                iVar2 = iVar2 + 1;
                piVar1 = piVar1 + 9 * 4;
            } while (iVar2 < S32(0x8009403C));
        }
        FUN_8005c17c();
        FUN_8001ee44();
        FUN_80011d20();
        FUN_800101cc(S16(0x8008D492));
        FUN_8001033c(S16(0x8008D490));
        FUN_8001ef68();
        FUN_8001edb8();
        FUN_8001ed1c();
        return;
    }
}
