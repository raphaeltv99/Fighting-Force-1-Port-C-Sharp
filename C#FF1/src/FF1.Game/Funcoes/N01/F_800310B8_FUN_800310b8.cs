// PS1 0x800310B8  FUN_800310b8
// Traduzido de: referencia/GAME/800310B8_FUN_800310b8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O "+0x300" do .c vem de `addiu s1, a3, 1024` no delay slot do jal (0x800310E4) mais o
// `addiu v0, v0, 0xff00` (-0x100) de 0x8003110C; confere com o assembly.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800310B8)]
    public static void FUN_800310b8(uint param_1, uint param_2, uint param_3, short param_4)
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
            W16(puVar2 + 4 * 4, ((param_4 + (uVar1 & 0x1FF)) + 0x300) & 0x7FF);
            uVar1 = (ushort)rand();
            W16(puVar2 + 8 * 4, (uVar1 & 0xF) + 0xC);
            uVar1 = (ushort)rand();
            W16(puVar2 + 6 * 4, (uVar1 & 0xF) + 0x20);
            W16((uint)(((int)puVar2) + 0x1A), (ushort)0);
        }
        return;
    }
}
