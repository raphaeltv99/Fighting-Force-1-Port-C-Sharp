// PS1 0x8001AE7C  FUN_8001ae7c
// Traduzido de: referencia/GAME/8001AE7C_FUN_8001ae7c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001AE7C)]
    public static void FUN_8001ae7c(int param_1)
    {
        int iVar1;
        int iVar2;

        // C: if ((*(int *)(param_1 + 0xc) == 0x10d) && (iVar2 = *(int *)(param_1 + 0x10), iVar2 < 0)) { ... }
        // Operador vírgula (doc 03, 7.2): sem else, então dois if aninhados mantêm a ordem e o curto-circuito.
        if ((S32((uint)(param_1 + 0xC))) == 0x10D)
        {
            iVar2 = S32((uint)(param_1 + 0x10));
            if (iVar2 < 0)
            {
                if (S32(Enderecos.g_level) == 0)
                {
                    iVar1 = iVar2 << 1;
                }
                else if (S32(Enderecos.g_level) == 0xF)
                {
                    iVar1 = (iVar2 + (iVar2 >> 1)) * 2;
                }
                else
                {
                    iVar1 = iVar2 << 2;
                    // C: if ((1 < g_level - 0x11U) && (iVar1 = iVar2 << 2, g_level != 0x17)) return;
                    if (1u < ((uint)S32(Enderecos.g_level) - 0x11u))
                    {
                        iVar1 = iVar2 << 2;   // operador vírgula: repete o mesmo valor (mantido como no C)
                        if (S32(Enderecos.g_level) != 0x17)
                        {
                            return;
                        }
                    }
                }
                W32((uint)(param_1 + 0x10), iVar1);
            }
        }
        return;
    }
}
