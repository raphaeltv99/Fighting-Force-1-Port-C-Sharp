// PS1 0x800523C8  FUN_800523c8
// Traduzido de: referencia/GAME/800523C8_FUN_800523c8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// FUN_80051e14(s_WHY_NOT_80092918, FUN_80050d98): a string "WHY NOT" está em 0x80092918 e o
// argumento função é o endereço de FUN_80050d98 (0x80050D98).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800523C8)]
    public static void FUN_800523c8()
    {
        FUN_80051e14(0x80092918u, 0x80050D98u);
        return;
    }
}
