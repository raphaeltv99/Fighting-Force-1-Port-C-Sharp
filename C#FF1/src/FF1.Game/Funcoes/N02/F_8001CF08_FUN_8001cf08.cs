// PS1 0x8001CF08  FUN_8001cf08
// Traduzido de: referencia/GAME/8001CF08_FUN_8001cf08.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// g_weapons = 0x8009A3C8 (lui 0x800a; lw -0x5c38) e o índice é *9 palavras (sll/addu/sll 0x8001CF48-0x8001CF50),
// lido de S8(0x800B4396 + param_1*0xF4) (lb 0x4396(at) em 0x8001CF40).
// &DAT_800ba234 + param_1*0x1F8 (0x8001CF68-0x8001CF78: (p*64-p)*8).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001CF08)]
    public static void FUN_8001cf08(int param_1, int param_2, uint param_3)   // param_3: int*
    {
        int iVar1;
        int iVar2;

        iVar2 = (int)(U32(Enderecos.g_weapons + (uint)(((S8((uint)(((unchecked((int)0x800B4394u)) + (param_1 * 0xF4)) + 2))) * 9) * 4)));
        FUN_80010040();
        FUN_80011f74(0x800BA234 + (uint)(param_1 * 0x1F8));
        FUN_8001033c(0x1800);
        iVar1 = 0;
        if (((((iVar2 == 0x1DD) || (iVar2 == 0x1EB)) || (((uint)iVar2 - 0x1EDu) < 2u)) || ((iVar2 == 0x1EC) || (((uint)iVar2 - 0x1E4u) < 2u))) || ((iVar2 == 0x207) || ((iVar2 == 0x1EF) || (iVar2 == 0x208))))
        {
            iVar1 = 0x600000;
        }
        if ((iVar2 == 0x1E6) || (iVar2 == 0x1E8))
        {
            iVar1 = 0x300000;
        }
        if (iVar2 == 0x1E7)
        {
            iVar1 = 0x600000;
        }
        if (iVar2 == 0x1E9)
        {
            iVar1 = 0x900000;
        }
        if (((uint)iVar2 - 0x1DEu) < 2u)
        {
            iVar1 = 0x300000;
        }
        if (((uint)iVar2 - 0x1E0u) < 2u)
        {
            iVar1 = 0x300000;
        }
        if (((uint)iVar2 - 0x1E2u) < 2u)
        {
            iVar1 = 0x300000;
        }
        if (param_2 != 0)
        {
            iVar1 = iVar1 >> 1;
        }
        FUN_800614f4(0u, 0u, (uint)iVar1, param_3);
        FUN_80011d20();
        FUN_8001033c(-((int)S16(0x8008D490)));
        FUN_800101cc(-((int)S16(0x8008D492)));
        FUN_800614f4((uint)S32(param_3), (uint)S32(param_3 + 1 * 4), (uint)S32(param_3 + 2 * 4), param_3);
        FUN_80010028();
        W32(param_3, S32(param_3) + S32(0x8008D4A4));
        W32(param_3 + 1 * 4, S32(param_3 + 1 * 4) + S32(0x8008D4A8));
        W32(param_3 + 2 * 4, S32(param_3 + 2 * 4) + S32(0x8008D4AC));
        return;
    }
}
