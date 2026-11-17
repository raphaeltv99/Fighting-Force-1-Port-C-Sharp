// PS1 0x8005B178  FUN_8005b178
// Traduzido de: referencia/GAME/8005B178_FUN_8005b178.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C omite os argumentos de FUN_8001033c/800104a0/800101cc; o assembly carrega a0
// com o short correspondente antes de cada jal (8005B1C8/8005B20C/8005B224).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005B178)]
    public static void FUN_8005b178(uint param_1)   // param_1: int*
    {
        short sVar1;
        int iVar2;
        short sVar3;

        iVar2 = ((int)((short)S32(param_1 + 7 * 4))) << 9;
        if (2 < ((short)S32(param_1 + 7 * 4)))
        {
            iVar2 = 0x400;
        }
        sVar1 = S16((uint)((unchecked((int)0x800802D0u)) + iVar2));
        W16((uint)(((int)param_1) + 0x1A), (ushort)0);
        W16((uint)(((int)param_1) + 0x16), (ushort)0);
        if ((sVar3 = S16(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(sVar3);
        }
        FUN_80010b18((uint)S32(0x800818C8), 0u, 0x2000);
        FUN_800100c4(0, (0x28 - ((sVar1 * 5) >> 0xC)) * 0x10000, 0);
        if ((sVar3 = S16(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(sVar3);
        }
        if ((sVar3 = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(sVar3);
        }
        FUN_80010040();
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(0, 0x5B0000, -0x900000);
        FUN_800101cc(((int)(((uint)(U16(0x800802D0 + (uint)((((short)S32(param_1 + 7 * 4)) * 0x80) * 2)))) << 0x10)) >> 0x12);
        FUN_80010b18(U32(0x80081724 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        FUN_800100c4(0, 0x580000, 0xDA0000);
        FUN_800101cc((-((int)((short)(U16(0x800802D0 + (uint)((((short)S32(param_1 + 7 * 4)) * 0x80) * 2)))))) >> 2);
        FUN_80010b18(U32(0x80081728 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
