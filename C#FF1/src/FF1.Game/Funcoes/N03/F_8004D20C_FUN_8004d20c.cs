// PS1 0x8004D20C  FUN_8004d20c
// Traduzido de: referencia/GAME/8004D20C_FUN_8004d20c.c
// Zera/inicia o campo 0x43FC (0x390000) do personagem e, se ele nao tem acao pendente
// (0x431C == -1), agenda 0x80093DD0 + 0x14 em 0x43F8 e toca a animacao 0x10A.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004D20C)]
    public static void FUN_8004d20c(int param_1)
    {
        int iVar1 = S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4));
        uint uVar2 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        W32(0x800B43FCu + (uint)(param_1 * 0xF4), 0x390000u);
        if (iVar1 == -1)
        {
            W32(0x800B43F8u + (uint)(param_1 * 0xF4), U32(0x80093DD0u) + 0x14);
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)), (int)uVar2, 0x10A);
        }
        return;
    }
}
