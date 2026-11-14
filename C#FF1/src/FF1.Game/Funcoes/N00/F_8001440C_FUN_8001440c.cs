// PS1 0x8001440C  FUN_8001440c
// Traduzido de: referencia/GAME/8001440C_FUN_8001440c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001440C)]
    public static void FUN_8001440c()
    {
        if (S16(0x800B434C) != -1)
        {
            Despacho.Chamar(U32(0x8007A0CC + (uint)(S16(0x800B434C) * 4)));
        }
        if ((S32(0x800940B0) == 2) && (S16(0x800B4440) != -1))
        {
            Despacho.Chamar(U32(0x8007A0CC + (uint)(S16(0x800B4440) * 4)));
        }
        return;
    }
}
