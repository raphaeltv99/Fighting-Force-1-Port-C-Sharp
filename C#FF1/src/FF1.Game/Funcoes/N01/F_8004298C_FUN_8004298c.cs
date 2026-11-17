// PS1 0x8004298C  FUN_8004298c
// Traduzido de: referencia/GAME/8004298C_FUN_8004298c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C usa operador vírgula dentro do if; iVar1 só serve à própria condição, então o curto-circuito
// vira "&&" com a chamada direta (FUN_800473b0 devolve bool no porte).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004298C)]
    public static void FUN_8004298c()
    {
        if ((S32(0x80093D60) < 3) && FUN_800473b0(0x4300000))
        {
            W32(0x80093D60, 3u);
            W16((uint)(S32(0x800941D4) + 0xC), (ushort)3);
            W32(0x80094338, 0x25Fu);
        }
        return;
    }
}
