// PS1 0x80013C8C  FUN_80013c8c
// Traduzido de: referencia/GAME/80013C8C_FUN_80013c8c.c
// Trajes: "SUIT.ACH" (0x8008D58C) area 5 com 0x29, "AFROSUIT.ACH" (0x8008D598) area 6,
// "BALDSUIT.ACH" (0x8008D5A8) area 7 (todas com 0x29). Reinicia os seis slots de
// 0x800990F0..0x80099100 a partir de 0x800990EC e os tres de 0x80081740..0x80081748
// a partir de 0x80081734..0x8008173C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013C8C)]
    public static void FUN_80013c8c()
    {
        FUN_80060110(0x8008D58Cu, 5, 0x29);
        FUN_80060110(0x8008D598u, 6, 0x29);
        FUN_80060110(0x8008D5A8u, 7, 0x29);
        W32(0x800990F0, U32(0x800990EC));
        W32(0x800990F4, U32(0x800990EC));
        W32(0x80081740, U32(0x80081734));
        W32(0x80081744, U32(0x80081738));
        W32(0x80081748, U32(0x8008173C));
        W32(0x800990F8, U32(0x800990EC));
        W32(0x800990FC, U32(0x800990EC));
        W32(0x80099100, U32(0x800990EC));
        return;
    }
}
