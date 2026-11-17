// PS1 0x80029110  FUN_80029110
// Trazido de: referencia/GAME/80029110_FUN_80029110.c
// Restaura a posicao de camera (0x800B4528/0x800B4530) e prende 0x80094660 entre -0x10700000 e
// 0xEC00000 (lui 0xef90 / lui 0xec0 em 80029138/80029150). No C o segundo teste e uma expressao
// com virgula (iVar1 = 0xec00000, 0xec00000 < DAT_80094660); em C# a atribuicao vira um passo
// separado com o mesmo fluxo e as mesmas duas leituras de 0x80094660.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029110)]
    public static void FUN_80029110()
    {
        int iVar1;

        FUN_80027d68((int)U32(0x800B4528), (int)U32(0x800B4530));
        iVar1 = -0x10700000;
        bool fora = S32(0x80094660) < -0x10700000;
        if (!fora)
        {
            iVar1 = 0xEC00000;
            fora = 0xEC00000 < S32(0x80094660);
        }
        if (fora)
        {
            W32(0x80094660, (uint)iVar1);
        }
        FUN_800474b8();
        return;
    }
}
