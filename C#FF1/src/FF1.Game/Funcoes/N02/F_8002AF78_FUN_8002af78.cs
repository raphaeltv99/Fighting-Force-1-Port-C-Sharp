// PS1 0x8002AF78  FUN_8002af78
// Traduzido de: referencia/GAME/8002AF78_FUN_8002af78.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002AF78)]
    public static void FUN_8002af78(int param_1)   // param_1: undefined4*
    {
        using var quadro = new Quadro(64);   // locais com endereço: local_30 [3] em sp+0x10/0x14/0x18 e local_24 em sp+0x1C
        int iVar2;
        int iVar3;
        short sVar4;
        int iVar5;
        int iVar6;
        uint uVar1;
        uint p30;

        p30 = quadro.Endereco + 0x10;   // local_30[0]

        // conferir-ignora: 7 (param_1 + 7 em undefined4* = +0x1C)
        iVar6 = (int)S16((uint)(param_1 + 0x1C));
        sVar4 = (short)(S16((uint)(param_1 + 0x16)) + 1);
        W16((uint)(param_1 + 0x16), sVar4);
        if (0xF < sVar4)
        {
            W32((uint)param_1, 0xFFFFFFFFu);
        }
        uVar1 = U16((uint)(param_1 + 0x16));
        iVar2 = (int)(S16(0x800802D0 + ((uVar1 & 0xF) * 0x80 * 2))) * (int)(short)uVar1;
        iVar3 = (int)(S16(0x800806D0 + ((uVar1 & 0xF) * 0x80 * 2))) * (int)(short)uVar1;
        W32(p30 + 0x4, 0u);
        W32(p30 + 0xC, 0u);
        W32(p30, (uint)(iVar2 * 0x80) + U32(0x800B4340 + (uint)(iVar6 * 0x3D) * 4));
        W32(p30 + 0x8, U32(0x800B4348 + (uint)(iVar6 * 0x3D) * 4) + (uint)(iVar3 * -0x80));
        iVar5 = (int)FUN_8001bbe8(p30, (int)S16((uint)(param_1 + 0x1C)));
        if (iVar5 == 0)
        {
            W32(p30, U32(0x800B4340 + (uint)(iVar6 * 0x3D) * 4) + (uint)(iVar2 * -0x80));
            W32(p30 + 0x8, (uint)(iVar3 * 0x80) + U32(0x800B4348 + (uint)(iVar6 * 0x3D) * 4));
            iVar5 = (int)FUN_8001bbe8(p30, (int)S16((uint)(param_1 + 0x1C)));
            if (iVar5 == 0)
            {
                W32(p30, (uint)(iVar2 * 0x80) + U32(0x800B4340 + (uint)(iVar6 * 0x3D) * 4));
                W32(p30 + 0x8, (uint)(iVar3 * 0x80) + U32(0x800B4348 + (uint)(iVar6 * 0x3D) * 4));
                iVar5 = (int)FUN_8001bbe8(p30, (int)S16((uint)(param_1 + 0x1C)));
                if (iVar5 == 0)
                {
                    W32(p30, U32(0x800B4340 + (uint)(iVar6 * 0x3D) * 4) + (uint)(iVar2 * -0x80));
                    W32(p30 + 0x8, U32(0x800B4348 + (uint)(iVar6 * 0x3D) * 4) + (uint)(iVar3 * -0x80));
                    FUN_8001bbe8(p30, (int)S16((uint)(param_1 + 0x1C)));
                }
            }
        }
        return;
    }
}
