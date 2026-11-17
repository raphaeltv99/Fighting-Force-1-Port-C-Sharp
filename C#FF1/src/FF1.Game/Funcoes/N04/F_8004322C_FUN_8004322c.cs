// PS1 0x8004322C  FUN_8004322c
// Traduzido de: referencia/GAME/8004322C_FUN_8004322c.c
// Rascunho revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004322C)]
    public static void FUN_8004322c(int param_1)
    {
        using var quadro = new Quadro(56);   // local_20 em sp+0x18, local_1c[5] em sp+0x1C
        short sVar1;
        uint uVar2;
        int iVar3;

        if (S16((uint)(param_1 + 0x1E)) == 0)
        {
            sVar1 = (short)FUN_80056670(0x91, 0, 0x1800);
            W16((uint)(param_1 + 0x1E), sVar1 + 1);
        }
        if ((S32(0x80093DD0) & 0x100) == 0)
        {
            uVar2 = U32(0x80093DD0) & 0xFFu;
            W32((uint)(param_1 + 4), S16((uint)(param_1 + 0x16)) * 0x10000 +
                (int)(uVar2 * (uint)S16(0x800802D0u + (uint)(((((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10) >> 0x15) + 0x200) & 0x7FF) * 2)) * 0x80));
            iVar3 = S16((uint)(param_1 + 0x18)) * 0x10000 +
                (int)(uVar2 * (uint)S16(0x800802D0u + (uint)((U16((uint)(param_1 + 0x10)) >> 5) * 2)) * 0x80);
        }
        else
        {
            iVar3 = 0x100 - (int)(S32(0x80093DD0) & 0xFF);
            W32((uint)(param_1 + 4), S16((uint)(param_1 + 0x16)) * 0x10000 +
                iVar3 * S16(0x800802D0u + (uint)(((((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10) >> 0x15) + 0x200) & 0x7FF) * 2)) * 0x80);
            iVar3 = S16((uint)(param_1 + 0x18)) * 0x10000 +
                iVar3 * S16(0x800802D0u + (uint)((U16((uint)(param_1 + 0x10)) >> 5) * 2)) * 0x80 + 0x2000000;
        }
        W32((uint)(param_1 + 0xC), (uint)iVar3);
        FUN_80046884(param_1 + 4, quadro.Endereco + 0x18, quadro.Endereco + 0x1C);
        if (S16((uint)(param_1 + 0x1E)) != 0)
        {
            FUN_800568c8((uint)(S16((uint)(param_1 + 0x1E)) - 1), S32(quadro.Endereco + 0x18), S32(quadro.Endereco + 0x1C));
        }
        // MIPS 0x80043418: sltu 0x072FFFFE < x + 0x072FFFFF (identico ao .c)
        if (((S32(0x80094198) != 0) && ((S32(0x80093DD0) & 0xF) == 0)) &&
            ((U32((uint)(param_1 + 4)) + 0x72FFFFFu) < 0x72FFFFFu))
        {
            uVar2 = rand();
            iVar3 = FUN_80016748(0x1F1, S32((uint)(param_1 + 4)), S32((uint)(param_1 + 8)), S32((uint)(param_1 + 0xC)), (ushort)((uVar2 & 0x1FFFu) - 0x1000));
            W16((uint)(0x8009A3DE + iVar3 * 0x12 * 2), (ushort)0x5A);
            W16((uint)(0x8009A3E0 + iVar3 * 0x12 * 2), (ushort)0xBE);
        }
        return;
    }
}
