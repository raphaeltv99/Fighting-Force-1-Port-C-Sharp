// PS1 0x800313FC  FUN_800313fc
// Traduzido de: referencia/GAME/800313FC_FUN_800313fc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800313FC)]
    public static void FUN_800313fc(int param_1, uint param_2, int param_3)
    {
        ushort uVar1;
        ushort uVar2;
        uint puVar3;   // uint*
        uint uVar4;
        uint uVar5;
        int iVar6;

        iVar6 = 0;
        do
        {
            puVar3 = FUN_80030f44();
            if (puVar3 != 0u)
            {
                W32(puVar3, 0x381u);
                uVar4 = rand();
                uVar5 = rand();
                W32(puVar3 + 1 * 4, (uint)param_1 + ((uint)((int)((short)(U16(0x800802D0 + (uVar4 & 0x7FFu) * 2)))) * (uVar5 & 0xFFu)));
                W32(puVar3 + 3 * 4, (uint)param_3 - ((uint)((int)((short)(U16(0x800806D0 + (uVar4 & 0x7FFu) * 2)))) * (uVar5 & 0xFFu)));
                W32(puVar3 + 2 * 4, param_2);
                uVar1 = (ushort)rand();
                W16(puVar3 + 4 * 4, uVar1);
                uVar1 = (ushort)rand();
                W16((uint)(((int)puVar3) + 0x12), uVar1);
                uVar1 = (ushort)rand();
                W16(puVar3 + 5 * 4, uVar1);
                uVar2 = (ushort)rand();
                W16(puVar3 + 8 * 4, uVar2 & 0xF);
            }
            iVar6 = iVar6 + 1;
        } while (iVar6 < 8);
        return;
    }
}
