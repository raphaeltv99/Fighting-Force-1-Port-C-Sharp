// PS1 0x8003100C  FUN_8003100c
// Traduzido de: referencia/GAME/8003100C_FUN_8003100c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003100C)]
    public static void FUN_8003100c(uint param_1, uint param_2, uint param_3, short param_4)
    {
        ushort uVar1;
        uint puVar2;   // uint*

        puVar2 = FUN_80030f44();
        if (puVar2 != 0u)
        {
            W32(puVar2, 0u);
            W32(puVar2 + 1 * 4, param_1);
            W32(puVar2 + 2 * 4, param_2);
            W32(puVar2 + 3 * 4, param_3);
            uVar1 = (ushort)rand();
            W16(puVar2 + 4 * 4, (param_4 + ((uVar1 & 0xFF) - 0x80)) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(puVar2 + 8 * 4, (uVar1 & 0x1F) + 0x10);
            uVar1 = (ushort)rand();
            W16(puVar2 + 6 * 4, (uVar1 & 0x1F) + 0x40);
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
