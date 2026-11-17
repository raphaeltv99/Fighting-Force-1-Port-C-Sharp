// PS1 0x80066E4C  FUN_80066e4c
// Traduzido de: referencia/GAME/80066E4C_FUN_80066e4c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80066E4C)]
    public static uint FUN_80066e4c(int param_1, int param_2, int param_3, int param_4)
    {
        int iVar1;
        int iVar2;

        iVar2 = param_2;
        if (param_2 < (param_2 + param_4))
        {
            do
            {
                if ((U16(0x80094208 + (uint)(iVar2 * 2))) == 0x100)
                {
                    return 0u;
                }
                if (param_1 < (param_1 + param_3))
                {
                    iVar1 = param_1;
                    do
                    {
                        if ((S8((uint)((iVar1 + (iVar2 * 0x100)) + 0xE1140))) != 0)
                        {
                            return 0u;
                        }
                        iVar1 = iVar1 + 1;
                    } while (iVar1 < (param_1 + param_3));
                }
                iVar2 = iVar2 + 1;
            } while (iVar2 < (param_2 + param_4));
        }
        return 1u;
    }
}
