// PS1 0x800451A0  FUN_800451a0
// Traduzido de: referencia/GAME/800451A0_FUN_800451a0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800451A0)]
    public static void FUN_800451a0(int param_1)
    {
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        int iVar1;

        if (-0x20000000 < S32((uint)(param_1 + 8)))
        {
            FUN_80010040();
            FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
            if (S16((uint)(param_1 + 0x14)) != 0)
            {
                // o C perdeu o argumento; o asm carrega a0 = lh 0x14(s1) em 0x800451DC
                FUN_800104a0((int)S16((uint)(param_1 + 0x14)));
            }
            if (S16((uint)(param_1 + 0x12)) == 0)
            {
                iVar1 = 0x1000;
            }
            else
            {
                iVar1 = S16((uint)(param_1 + 0x12)) + 0x1000;
            }
            FUN_800101cc(iVar1);
            FUN_80010b18(U32(0x80082424), 0u, 0);
            FUN_8001033c((int)((uint)U16(0x80093DD0) << 0xC));
            FUN_80010b18(U32(0x80081FF0), 0u, 0);
            FUN_80010028();
            FUN_80010040();
            FUN_800100c4(0, S32((uint)(param_1 + 8)), 0);
            FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
            FUN_80067b8c(U32(0x80082428), 0u, 0);
            FUN_80010028();
        }
        return;
    }
}
