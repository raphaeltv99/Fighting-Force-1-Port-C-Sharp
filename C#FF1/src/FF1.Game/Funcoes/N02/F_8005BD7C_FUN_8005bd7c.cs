// PS1 0x8005BD7C  FUN_8005bd7c
// Traduzido de: referencia/GAME/8005BD7C_FUN_8005bd7c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x80081720, 0x8008D4BC, 0x80093DA8.
// O C nega DAT_80093da8 inteiro em "iVar1 = -DAT_80093da8" (nao o valor >> 4 dos clamps): o assembly
// recarrega a word crua em 0x8005BE04 e faz subu s0, zero, s0 antes das chamadas a FUN_8005bd04.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BD7C)]
    public static void FUN_8005bd7c(uint param_1)   // param_1: int*
    {
        int iVar1;

        if ((S32(0x80093DA8) >> 4) < 0x1B1)
        {
            iVar1 = (S32(0x80093DA8) >> 4) + -0x1A0;
            if (iVar1 < 0)
            {
                iVar1 = 0;
            }
            W32(0x8008D4BC, (((iVar1 * 4) + 0x40) * 0x10101) + 0x2C000000);
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0x800);
        iVar1 = -S32(0x80093DA8);
        FUN_8005bd04(0x1B8, iVar1);
        FUN_8005bd04(0x1B8, iVar1 + 0x5C0);
        FUN_8005bd04(0x1B8, iVar1 + 0xB80);
        FUN_8005bd04(0x1B8, iVar1 + 0x1140);
        FUN_8005bd04(0x1B7, iVar1 + 0x1700);
        FUN_8005bd04(0x1B5, iVar1 + 0x2480);
        FUN_8005bd04(0x1B6, iVar1 + 0x3200);
        FUN_8005bd04(0x1B5, iVar1 + 0x3F80);
        FUN_8005bd04(0x1B6, iVar1 + 0x4D00);
        FUN_8005bd04(0x1B5, iVar1 + 0x5A80);
        FUN_8005bd04(0x1B6, iVar1 + 0x6800);
        FUN_8005bd04(0x1B5, iVar1 + 0x7580);
        FUN_8005bd04(0x1B6, iVar1 + 0x8300);
        FUN_8005bd04(0x1B9, iVar1 + 0x9080);
        FUN_8005bd04(0x1BA, iVar1 + 0x9E00);
        return;
    }
}
