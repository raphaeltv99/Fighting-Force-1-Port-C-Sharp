// PS1 0x8003EF78  FUN_8003ef78
// Traduzido de: referencia/GAME/8003EF78_FUN_8003ef78.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003EF78)]
    public static void FUN_8003ef78()
    {
        W32(0x800BC430, 0x8003FDCCu);
        W32(0x800BC598, 0x8003F9C0u);
        W32(0x800BC514, 0x8003F410u);
        W32(0x800BCBAC, 0x8003F088u);
        W32(0x800BCBB0, 0x8003F388u);
        W32(0x800979A4, 0x8003EE7Cu);
        W16(0x800A755E, (ushort)0xFB6B);
        return;
    }
}
