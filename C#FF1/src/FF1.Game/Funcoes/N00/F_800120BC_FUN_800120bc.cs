// PS1 0x800120BC  FUN_800120bc
// Traduzido de: referencia/GAME/800120BC_FUN_800120bc.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800120BC)]
    public static void FUN_800120bc(uint param_1, int param_2, uint param_3, uint param_4)   // param_4: int*
    {
        uint uVar1;
        uint uVar2;
        uint uVar3;

        setCopControlWord(2, 0, U32(U32(0x8008D494)));
        setCopControlWord(2, 0x800, U32(U32(0x8008D494) + 1 * 4));
        setCopControlWord(2, 0x1000, U32(U32(0x8008D494) + 2 * 4));
        setCopControlWord(2, 0x1800, U32(U32(0x8008D494) + 3 * 4));
        setCopControlWord(2, 0x2000, U32(U32(0x8008D494) + 4 * 4));
        setCopControlWord(2, 0x2800, S32(U32(0x8008D494) + 5 * 4) >> 0x10);
        setCopControlWord(2, 0x3000, S32(U32(0x8008D494) + 6 * 4) >> 0x10);
        setCopControlWord(2, 0x3800, S32(U32(0x8008D494) + 7 * 4) >> 0x10);
        setCopReg(2, 0, (uint)(param_2 << 0x10) | param_1 & 0xFFFF);
        setCopReg(2, 0x800, param_3);
        copFunction(2, 0x280030);
        uVar3 = getCopReg(2, 0x8800);
        uVar2 = getCopReg(2, 0x6000);
        W32(param_4, (int)(short)uVar2);
        W32(param_4 + 1 * 4, (int)uVar2 >> 0x10);
        W32(param_4 + 2 * 4, (int)(short)uVar3);
        uVar1 = 5;
        // C: if ((0x27 < (uVar3 & 0xffff)) && (uVar1 = 0, (uVar2 & 0xffff) < 0x140)) { ... }
        if (0x27 < (uVar3 & 0xFFFF))
        {
            uVar1 = 0;   // operador vírgula: só roda se a primeira condição for verdadeira
            if ((uVar2 & 0xFFFF) < 0x140)
            {
                uVar1 = (((uint)((int)uVar2 >> 0x10) & 0xFFFFu) < 0x100) ? 1u : 0u;
            }
        }
        W32(param_4 + 3 * 4, uVar1 ^ 1);
        return;
    }
}
