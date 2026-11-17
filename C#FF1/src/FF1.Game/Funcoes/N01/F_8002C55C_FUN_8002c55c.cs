// PS1 0x8002C55C  FUN_8002c55c
// Traduzido de: referencia/GAME/8002C55C_FUN_8002c55c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_800101cc/FUN_800104a0 sem argumento; o desmonte mostra `lh a0, 0x12(s1)` e
// `lh a0, 0x14(s1)` seguidos dos jal sem recarregar a0: os valores testados sao os passados
// (o de 0x14 sem negar, ao contrario de outras funcoes da familia).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002C55C)]
    public static void FUN_8002c55c(uint param_1)   // param_1: int*
    {
        int iVar1;
        int iVar2;

        FUN_80010040();
        iVar1 = S32(param_1 + 3 * 4) + (((short)(U16(0x800806D0 + (((uint)((int)(S16((uint)(((int)param_1) + 0x1A)))) & 0x1FFu) * 4u) * 2))) * -0x200);
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), S32(param_1 + 2 * 4) - S32(0x8008D4A8), iVar1 - S32(0x8008D4AC));
        FUN_800101cc(0x8000);
        if ((S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc((int)(S16((uint)(((int)param_1) + 0x12))));
        }
        if (((short)S32(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0((int)((short)S32(param_1 + 5 * 4)));
        }
        iVar1 = (iVar1 >> 0x13) + -0x1C2;
        iVar2 = iVar1 >> 2;
        if (iVar1 < 0)
        {
            iVar2 = 0;
        }
        if (0x80 < iVar2)
        {
            iVar2 = 0x80;
        }
        W32(0x8008D4BC, (uint)(((0x80 - iVar2) * 0x10101) + 0x2C000000));
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        FUN_80010028();
        return;
    }
}
