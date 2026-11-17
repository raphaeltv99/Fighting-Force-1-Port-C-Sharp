// PS1 0x80029F48  FUN_80029f48
// Traduzido de: referencia/GAME/80029F48_FUN_80029f48.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// DAT_80081720 nao esta no cabecalho do .c; o desmonte (80029FE0-80029FEC) mostra
// sll v0, v0, 2 e lw a0, 0x1720(at): o indice iVar1 e multiplicado por 4, como no C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029F48)]
    public static void FUN_80029f48()
    {
        int iVar1;

        if ((S32(0x80093D60) < 3) || (0x6000 < ((ushort)((uint)U16(0x8008D490) + 0x3000u))))
        {
            FUN_80010b18(U32(0x8008180C), 0u, 0);
        }
        if (S32(0x80093D60) < 3)
        {
            iVar1 = 0x38;
        }
        else
        {
            iVar1 = 0x39;
            if (0x8000 < ((ushort)((uint)U16(0x8008D490) + 0x4000u)))
            {
                iVar1 = 0x3A;
            }
        }
        FUN_80010b18(U32(0x80081720 + (uint)(iVar1 * 4)), 0u, 0);
        return;
    }
}
