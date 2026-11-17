// PS1 0x8005205C  FUN_8005205c
// Traduzido de: referencia/GAME/8005205C_FUN_8005205c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005205C)]
    public static void FUN_8005205c(uint param_1, byte param_2, uint param_3, uint param_4)   // param_3: byte*, param_4: byte*
    {
        W32(0x800927F4, param_4);
        W32(0x800927F8, param_3);
        strcpy(0x80094848u, param_1);
        W8(0x800927FC, param_2);
        W32(0x800927EC, 0x800520ACu);
        return;
    }
}
