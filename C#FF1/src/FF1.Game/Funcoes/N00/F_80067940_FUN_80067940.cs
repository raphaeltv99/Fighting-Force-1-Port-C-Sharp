// PS1 0x80067940  FUN_80067940
// Traduzido de: referencia/GAME/80067940_FUN_80067940.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067940)]
    public static void FUN_80067940()
    {
        ushort uVar1;
        int iVar2;
        uint uVar3;
        uint uVar4;
        uint puVar5;   // ushort*
        uint uVar6;
        uint puVar7;   // uint*
        int iVar8;
        uint puVar9;   // ushort*
        int iVar10;

        // PCcreat/PCclose do FF1.Psx não têm parâmetros (stubs da plataforma); o original chama
        // PCcreat(s_FIGHT001_TGA_80093bb8, 0) e PCclose(s1).
        // s_FIGHT001_TGA_80093bb8 = "FIGHT001.TGA" em 0x80093BB8; cabeçalho TGA escrito a partir
        // de DAT_80093bc8 (0x80093BC8), 0x12 bytes.
        iVar2 = PCcreat();
        if (iVar2 != 0)
        {
            PCwrite((uint)iVar2, -0x7FF6C438, 0x12u);
            iVar10 = 0;
            do
            {
                DrawSync(0);
                W16(0x80093BDE, 0xF0 - ((short)iVar10));
                StoreImage(0x80093BDCu, (uint)S32(0x800947F0));
                DrawSync(0);
                iVar8 = 0;
                puVar5 = (uint)S32(0x800947F0);
                do
                {
                    uVar1 = U16(puVar5);
                    W16(puVar5, (uint)(((uVar1 & 0x1F) * 0x400) + (uVar1 & 0x3E0)) + ((uint)(((short)uVar1) >> 0xA) & 0x1Fu));
                    iVar8 = iVar8 + 1;
                    puVar5 = puVar5 + 1 * 2;
                } while (iVar8 < 0x1400);
                iVar8 = 0;
                do
                {
                    // Assembly: destino = DAT_80094844 + iVar8*0x280; origem = DAT_800947f0 +
                    // (0xF - iVar8)*0x140 ushorts (0x280 bytes); fim = origem + 0x140 ushorts.
                    puVar7 = (uint)((iVar8 * 0x280) + S32(0x80094844));
                    puVar5 = (uint)(S32(0x800947F0) + ((0xF - iVar8) * 0x140 * 2));
                    puVar9 = puVar5 + 0x140 * 2;
                    if (((puVar5 | puVar7) & 3u) == 0u)
                    {
                        do
                        {
                            uVar3 = U32(puVar5 + 2 * 2);
                            uVar4 = U32(puVar5 + 4 * 2);
                            uVar6 = U32(puVar5 + 6 * 2);
                            W32(puVar7, U32(puVar5));
                            W32(puVar7 + 1 * 4, uVar3);
                            W32(puVar7 + 2 * 4, uVar4);
                            W32(puVar7 + 3 * 4, uVar6);
                            puVar5 = puVar5 + 8 * 2;
                            puVar7 = puVar7 + 4 * 4;
                        } while (puVar5 != puVar9);
                    }
                    else
                    {
                        do
                        {
                            uVar3 = U32(puVar5 + 2 * 2);
                            uVar4 = U32(puVar5 + 4 * 2);
                            uVar6 = U32(puVar5 + 6 * 2);
                            W32(puVar7, U32(puVar5));
                            W32(puVar7 + 1 * 4, uVar3);
                            W32(puVar7 + 2 * 4, uVar4);
                            W32(puVar7 + 3 * 4, uVar6);
                            puVar5 = puVar5 + 8 * 2;
                            puVar7 = puVar7 + 4 * 4;
                        } while (puVar5 != puVar9);
                    }
                    iVar8 = iVar8 + 1;
                } while (iVar8 < 0x10);
                PCwrite((uint)iVar2, S32(0x80094844), 0x2800u);
                iVar10 = iVar10 + 0x10;
            } while (iVar10 < 0x100);
            PCclose();
            // Dígitos do nome: s_FIGHT001_TGA_80093bb8[7] = 0x80093BBF, [6] = 0x80093BBE e
            // [5] = 0x80093BBD; o teste do C é ('9' < digito), com '9' = 0x39.
            W8(0x80093BBF, U8(0x80093BBF) + 1);
            if (0x39 < U8(0x80093BBF))
            {
                W8(0x80093BBF, 0x30);
                W8(0x80093BBE, U8(0x80093BBE) + 1);
                if (0x39 < U8(0x80093BBE))
                {
                    W8(0x80093BBE, 0x30);
                    W8(0x80093BBD, U8(0x80093BBD) + 1);
                }
            }
        }
        return;
    }
}
