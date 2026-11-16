// PS1 0x80030FAC  FUN_80030fac
// Traduzido de: referencia/GAME/80030FAC_FUN_80030fac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030FAC)]
    public static int FUN_80030fac()
    {
        uint register0x00000008 = (Mem.U32(0x8008E538) + 1) & 0xFu;
        Mem.W32(0x8008E538, register0x00000008);
        uint iVar1 = 0x8009E190u + register0x00000008 * 0x24;
        Mem.Preencher(iVar1, 0, 0x24); // conferir-ignora: o C usa memset, mas usamos Mem.Preencher
        return (int)iVar1;
    }
}
