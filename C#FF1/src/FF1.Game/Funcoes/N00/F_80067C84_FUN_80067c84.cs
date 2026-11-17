// PS1 0x80067C84  FUN_80067c84
// Traduzido de: referencia/GAME/80067C84_FUN_80067c84.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067C84)]
    public static void FUN_80067c84()
    {
        uint puVar1;   // uint*
        uint puVar2;   // uint*
        uint uVar3;
        uint uVar4;
        uint uVar5;
        uint puVar6;   // uint*
        uint puVar7;   // uint*

        // 80067CFC-80067D38: loop de 7 blocos de 16 bytes de 0x80093E28 ate 0x80093E98,
        // e depois os 2 ultimos words (DAT_80093e98 e 0x80093E9C) em 0x000E2FDC/0x000E2FE0
        // (DAT_000e2f6c e o inicio do bloco copiado em 0x000E2F6C).
        // lbu em DAT_80093d38/DAT_80093d3a: so o byte baixo do word e copiado.
        W32(0x000E2F60, S32(0x80093D6C));
        W8(0x000E2F65, U8(Enderecos.g_difficulty));
        W8(0x000E2F66, U8(0x80094480));
        W8(0x000E2F67, U8(0x80094481));
        W8(0x000E2F68, U8(0x80093D38));
        W8(0x000E2F69, U8(0x80093D3A));
        puVar1 = 0x80093E28u;
        puVar2 = 0xE2F6Cu;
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
        } while ((puVar6 + 4 * 4) != 0x80093E98u);
        uVar3 = U32(puVar6 + 5 * 4);
        W32(puVar7 + 4 * 4, U32(0x80093E98));
        W32(puVar7 + 5 * 4, uVar3);
        return;
    }
}
