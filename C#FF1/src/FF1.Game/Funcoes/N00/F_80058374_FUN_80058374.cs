// PS1 0x80058374  FUN_80058374
// Traduzido de: referencia/GAME/80058374_FUN_80058374.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Removing unreachable block (ram,0x800583e4)
// Aviso do Ghidra: Removing unreachable block (ram,0x800583e8)
// Aviso do Ghidra: Removing unreachable block (ram,0x80058434)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058374)]
    public static void FUN_80058374()
    {
        short sVar1;
        uint puVar2;   // uint*
        sbyte cVar3;
        uint uVar4;
        uint uVar5;
        int iVar6;
        uint uVar7;
        uint puVar8;   // uint*
        uint puVar9;   // uint*
        uint puVar10;   // uint*
        uint puVar11;   // uint*
        uint puVar12;   // uint*

// Assembly: limite do laço em 0x800A87A8 + short(0x8009ADE8 + short(0x800AF440)*2)*0xC (bytes, escala 1).
        sVar1 = S16(0x8009ADE8 + (uint)(S16(0x800AF440) * 2));
        puVar11 = 0x800A8768 + (uint)(sVar1 * 0xC);
        puVar12 = 0x800A8768 + (uint)((S16(0x8009ADF8 + (uint)(S16(0x800AF440) * 2))) * 0xC);
        puVar9 = puVar11;
        puVar2 = puVar12;
        do
        {
            puVar10 = puVar2;
            puVar8 = puVar9;
            uVar4 = U32(puVar8 + 1 * 4);
            uVar5 = U32(puVar8 + 2 * 4);
            uVar7 = U32(puVar8 + 3 * 4);
            W32(puVar10, U32(puVar8));
            W32(puVar10 + 1 * 4, uVar4);
            W32(puVar10 + 2 * 4, uVar5);
            W32(puVar10 + 3 * 4, uVar7);
            puVar9 = puVar8 + 4 * 4;
            puVar2 = puVar10 + 4 * 4;
        } while (puVar9 != (0x800A87A8 + (uint)(sVar1 * 0xC)));
        uVar4 = U32(puVar8 + 5 * 4);
        W32(puVar10 + 4 * 4, U32(puVar9));
        W32(puVar10 + 5 * 4, uVar4);
        iVar6 = 0;
        do
        {
            uVar4 = (uint)S32(0x80094794);
            if (iVar6 < 3)
            {
                uVar4 = (uint)S32(0x80094674);
            }
            cVar3 = (sbyte)(((sbyte)(U16(0x800945D8 + (uint)(iVar6 * 2)))) + ((sbyte)uVar4));
            W8((uint)(((int)puVar11) + 5), cVar3);
            W8((uint)(((int)puVar11) + 1), cVar3);
            W8((uint)(((int)puVar11) + 0xB), cVar3 + 0x1F);
            W8((uint)(((int)puVar11) + 9), cVar3 + 0x1F);
            W8((uint)(((int)puVar12) + 5), cVar3 + 0x20);
            W8((uint)(((int)puVar12) + 1), cVar3 + 0x20);
            W8((uint)(((int)puVar12) + 0xB), cVar3 + 0x3F);
            W8((uint)(((int)puVar12) + 9), cVar3 + 0x3F);
            iVar6 = iVar6 + 1;
            puVar11 = puVar11 + 3 * 4;
            puVar12 = puVar12 + 3 * 4;
        } while (iVar6 < 6);
        return;
    }
}
