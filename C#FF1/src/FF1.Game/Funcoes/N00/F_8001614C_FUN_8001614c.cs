// PS1 0x8001614C  FUN_8001614c
// Traduzido de: referencia/GAME/8001614C_FUN_8001614c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001614C)]
    public static int FUN_8001614c(int param_1, int param_2, int param_3, int param_4)
    {
        bool bVar1;
        uint uVar2;
        ushort uVar3;

        param_4 = param_4 - param_2;
        bVar1 = param_4 < 0;
        if (bVar1)
        {
            param_4 = -param_4;
        }
        uVar2 = (uint)(bVar1 ? 1 : 0);
        param_3 = param_3 - param_1;
        if (param_3 < 0)
        {
            param_3 = -param_3;
            uVar2 = uVar2 + 2u;
        }
        if (param_4 < param_3)
        {
            W32(0x800941A0, (param_4 >> 1) + param_3);
            if (param_3 == 0)
            {
                trap(0x1C00u);
            }
            if ((param_3 == -1) && ((uint)(param_4 << 0xD) == 0x80000000u))
            {
                trap(0x1800u);
            }
            uVar3 = (ushort)(((((ushort)((param_4 << 0xD) / param_3)) ^ 0x3FFF) + ((short)(U32((uVar2 * 4u) + 0x8007AEBCu)))) ^ ((ushort)(U32((uVar2 * 4u) + 0x8007AEACu))));
        }
        else
        {
            W32(0x800941A0, (param_3 >> 1) + param_4);
            if (param_4 == 0)
            {
                param_4 = 1;
            }
            if (param_4 == 0)
            {
                trap(0x1C00u);
            }
            if ((param_4 == -1) && ((uint)(param_3 << 0xD) == 0x80000000u))
            {
                trap(0x1800u);
            }
            uVar3 = (ushort)((((short)((param_3 << 0xD) / param_4)) + ((short)(U32((uVar2 * 4u) + 0x8007AEBCu)))) ^ ((ushort)(U32((uVar2 * 4u) + 0x8007AEACu))));
        }
        return (int)((short)uVar3);
    }
}
