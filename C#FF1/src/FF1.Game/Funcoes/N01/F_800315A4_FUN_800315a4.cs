// PS1 0x800315A4  FUN_800315a4
// Traduzido de: referencia/GAME/800315A4_FUN_800315a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800315A4)]
    public static void FUN_800315a4(uint param_1, uint param_2, uint param_3, uint param_4, short param_5)
    {
        ushort uVar1;
        uint puVar2;   // uint*

        puVar2 = FUN_80030f44();
        if (puVar2 != 0u)
        {
            W32(puVar2, param_1);
            W32(puVar2 + 1 * 4, param_2);
            W32(puVar2 + 2 * 4, param_3);
            W32(puVar2 + 3 * 4, param_4);
            uVar1 = (ushort)rand();
            W16(puVar2 + 4 * 4, (param_5 + ((uVar1 & 0xFF) - 0x80)) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(puVar2 + 6 * 4, (uVar1 & 0x3F) + 0x80);
            uVar1 = (ushort)rand();
            W16(puVar2 + 8 * 4, 0x40 - (uVar1 & 0x3F));
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
