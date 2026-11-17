// PS1 0x80031EB4  FUN_80031eb4
// Traduzido de: referencia/GAME/80031EB4_FUN_80031eb4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031EB4)]
    public static void FUN_80031eb4(uint param_1, uint param_2, uint param_3, uint param_4, short param_5)
    {
        ushort uVar1;
        uint puVar2;   // uint*

        puVar2 = FUN_800165ec();
        if (puVar2 != 0u)
        {
            uVar1 = (ushort)rand();
            W32(puVar2, param_1);
            W32(puVar2 + 1 * 4, param_2);
            W32(puVar2 + 2 * 4, param_3);
            W32(puVar2 + 3 * 4, param_4);
            W16(puVar2 + 4 * 4, (param_5 + -0x1000) + (uVar1 & 0x1FFF));
            W16((uint)(((int)puVar2) + 0x12), (ushort)0);
            W16(puVar2 + 5 * 4, (ushort)0);
            W16(puVar2 + 6 * 4, (ushort)0x80);
            W16(puVar2 + 8 * 4, (ushort)0x40);
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0x1980);
        }
        return;
    }
}
