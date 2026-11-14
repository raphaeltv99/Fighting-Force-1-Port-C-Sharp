// PS1 0x80014498  reset_game_vars   (fonte do nome: scripts/ff1-addr.lua)
// Traduzido de: referencia/GAME/80014498_reset_game_vars.c
// Percorre os 8 primeiros personagens (blocos de 0xF4 a partir de 0x800B4318). puVar1 começa em
// base + 0x9D, então os deslocamentos negativos caem nos campos +0x34, +0x42, +0x44, +0x46, +0x48.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014498)]
    public static void reset_game_vars()
    {
        uint puVar1;   // undefined1* (ponteiro de 1 byte): somas já em bytes
        int iVar2;

        iVar2 = 0;
        puVar1 = 0x800B43B5;                        // &DAT_800b43b5
        W32(0x80094034, 0);                         // undefined4
        W32(0x80094030, 0);
        W32(0x800941B4, 50000);
        W32(0x800941B0, 50000);
        W32(0x80093D64, 0);
        do
        {
            if (S16(puVar1 - 0x69) != -1)           // *(short *)(puVar1 + -0x69)
            {
                W16(puVar1 - 0x59, 0x17C);          // *(undefined2 *)(puVar1 + -0x59) = 0x17c
                W16(puVar1 - 0x57, 0x17C);
                W16(puVar1 - 0x5B, 0x17C);
                W16(puVar1 - 0x55, 0x180);
                W8(puVar1 + 2, 0);                  // puVar1[2] = 0
                W8(puVar1 + 1, 0);
                W8(puVar1, 0);                      // *puVar1 = 0
            }
            iVar2 = iVar2 + 1;
            puVar1 = puVar1 + 0xF4;                 // +0xf4 bytes (ponteiro de 1 byte)
        } while (iVar2 < 8);
        W32(0x80093E1C, 4);
        W32(0x80093F38, 0);
        W32(0x80093F3C, 0);
        return;
    }
}
