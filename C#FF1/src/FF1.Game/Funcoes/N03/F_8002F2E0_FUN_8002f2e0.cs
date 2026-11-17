// PS1 0x8002F2E0  FUN_8002f2e0
// Trazido de: referencia/GAME/8002F2E0_FUN_8002f2e0.c
// Quadro de 64 bytes como no assembly (ra em sp+0x38): local_30 fica em sp+0x10 (a1 de FUN_80046884)
// e local_2c[0] em sp+0x14 (a2); so local_2c[0] e lido depois (lw 0x14(sp) em 8002F314).
// param_1 aponta para um bloco de 0x28 bytes; os indices de palavra do C aparecem como "N * 4"
// (param_1[4]=+0x10, [5]=+0x14, [6]=+0x18, [7]=+0x1c, [8]=+0x20, [1]=+4, [2]=+8, [3]=+0xc).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002F2E0)]
    public static void FUN_8002f2e0(int param_1)
    {
        using var quadro = new Quadro(64);
        ushort uVar1;
        ushort uVar2;
        ushort uVar3;
        int iVar4;
        short sVar5;
        int iVar6;
        uint uVar7;
        uint uVar8;
        uint uVar9;
        uint p30 = quadro.Endereco + 0x10;   // &local_30
        uint p2c = quadro.Endereco + 0x14;   // &local_2c[0]

        FUN_80046884(param_1 + 1 * 4, p30, p2c);
        FUN_800568c8((uint)((int)S16((uint)(param_1 + 0x1E)) + -1), S32(p30), S32(p2c));
        uVar1 = U16((uint)(param_1 + 4 * 4));
        uVar2 = U16((uint)(param_1 + 0x12));
        uVar3 = U16((uint)(param_1 + 5 * 4));
        FUN_8001614c((int)S16((uint)(param_1 + 6)), (int)S16((uint)(param_1 + 0xE)),
                     (int)S16((uint)(param_1 + 0x16)), (int)S16((uint)(param_1 + 6 * 4)));
        iVar6 = S32(0x800941A0) * -0x4400 +
                ((int)S16(0x800802D0 + (uint)(((S16((uint)(param_1 + 8 * 4)) + S32(0x80093DD0)) * 0x20) & 0xFE0)) *
                 S32(0x800941A0) >> 4);
        W32((uint)(param_1 + 2 * 4), (uint)iVar6);
        if (-0xA80000 < iVar6)
        {
            W32((uint)(param_1 + 2 * 4), 0xFF580000u);
        }
        iVar6 = FUN_8001614c((int)S16((uint)(param_1 + 6)), (int)S16((uint)(param_1 + 0xE)),
                             (int)S16((uint)(param_1 + 0x1A)), (int)S16((uint)(param_1 + 7 * 4)));
        iVar6 = iVar6 - (int)uVar1;
        sVar5 = (short)iVar6;
        iVar4 = iVar6 * 0x10000;
        if (0x2000 < (iVar6 * 0x10000) >> 0x10)
        {
            sVar5 = 0x2000;
            iVar4 = 0x20000000;
        }
        if ((iVar4 >> 0x10) < -0x2000)
        {
            sVar5 = -0x2000;
        }
        iVar6 = (int)uVar3 - (((int)(short)uVar3 + (int)sVar5) >> 4);
        uVar9 = (uint)uVar1 - (uint)((iVar6 * 0x10000) >> 0x14);
        iVar4 = (S32(0x800941A0) + -0x400) * 2;
        if (0x400 < S32(0x800941A0) + -0x400)
        {
            iVar4 = 0x800;
        }
        uVar7 = (uint)uVar2 + (uint)((iVar4 - (short)uVar2) >> 5);
        iVar4 = (int)((uint)U16(0x800802D0 + (uint)((uVar7 >> 1) & 0xFFE)) << 0x10) >> 0x18;
        uVar8 = (uVar9 >> 4) & 0xFFE;
        W32((uint)(param_1 + 1 * 4), (uint)(iVar4 * (int)S16(0x800802D0 + uVar8)) + U32((uint)(param_1 + 1 * 4)));
        W32((uint)(param_1 + 3 * 4), U32((uint)(param_1 + 3 * 4)) - (uint)(iVar4 * (int)S16(0x800806D0 + uVar8)));
        W16((uint)(param_1 + 4 * 4), (short)uVar9);
        W16((uint)(param_1 + 0x12), (short)uVar7);
        W16((uint)(param_1 + 5 * 4), (short)iVar6);
        if (S32(0x800941A0) < 0x400)
        {
            FUN_800567f8((uint)((int)S16((uint)(param_1 + 0x1E)) + -1));
            W16((uint)(param_1 + 0x1E), 0);
            W32((uint)param_1, 0xFFFFFFFFu);
        }
        iVar6 = (int)S16((uint)(param_1 + 0x22));
        if (((S32(0x800B4324 + (uint)((iVar6 * 0x3D) * 4)) == 0x10D) &&
             (S32(0x800B431C + (uint)((iVar6 * 0x3D) * 4)) < 0xC)) &&
            (S32(0x800B431C + (uint)((iVar6 * 0x3D) * 4)) != -1))
        {
            W32(0x800B4340 + (uint)((iVar6 * 0x3D) * 4), U32((uint)(param_1 + 1 * 4)));
            W32(0x800B4348 + (uint)((iVar6 * 0x3D) * 4), U32((uint)(param_1 + 3 * 4)));
        }
        return;
    }
}
