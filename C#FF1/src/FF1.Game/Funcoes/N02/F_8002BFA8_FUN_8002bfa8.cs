// PS1 0x8002BFA8  FUN_8002bfa8
// Traduzido de: referencia/GAME/8002BFA8_FUN_8002bfa8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002BFA8)]
    public static void FUN_8002bfa8(int param_1)   // param_1: undefined4*
    {
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        int iVar1;

        W16((uint)(param_1 + 0x20), S16((uint)(param_1 + 0x20)) + 5);
        W16((uint)(param_1 + 0x10), S16((uint)(param_1 + 0x10)) + 0x1E0);
        W16((uint)(param_1 + 0x12), S16((uint)(param_1 + 0x12)) + 0x460);
        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + 0x720);
        // `lh 0x20` seguido de `sll 16`: o valor entra como (short) * 0x10000
        iVar1 = S16((uint)(param_1 + 0x20)) * 0x10000 + S32((uint)(param_1 + 8));
        W32((uint)(param_1 + 8), iVar1);
        if (0 < iVar1)
        {
            // conferir-ignora: 3 2 (param_1[3]/[2] = +0xC/+0x8)
        W32((uint)param_1, 0xFFFFFFFFu);
            iVar1 = 0;
            do
            {
                FUN_80031510(U32((uint)(param_1 + 4)), 0u, U32((uint)(param_1 + 0xC)));
                iVar1 = iVar1 + 1;
            } while (iVar1 < 4);
        }
        return;
    }
}
