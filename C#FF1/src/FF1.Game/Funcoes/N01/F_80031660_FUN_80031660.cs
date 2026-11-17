// PS1 0x80031660  FUN_80031660
// Traduzido de: referencia/GAME/80031660_FUN_80031660.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031660)]
    public static void FUN_80031660(uint param_1, uint param_2, uint param_3, short param_4)
    {
        ushort uVar1;
        uint puVar2;   // uint*

        puVar2 = FUN_80030f44();
        if (puVar2 != 0u)
        {
            W32(puVar2, 0x247u);
            W32(puVar2 + 1 * 4, param_1);
            W32(puVar2 + 2 * 4, param_2);
            W32(puVar2 + 3 * 4, param_3);
            uVar1 = (ushort)rand();
            W16(puVar2 + 4 * 4, (param_4 + ((uVar1 & 0x1FF) - 0x100)) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(puVar2 + 6 * 4, (uVar1 & 0x1F) + 0x20);
            uVar1 = (ushort)rand();
            W16(puVar2 + 8 * 4, 0x20 - (uVar1 & 0x1F));
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
