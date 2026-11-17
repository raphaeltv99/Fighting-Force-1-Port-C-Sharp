// PS1 0x80032E20  FUN_80032e20
// Traduzido de: referencia/GAME/80032E20_FUN_80032e20.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_8001033c() sem argumento; o desmonte mostra `lh a0, 0x10(s0)` antes do jal:
// o valor lido no if é o mesmo passado à função.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032E20)]
    public static void FUN_80032e20(uint param_1)   // param_1: int*
    {
        int iVar1;

        if ((iVar1 = (short)S32(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(iVar1);
        }
        FUN_80011594(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_800100c4(0, ((int)(S16((uint)(((int)param_1) + 0x1A)))) << 0x10, 0xD00000);
        FUN_80011594((uint)S32(0x80081D44), 0u, 0);
        W16((uint)(((int)param_1) + 0x1A), ((short)(U16(0x800802D0 + (uint)(((S32(0x80093DD0) & 0x3F) * 0x10) * 2)))) >> 7);
        return;
    }
}
