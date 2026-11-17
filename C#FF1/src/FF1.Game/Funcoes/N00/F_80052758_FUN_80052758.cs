// PS1 0x80052758  FUN_80052758
// Traduzido de: referencia/GAME/80052758_FUN_80052758.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052758)]
    public static void FUN_80052758(int param_1, uint param_2)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;

        // Assembly: memmove(0x80094640+s0, 0x80094641+s0, 0xf) com s0 = param_1*0x10 (bytes, escala 1).
        iVar2 = param_1 * 0x10;
        memmove(0x80094640 + (uint)iVar2, 0x80094641 + (uint)iVar2, 0xF);
        W8(0x8009464F + (uint)iVar2, (sbyte)param_2);
        iVar4 = 0xC;
        iVar5 = 4;
        W8(0x80094414 + (uint)param_1, (uint)(U8(0x80094374 + (uint)param_1) == param_2 ? 1 : 0));
        do
        {
            iVar3 = iVar4 + -1;
            if (-1 < iVar3)
            {
                do
                {
                    iVar1 = memcmp(0x80094640 + (uint)iVar2 + (uint)iVar3, 0x80094640 + (uint)iVar2 + (uint)iVar4, iVar5);
                    if (iVar1 == 0)
                    {
                        // lbu: leitura de 1 byte (escala 1) em 0x80094640 + iVar2 + (iVar3 + iVar5)
                        W8(0x80094374 + (uint)param_1, U8(0x80094640 + (uint)iVar2 + (uint)(iVar3 + iVar5)));
                        return;
                    }
                    iVar3 = iVar3 + -1;
                } while (-1 < iVar3);
            }
            iVar4 = iVar4 + 1;
            iVar5 = iVar5 + -1;
        } while (iVar4 < 0x10);
        return;
    }
}
