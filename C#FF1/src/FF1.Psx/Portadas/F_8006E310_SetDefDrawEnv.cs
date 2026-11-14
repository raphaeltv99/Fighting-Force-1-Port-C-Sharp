// PS1 0x8006E310  SetDefDrawEnv
// Traduzido de: referencia/GAME/8006E310_SetDefDrawEnv.c
namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x8006E310)]
    public static void SetDefDrawEnv(uint param_1, ushort param_2, ushort param_3, ushort param_4, int param_5)
    {
        int iVar2 = (int)GetVideoMode();
        W16(param_1, param_2);
        W16(param_1 + 2, param_3);
        W16(param_1 + 4, param_4);
        W16(param_1 + 12, 0);
        W16(param_1 + 14, 0);
        W16(param_1 + 16, 0);
        W16(param_1 + 18, 0);
        W8(param_1 + 0x19, 0);
        W8(param_1 + 26, 0);
        W8(param_1 + 0x1B, 0);
        W8(param_1 + 22, 1);
        W16(param_1 + 6, param_5);
        bool bVar1;
        if (iVar2 == 0)
            bVar1 = param_5 < 0x101;
        else
            bVar1 = param_5 < 0x121;
        W8(param_1 + 0x17, bVar1 ? 1u : 0u);
        W16(param_1 + 8, param_2);
        W16(param_1 + 10, param_3);
        int graphType = GetGraphType();
        if (graphType != 1)
            GetGraphType();
        W16(param_1 + 20, 10);
        W8(param_1 + 24, 0);
        return;
    }
}
