// PS1 0x80011C60  FUN_80011c60
// Traduzido de: referencia/GAME/80011C60_FUN_80011c60.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011C60)]
    public static void FUN_80011c60()
    {
        W32(0x8008D494, 0x1F8003C0u);
        W32(0x1F8003C0, 0x1000u);
        W32(0x1F8003C4, 0u);
        W32(0x1F8003C8, 0x1000u);
        W32(0x1F8003CC, 0u);
        W32(0x1F8003D0, 0x1000u);
        W32(0x1F8003D4, 0u);
        W32(0x1F8003D8, 0u);
        W32(0x1F8003DC, 0u);
        FUN_800101cc(U16(0x8008D492));
        FUN_8001033c(U16(0x8008D490));
        return;
    }
}
