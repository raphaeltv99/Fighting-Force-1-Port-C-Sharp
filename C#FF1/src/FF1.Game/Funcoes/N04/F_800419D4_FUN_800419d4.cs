// PS1 0x800419D4  FUN_800419d4
// Traduzido de: referencia/GAME/800419D4_FUN_800419d4.c
// Rascunho revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800419D4)]
    public static void FUN_800419d4(int param_1)
    {
        using var quadro = new Quadro(72);   // local_28 em sp+0x10, local_24[3] em sp+0x14
        short sVar1;
        uint uVar2;
        int iVar3;
        int iVar4;

        if (S16((uint)(param_1 + 0x1E)) == 0)
        {
            sVar1 = (short)FUN_80056670(0x9C, 0, 0x1800);
            W16((uint)(param_1 + 0x1E), sVar1 + 1);
        }
        else
        {
            FUN_80046884(param_1 + 4, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
            W32(quadro.Endereco + 0x10, (uint)FUN_80042820(S32(quadro.Endereco + 0x10), -0x30));
            FUN_800568c8((uint)(S16((uint)(param_1 + 0x1E)) - 1), S32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14));
        }
        uVar2 = rand();
        iVar4 = (int)S16(0x800802D0 + (uVar2 & 0x7FFu) * 2) * (int)(uVar2 & 0x1Fu) + S32((uint)(param_1 + 4));
        iVar3 = S32((uint)(param_1 + 0xC)) - (int)S16(0x800806D0 + (uVar2 & 0x7FFu) * 2) * (int)(uVar2 & 0x1Fu);
        FUN_8004141c(0x36C, iVar4, S32((uint)(param_1 + 8)) - S32(0x8007F214), iVar3, 0u, (uint)(-S32(0x8007F218)), 0u);
        if ((S32(0x80093DD0) & 3) == 0)
        {
            FUN_80031b20(0x367, iVar4, (S32((uint)(param_1 + 8)) - S32(0x8007F214)) - S32(0x8007F21C), iVar3, (short)0, (ushort)0, (ushort)0);
        }
        return;
    }
}
