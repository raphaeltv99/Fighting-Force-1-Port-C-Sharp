// PS1 0x8002371C  FUN_8002371c
// Traduzido de: referencia/GAME/8002371C_FUN_8002371c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002371C)]
    public static int FUN_8002371c(int param_1)
    {
        uint uVar1 = 0;   // o C sempre atribui antes de ler (no corpo ou no operador vírgula); o 0 só satisfaz o C#
        int iVar2;
        bool cond;

        // Os três primeiros if têm operador vírgula depois de "||" (doc 03, 7.2): a atribuição só roda se
        // todas as condições antes dela forem falsas.
        iVar2 = S32((uint)(param_1 + 0xC));
        // C: if (... || (uVar1 = iVar2 - 0x60, iVar2 == 0x4e))
        cond = (((iVar2 == 0xC6) || (iVar2 == 0x46)) || (((uint)iVar2 - 0x47u) < 2u)) || ((iVar2 == 0x49) || (iVar2 == 0x4C));
        if (!cond)
        {
            uVar1 = (uint)(iVar2 - 0x60);
            cond = iVar2 == 0x4E;
        }
        if (cond)
        {
            iVar2 = 0x45;
            uVar1 = 0xFFFFFFE5u;
        }
        // C: if (((uVar1 < 2) || (iVar2 - 0x5dU < 2)) || (uVar1 = iVar2 - 0x53, iVar2 == 0x5f))
        cond = (uVar1 < 2u) || (((uint)iVar2 - 0x5Du) < 2u);
        if (!cond)
        {
            uVar1 = (uint)(iVar2 - 0x53);
            cond = iVar2 == 0x5F;
        }
        if (cond)
        {
            iVar2 = 0x5C;
            uVar1 = 9u;
        }
        // C: if ((uVar1 < 2) || (uVar1 = iVar2 - 0x58, iVar2 - 0x55U < 2))
        cond = uVar1 < 2u;
        if (!cond)
        {
            uVar1 = (uint)(iVar2 - 0x58);
            cond = ((uint)iVar2 - 0x55u) < 2u;
        }
        if (cond)
        {
            iVar2 = 0x52;
            uVar1 = 0xFFFFFFFAu;
        }
        if ((uVar1 < 2u) || (iVar2 == 0x5A))
        {
            iVar2 = 0x57;
        }
        return iVar2;
    }
}
