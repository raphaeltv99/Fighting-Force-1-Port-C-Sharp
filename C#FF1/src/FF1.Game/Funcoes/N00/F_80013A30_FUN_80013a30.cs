// PS1 0x80013A30  FUN_80013a30
// Traduzido de: referencia/GAME/80013A30_FUN_80013a30.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013A30)]
    public static void FUN_80013a30()
    {
        uint puVar1;   // uint*
        uint puVar2;   // uint*
        uint puVar3;   // uint*
        uint puVar4;   // uint*
        int iVar5;

        W32(0x800947F0, 0x116000u);
        iVar5 = 0;
        puVar4 = 0x800ADC70u;
        puVar3 = 0x800AEA08u;
        puVar2 = 0x800AE0F8u;
        puVar1 = 0x800AE580u;
        do
        {
            W32(puVar1, 0u);
            W32(puVar2, 0u);
            W32(puVar3, 0u);
            W32(puVar4, 0u);
            puVar4 = puVar4 + 1 * 4;
            puVar3 = puVar3 + 1 * 4;
            puVar2 = puVar2 + 1 * 4;
            iVar5 = iVar5 + 1;
            puVar1 = puVar1 + 1 * 4;
        } while (iVar5 < 0x121);
        return;
    }
}
