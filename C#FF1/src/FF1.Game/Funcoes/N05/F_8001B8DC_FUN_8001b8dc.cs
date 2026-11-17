// PS1 0x8001B8DC  FUN_8001b8dc
// Traduzido de: referencia/GAME/8001B8DC_FUN_8001b8dc.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001B8DC)]
    public static void FUN_8001b8dc(int param_1)
    {
        int iVar2 = param_1 * 0xF4;
        sbyte cVar1 = S8(0x800B438Fu + (uint)iVar2);
        W16(0x800B435Au + (uint)iVar2, 0); // C: (&DAT_800b435a)[param_1 * 0x7a] = 0;
        if (cVar1 == 0)
        {
            // C: FUN_80029530(); — o MIPS chega com a0 = param_1 intacto.
            FUN_80029530(param_1);
            FUN_80017e30(param_1);
            W8(0x800B4394u + (uint)(iVar2 + 2), 0xFF);
            W8(0x800B4394u + (uint)(iVar2 + 1), 0xFF);
            if (1 < param_1)
            {
                uint uVar3 = (uint)(int)S8(0x800B4399u + (uint)iVar2);
                W32(0x80093DBCu, (uint)(S32(0x80093DBCu) - 1));
                if (uVar3 < 2)
                {
                    short id = S16(0x800B434Cu + (uint)iVar2);
                    W32(0x80094030u + uVar3 * 4,
                        U32(0x80094030u + uVar3 * 4) + U32(0x800A8600u + (uint)(id * 4)));
                    refresh_score(uVar3);
                }
                sbyte anterior = S8(0x800B4390u + (uint)iVar2);
                W8(0x800B4390u + (uint)iVar2, 0xFF);
                W8(0x800B438Fu + (uint)iVar2, (uint)(U8(0x800B438Fu + (uint)iVar2) + 1));
                if (anterior != -1)
                {
                    W8(0x800B4392u + (uint)(anterior * 0xF4), 0xFF);
                }
            }
        }
        return;
    }
}
