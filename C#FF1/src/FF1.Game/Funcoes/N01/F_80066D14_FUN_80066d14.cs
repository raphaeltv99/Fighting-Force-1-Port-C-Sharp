// PS1 0x80066D14  FUN_80066d14
// Traduzido de: referencia/GAME/80066D14_FUN_80066d14.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Procura 4 pixels livres na grade (linhas 0x20..0x3F; iVar1 e o deslocamento em bytes
// 0x80094208 + iVar1) e marca-os; grava a posicao em 0x800947CC/CE. 0x80094208 com
// lhu/sh, 0x800947CC/CE com sh. Sem espaco: FUN_80061120 em laco sem retorno.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80066D14)]
    public static void FUN_80066d14()
    {
        int iVar1;
        int iVar2;
        int iVar3;

        iVar3 = 0x20;
        iVar1 = 0x40;
        do
        {
            if ((S16((uint)((unchecked((int)0x80094208u)) + iVar1))) != 0x100)
            {
                iVar1 = 0;
                do
                {
                    iVar2 = (iVar3 * 0x100) + iVar1;
                    if (((((S8((uint)(iVar2 + 0xE1140))) == 0) && ((S8((uint)(iVar2 + 0xE1141))) == 0)) && ((S8((uint)(iVar2 + 0xE1142))) == 0)) && ((S8((uint)(iVar2 + 0xE1143))) == 0))
                    {
                        memset((uint)(iVar2 + 0xE1140), 1, 4);
                        W16(0x80094208 + (uint)(iVar3 * 2), (U16(0x80094208 + (uint)(iVar3 * 2))) + 4);
                        W16(0x800947CC, (short)(iVar1 << 2));
                        W16(0x800947CE, (short)(iVar3 << 3));
                        return;
                    }
                    iVar1 = iVar1 + 4;
                } while (iVar1 < 0x100);
            }
            iVar3 = iVar3 + 1;
            iVar1 = iVar3 * 2;
            if (0x3F < iVar3)
            {
                do
                {
                    FUN_80061120();
                } while (true);
            }
        } while (true);
    }
}
