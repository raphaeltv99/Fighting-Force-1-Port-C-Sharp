// PS1 0x80041E6C  FUN_80041e6c
// Traduzido de: referencia/GAME/80041E6C_FUN_80041e6c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80041E6C)]
    public static void FUN_80041e6c(int param_1)
    {
        using var quadro = new Quadro(56);   // moldura original (addiu sp,sp,-56); sp+0x10..0x18 são argumentos de pilha do callee
        int iVar1;
        int iVar2;

        if ((U32(0x80093DD0) & 1u) == 0)
        {
            iVar1 = (int)rand();
            iVar2 = iVar1 % S32(0x80091BEC);
            if (S32(0x80091BEC) == 0)
            {
                trap(0x1C00u);
            }
            if ((S32(0x80091BEC) == -1) && (iVar1 == -0x80000000))
            {
                trap(0x1800u);
            }
            W16((uint)(param_1 + 0x1A), (short)(iVar2 * 3));
            iVar2 = iVar2 * 0x30000 >> 0xE;
            FUN_80031b20(0x370, S32((uint)(param_1 + 4)) + S32((uint)(0x8007F220 + iVar2)),
                S32((uint)(param_1 + 8)) + S32((uint)(0x8007F224 + iVar2)) +
                ((iVar1 >> 8) & 0x3F) * 0x10000,
                S32((uint)(param_1 + 0xC)) + S32((uint)(0x8007F228 + iVar2)), 0, 0, 0);
        }
        return;
    }
}
