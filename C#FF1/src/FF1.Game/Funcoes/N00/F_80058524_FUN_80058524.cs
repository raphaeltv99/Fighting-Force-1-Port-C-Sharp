// PS1 0x80058524  FUN_80058524
// Traduzido de: referencia/GAME/80058524_FUN_80058524.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058524)]
    public static void FUN_80058524()
    {
        byte uVar1;
        sbyte cVar2;
        uint puVar3;   // byte*
        int iVar4;
        uint puVar5;   // byte*

        puVar5 = 0x800A8768 + (uint)((S16(0x8009AD80 + (uint)(S16(0x800AF446) * 2))) * 0xC);
        puVar3 = 0x800A8768 + (uint)((S16(0x8009AD90 + (uint)(S16(0x800AF446) * 2))) * 0xC);
        iVar4 = 0;
        do
        {
            cVar2 = (sbyte)(((sbyte)(U16(0x800945D8 + (uint)(iVar4 * 2)))) + ((sbyte)S32(0x80094674)));
            W8(puVar5 + 5, cVar2);
            W8(puVar5 + 1, cVar2);
            W8(puVar5 + 0xB, cVar2 + 0x1F);
            W8(puVar5 + 9, cVar2 + 0x1F);
            uVar1 = U8(puVar5);
            W8(puVar3 + 8, uVar1);
            W8(puVar3, uVar1);
            uVar1 = U8(puVar5 + 4);
            W8(puVar3 + 0xA, uVar1);
            W8(puVar3 + 4, uVar1);
            W8(puVar3 + 5, cVar2 + 0x20);
            W8(puVar3 + 1, cVar2 + 0x20);
            W8(puVar3 + 0xB, cVar2 + 0x3F);
            W8(puVar3 + 9, cVar2 + 0x3F);
            W16(puVar3 + 6, U16(puVar5 + 6));
            puVar5 = puVar5 + 0xC;
            iVar4 = iVar4 + 1;
            puVar3 = puVar3 + 0xC;
        } while (iVar4 < 2);
        return;
    }
}
