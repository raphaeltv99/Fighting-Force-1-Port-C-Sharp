// PS1 0x800378C4  FUN_800378c4
// Traduzido de: referencia/GAME/800378C4_FUN_800378c4.c
// Conjunto do estagio: abre a area 0x62, troca "DUMMY.DAT" (0x8008E53C) em 0x800947F0 e chama
// FUN_8001433c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800378C4)]
    public static void FUN_800378c4()
    {
        FUN_80061448(0x62, U32(0x800947F0u));
        W32(0x800947F0u, (uint)FUN_800611f8(0x8008E53Cu));
        FUN_8001433c();
        return;
    }
}
