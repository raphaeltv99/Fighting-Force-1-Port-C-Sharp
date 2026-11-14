// PS1 0x80012B5C  FUN_80012b5c
// Traduzido de: referencia/GAME/80012B5C_FUN_80012b5c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80012B5C)]
    public static uint FUN_80012b5c(int param_1)
    {
        uint uVar1;
        uint uVar2;
        uint uVar3;
        uint uVar4;

        uVar1 = 0u;
        uVar3 = 0u;
        uVar2 = 0x1Eu;
        do
        {
            uVar3 = (uVar3 << 2) | ((uint)(param_1 >> (int)(uVar2 & 0x1Fu)) & 3u);
            uVar4 = (uVar1 << 2) | 1u;
            uVar1 = uVar1 << 1;
            if (uVar4 <= uVar3)
            {
                uVar1 = uVar1 | 1u;
                uVar3 = uVar3 - uVar4;
            }
            uVar2 = uVar2 - 2u;
        } while (0 < ((int)uVar2));
        uVar1 = (uVar1 << 1) | 1u;
        if (uVar1 == 0u)
        {
            uVar1 = 1u;
        }
        return uVar1;
    }
}
