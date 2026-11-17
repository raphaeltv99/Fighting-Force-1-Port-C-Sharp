// PS1 0x8003124C  FUN_8003124c
// Traduzido de: referencia/GAME/8003124C_FUN_8003124c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003124C)]
    public static void FUN_8003124c(int param_1, uint param_2, uint param_3, uint param_4, short param_5)
    {
        ushort uVar1;
        uint puVar2;   // uint*

        puVar2 = FUN_80030f44();
        if (puVar2 != 0u)
        {
            if ((U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))) == 0x35)
            {
                W32(puVar2, 1u);
            }
            else
            {
                W32(puVar2, 0u);
            }
            W32(puVar2 + 1 * 4, param_2);
            W32(puVar2 + 2 * 4, param_3);
            W32(puVar2 + 3 * 4, param_4);
            uVar1 = (ushort)rand();
            W16(puVar2 + 4 * 4, ((param_5 + (uVar1 & 0x1FF)) + 0x300) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(puVar2 + 8 * 4, (uVar1 & 0xF) + 0xC);
            uVar1 = (ushort)rand();
            W16(puVar2 + 6 * 4, (uVar1 & 0xF) + 0x20);
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
