// PS1 0x80031164  FUN_80031164
// Traduzido de: referencia/GAME/80031164_FUN_80031164.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031164)]
    public static void FUN_80031164(int param_1, uint param_2, uint param_3, uint param_4, short param_5)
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
            W16(puVar2 + 4 * 4, (param_5 + ((uVar1 & 0xFF) - 0x80)) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(puVar2 + 8 * 4, (uVar1 & 0x1F) + 0x10);
            uVar1 = (ushort)rand();
            W16(puVar2 + 6 * 4, (uVar1 & 0x1F) + 0x40);
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
