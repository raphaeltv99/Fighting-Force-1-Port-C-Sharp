// PS1 0x80039578  FUN_80039578
// Traduzido de: referencia/GAME/80039578_FUN_80039578.c
// Carrega os modelos do estagio 1, os quatro personagens (HAWK/MACE/SMASHER/ALANA,
// ADT destino 0..3 e ACH area 0..3), fixa os limites de camera 0x800B4340/0x800B4348/
// 0x800B4434/0x800B443C, grava 0x226 em 0x800941C0/0x800942CC e carrega as texturas CCT.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80039578)]
    public static void FUN_80039578()
    {
        FUN_80061448(0x43, U32(0x80094844));
        W32(0x80094844, U32(0x80094844) + U32(0x800947D0));
        FUN_8005ff2c(0x800904D0u, 0x35c, 0);
        FUN_8005ff2c(0x800904DCu, 0x6a, 0);
        FUN_8005ff2c(0x8008E564u, 0x38, 7);
        FUN_8005ff2c(0x8008E57Cu, 0x3b, 7);
        FUN_8005ff2c(0x8008E58Cu, 0x46, 7);
        FUN_8005ff2c(0x8008E5FCu, 0x3c, 7);
        FUN_8005ff2c(0x8008E60Cu, 0x266, 7);
        FUN_8005ff2c(0x8008E618u, 0x267, 7);
        FUN_8005ff2c(0x8008E624u, 0x3d, 7);
        FUN_8005ff2c(0x8008E630u, 0x26a, 7);
        FUN_8005ff2c(0x8008E63Cu, 0x26b, 7);
        FUN_8005ff2c(0x8008E648u, 0x26c, 7);
        FUN_8005ff2c(0x8008E654u, 0x26d, 7);
        FUN_8005ff2c(0x8008E660u, 0x26e, 7);
        FUN_8005ff2c(0x8008E66Cu, 0x26f, 7);
        FUN_8005ff2c(0x8008E678u, 0x270, 7);
        FUN_8005ff2c(0x8008E684u, 0x271, 7);
        FUN_8005ff2c(0x8008E690u, 0x1d0, 7);
        FUN_8005ff2c(0x8008E6A0u, 0x397, 0);
        FUN_8005ff2c(0x8008E6BCu, 0x5e, 0x46);
        FUN_8005ff2c(0x8008E6F8u, 0x5d, 0x46);
        FUN_8005ff2c(0x8008E720u, 0x6c, 0x46);
        FUN_8005ff2c(0x8008E7C0u, 0x54, 0x46);
        FUN_8005ff2c(0x8008E7CCu, 0x4e, 0x46);
        FUN_8005ff2c(0x8008E7D8u, 0x4f, 0x46);
        FUN_8005ff2c(0x8008E7E4u, 0x50, 0x46);
        FUN_8005ff2c(0x8008E7ECu, 0x51, 0x46);
        FUN_8005ff2c(0x8008E7F8u, 0x52, 0x46);
        FUN_8005ff2c(0x8008E808u, 0x53, 0x46);
        FUN_8005ff2c(0x8008E894u, 0x273, 0x46);
        FUN_8005ff2c(0x8008E8C4u, 0x20e, 0x46);
        FUN_8005ff2c(0x8008E8E4u, 0x276, 0x46);
        FUN_8005ff2c(0x8008E8F4u, 0x279, 0x46);
        FUN_8005ff2c(0x8008E904u, 0x281, 0x46);
        FUN_8005ff2c(0x8008E914u, 0x71, 0x46);
        FUN_8005ff2c(0x8008E924u, 0x72, 0x46);
        FUN_8005ff2c(0x8008E930u, 0x73, 0x46);
        FUN_8005ff2c(0x8008E93Cu, 0x74, 0x46);
        FUN_8005ff2c(0x8008E948u, 0x75, 0x46);
        FUN_8005ff2c(0x8008ED34u, 0x76, 0x46);
        FUN_8005ff2c(0x8008EED4u, 0x234, 0x47);
        FUN_8005ff2c(0x8008FC88u, 0x342, 8);
        FUN_8001721c(0x800904ECu, 0);
        FUN_8001721c(0x800904F8u, 1);
        FUN_8001721c(0x80090504u, 2);
        FUN_8001721c(0x80090510u, 3);
        FUN_80060110(0x8009051Cu, 0, 0x24);
        FUN_80060110(0x80090528u, 1, 0x25);
        FUN_80060110(0x80090534u, 2, 0x26);
        FUN_80060110(0x80090540u, 3, 0x27);
        W32(0x800B4340, 0xFA000000u);
        W32(0x800B4348, 0xF2680000u);
        W32(0x800B4434, 0xFA180000u);
        W32(0x800B443C, 0xF1B00000u);
        W32(0x800941C0, 0x226u);
        W32(0x800942CC, 0x226u);
        W32(0x80094348, (uint)FUN_800611f8(0x8009054Cu));
        W32(0x8009434C, (uint)FUN_800611f8(0x80090558u));
        return;
    }
}
