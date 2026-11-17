// PS1 0x80057630  FUN_80057630
// Traduzido de: referencia/GAME/80057630_FUN_80057630.c
// Atualiza o placar: FUN_800645e8, tres chamadas de FUN_80063e50 e refresh_score(i) para cada pad
// (i < 0x800940B0).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80057630)]
    public static void FUN_80057630()
    {
        FUN_800645e8();
        int iVar1 = 0;
        FUN_80063e50();
        FUN_80063e50();
        FUN_80063e50();
        if (0 < S32(0x800940B0u))
        {
            do
            {
                refresh_score(unchecked((uint)iVar1));
                iVar1 = iVar1 + 1;
            } while (iVar1 < S32(0x800940B0u));
        }
    }
}
