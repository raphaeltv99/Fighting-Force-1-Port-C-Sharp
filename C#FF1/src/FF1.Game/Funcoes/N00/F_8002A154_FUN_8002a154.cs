// PS1 0x8002A154  FUN_8002a154
// Traduzido de: referencia/GAME/8002A154_FUN_8002a154.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A154)]
    public static void FUN_8002a154()
    {
        W16((uint)(S32(0x800947C8) + 0x1C), (ushort)1);
        return;
    }
}
