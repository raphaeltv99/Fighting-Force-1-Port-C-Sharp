// PS1 0x80041D60  FUN_80041d60
// Traduzido de: referencia/GAME/80041D60_FUN_80041d60.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80041D60)]
    public static void FUN_80041d60(int param_1)
    {
        using var quadro = new Quadro(48);   // moldura original (addiu sp,sp,-48); sp+0x10..0x18 são argumentos de pilha do callee
        uint uVar1;
        int iVar2;
        uint uVar3;

        uVar1 = rand();
        iVar2 = S32((uint)(param_1 + 4));
        uVar3 = rand();
        FUN_80031b20(0x369, (int)(uVar1 & 0x1F) * 0x10000 + iVar2, S32((uint)(param_1 + 8)) + -0x100000,
            (int)(uVar3 & 0x1F) * 0x10000 + S32((uint)(param_1 + 0xC)), 0, 0, 0);
        return;
    }
}
