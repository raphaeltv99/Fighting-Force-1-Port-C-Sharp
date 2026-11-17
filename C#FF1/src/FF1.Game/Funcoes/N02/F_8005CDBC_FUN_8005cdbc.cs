// PS1 0x8005CDBC  FUN_8005cdbc
// Traduzido de: referencia/GAME/8005CDBC_FUN_8005cdbc.c
// Moldura original de 72 bytes (addiu sp,sp,-72): auStack_38 em sp+0x10 e auStack_28 em sp+0x20.
// local_2c (sw 0x1c(sp)) e o quarto slot escrito por FUN_800120bc em auStack_38; local_1c
// (sw 0x2c(sp)) e o quarto slot de auStack_28.
// O quarto argumento de FUN_8006a1b4 (0x98, em a3) vai num registrador e a versao portada
// declara 3 parametros.
// Globais: 0x8008D4A4, 0x8008D4A8, 0x8008D4AC, 0x8008D4BC e 0x8009AD9C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005CDBC)]
    public static void FUN_8005cdbc(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x48);
        uint p1 = quadro.Endereco + 0x10;
        uint p2 = quadro.Endereco + 0x20;

        FUN_80010040();
        FUN_800100c4(S32(param_1 + 4) - S32(0x8008D4A4), S32(param_1 + 8) - S32(0x8008D4A8),
            S32(param_1 + 0xC) - S32(0x8008D4AC));
        FUN_800120bc(0u, 0, 0u, p1);
        FUN_800120bc((uint)(int)S16(param_1 + 0x10), (int)S16(param_1 + 0x12),
            (uint)(int)S16(param_1 + 0x14), p2);
        W32(0x8008D4BC, 0x2C303040);
        W32(p1 + 0xC, 0x80);
        W32(p2 + 0xC, 0x100);
        FUN_8006a1b4(p2, p1, (int)S16(0x8009AD9Cu + (uint)(S16(param_1 + 0x16) * 2)));
        W32(0x8008D4BC, 0x2C181820);
        W32(p1 + 0xC, 0xB0);
        W32(p2 + 0xC, 0x150);
        FUN_8006a1b4(p2, p1, (int)S16(0x8009AD9Cu + (uint)(S16(param_1 + 0x16) * 2)));
        FUN_80010028();
        return;
    }
}
