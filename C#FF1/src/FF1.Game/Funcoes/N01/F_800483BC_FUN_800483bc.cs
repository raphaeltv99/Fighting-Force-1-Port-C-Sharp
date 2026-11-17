// PS1 0x800483BC  FUN_800483bc
// Traduzido de: referencia/GAME/800483BC_FUN_800483bc.c
// &g_chars + param_1 * 0x3d: g_chars é undefined4 (0xF4 bytes por personagem); o assembly
// (800483D0-800483F0) monta 0x800B4318 + param_1 * 0xF4, o mesmo que * 0x3d * 4.
// Acesso parcial do Ghidra: os shorts em &DAT_800b4340/DAT_800b4348 + param_1 * 0xF4 + 2 são
// 0x800B4342/0x800B434A (lh a0, 0x2a(s2) / lh a1, 0x32(s2) com s2 = 0x800B4318 + param_1*0xF4).
// (&DAT_800b4350)[param_1 * 0x7a] é o short 0x800B4350 + param_1 * 0xF4 (lhu/sh 0x38(s2)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800483BC)]
    public static int FUN_800483bc(int param_1, int param_2, int param_3)
    {
        ushort uVar1;
        short sVar2;
        int iVar3;
        int iVar4;
        int iVar5;

        FUN_8004c9b0((int)(Enderecos.g_chars + (uint)((param_1 * 0x3d) * 4)));
        iVar3 = FUN_8001614c(S16(0x800B4342 + (uint)(param_1 * 0xF4)),
                             S16(0x800B434A + (uint)(param_1 * 0xF4)),
                             param_2 >> 0x10, param_3 >> 0x10);
        uVar1 = U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2));
        iVar3 = iVar3 + (int)uVar1 * -0x20;
        iVar5 = iVar3 * 0x10000;
        iVar4 = iVar5 >> 0x10;
        sVar2 = (short)(uVar1 - 0x20);
        if (-0x401 < iVar4)
        {
            if (iVar4 < 0x401)
            {
                sVar2 = (short)(uVar1 + (short)(iVar5 >> 0x15));
            }
            else
            {
                sVar2 = (short)(uVar1 + 0x20);
            }
        }
        W16(0x800B4350 + (uint)((param_1 * 0x7a) * 2), sVar2);
        W16(0x800B4350 + (uint)((param_1 * 0x7a) * 2), U16(0x800B4350 + (uint)((param_1 * 0x7a) * 2)) & 0x7FF);
        return (short)iVar3;
    }
}
