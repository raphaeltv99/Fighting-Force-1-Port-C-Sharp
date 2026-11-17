// PS1 0x80067BAC  FUN_80067bac
// Traduzido de: referencia/GAME/80067BAC_FUN_80067bac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067BAC)]
    public static void FUN_80067bac()
    {
        uint puVar1;   // uint*
        uint puVar2;   // uint*
        uint uVar3;
        uint uVar4;
        uint uVar5;
        uint puVar6;   // uint*
        uint puVar7;   // uint*

        // Loop de 7 blocos de 16 bytes de 0x000E2F6C ate 0xE2FDC; no fim copia os 2 words
        // em 0x000E2FDC/0x000E2FE0 (uRam000e2fdc = word sem tipo em 0x000E2FDC, lido com lw).
        // uRam000e2fdc nao casa com o padrao de nomes do conferidor: a leitura U32(0x000E2FDC)
        // acusa "leitura do C# sem par" (falso positivo ja registrado em docs/06_LOTES_PARALELOS.md,
        // linha do 80045BE4 com uRam800af310).
        W32(0x80093D6C, S32(0x000E2F60));
        W8(Enderecos.g_difficulty, U8(0x000E2F65));
        W8(0x80094480, U8(0x000E2F66));
        W8(0x80094481, U8(0x000E2F67));
        W16(0x80093D38, (short)U8(0x000E2F68));
        W16(0x80093D3A, (short)U8(0x000E2F69));
        puVar1 = 0xE2F6Cu;
        puVar2 = 0x80093E28u;
        do
        {
            puVar7 = puVar2;
            puVar6 = puVar1;
            uVar3 = U32(puVar6 + 1 * 4);
            uVar4 = U32(puVar6 + 2 * 4);
            uVar5 = U32(puVar6 + 3 * 4);
            W32(puVar7, U32(puVar6));
            W32(puVar7 + 1 * 4, uVar3);
            W32(puVar7 + 2 * 4, uVar4);
            W32(puVar7 + 3 * 4, uVar5);
            puVar1 = puVar6 + 4 * 4;
            puVar2 = puVar7 + 4 * 4;
        } while ((puVar6 + 4 * 4) != 0xE2FDCu);
        uVar3 = U32(puVar6 + 5 * 4);
        W32(puVar7 + 4 * 4, U32(0x000E2FDC));
        W32(puVar7 + 5 * 4, uVar3);
        return;
    }
}
