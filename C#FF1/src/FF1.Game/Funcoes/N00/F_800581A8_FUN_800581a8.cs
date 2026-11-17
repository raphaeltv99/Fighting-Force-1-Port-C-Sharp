// PS1 0x800581A8  FUN_800581a8
// Traduzido de: referencia/GAME/800581A8_FUN_800581a8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800581A8)]
    public static void FUN_800581a8()
    {
        sbyte cVar1;
        uint puVar2;   // byte*
        int iVar3;

// Assembly: base 0x800A8768 é char*; índice = lh(0x8009AD18 + short(0x800AF42A)*2) * 0xC (bytes, escala 1).
        puVar2 = 0x800A8768 + (uint)((S16(0x8009AD18 + (uint)(S16(0x800AF42A) * 2))) * 0xC);
        iVar3 = 0;
        do
        {
            cVar1 = (sbyte)(((sbyte)(U16(0x800945D8 + (uint)(iVar3 * 2)))) + ((sbyte)S32(0x80094674)));
            W8(puVar2 + 5, cVar1);
            W8(puVar2 + 1, cVar1);
            W8(puVar2 + 0xB, cVar1 + 0x1F);
            W8(puVar2 + 9, cVar1 + 0x1F);
            iVar3 = iVar3 + 1;
            puVar2 = puVar2 + 0xC;
        } while (iVar3 < 4);
        return;
    }
}
