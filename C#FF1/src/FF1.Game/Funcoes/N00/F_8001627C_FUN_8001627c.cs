// PS1 0x8001627C  FUN_8001627c
// Traduzido de: referencia/GAME/8001627C_FUN_8001627c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001627C)]
    public static uint FUN_8001627c(int param_1, int param_2, int param_3, int param_4)
    {
        bool bVar1;
        uint uVar2;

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
            uVar2 = (((uint)((param_4 << 0xD) / param_3) ^ 0x3FFFu) + (uint)(S32((uVar2 * 4u) + 0x8007AEDCu))) ^ (U32((uVar2 * 4u) + 0x8007AECCu));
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
            uVar2 = (uint)(((param_3 << 0xD) / param_4) + (S32((uVar2 * 4u) + 0x8007AEDCu))) ^ (U32((uVar2 * 4u) + 0x8007AECCu));
        }
        return (uint)((((int)uVar2) >> 5) & 0x7FF);
    }
}
