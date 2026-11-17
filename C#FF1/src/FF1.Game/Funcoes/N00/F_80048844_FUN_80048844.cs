// PS1 0x80048844  FUN_80048844
// Traduzido de: referencia/GAME/80048844_FUN_80048844.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80048844)]
    public static int FUN_80048844(int param_1, int param_2)
    {
        int iVar1;
        int iVar2;
        int iVar3;

        // 0x800B43BC/0x800B43C0 fora do cabeçalho: o assembly usa `lui 0x800b; addu at, at, a2; lw 0x43bc/0x43c0(at)`,
        // ou seja, deslocamento em bytes (escala 1), como o rascunho assumiu.
        iVar3 = 0;
        iVar2 = 2;
        iVar1 = 0x1E8;
        do
        {
            if (((iVar2 != param_1) && ((S16((uint)((unchecked((int)0x800B434Cu)) + iVar1))) != -1)) && (0 < (S16((uint)((unchecked((int)0x800B435Au)) + iVar1)))))
            {
                if (param_2 < 2)
                {
                    if ((((S32(0x800B43BC + (uint)iVar1)) == 1) || ((S32(0x800B43BC + (uint)iVar1)) == 3)) && ((S32(0x800B43C0 + (uint)iVar1)) == param_2))
                    {
                        iVar3 = iVar3 + 1;
                    }
                    if (S32(0x80093E18) <= iVar3)
                    {
                        return iVar2;
                    }
                }
                else
                {
                    if (((int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar1) + 2)))) == (param_2 + -2))
                    {
                        return iVar2;
                    }
                    if (((S32(0x800B43BC + (uint)iVar1)) == 4) && ((S32(0x800B43C0 + (uint)iVar1)) == (param_2 + -2)))
                    {
                        return iVar2;
                    }
                }
            }
            iVar2 = iVar2 + 1;
            iVar1 = iVar1 + 0xF4;
            if (7 < iVar2)
            {
                return -1;
            }
        } while (true);
    }
}
