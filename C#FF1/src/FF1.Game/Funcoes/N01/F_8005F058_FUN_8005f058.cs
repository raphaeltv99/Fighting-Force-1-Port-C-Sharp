// PS1 0x8005F058  FUN_8005f058
// Traduzido de: referencia/GAME/8005F058_FUN_8005f058.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: g_attract_mode (0x80093d08), DAT_80093d0c, DAT_80093d10 e DAT_80093d14.
// DAT_80093d0c guarda o ponteiro do vetor; *DAT_80093d0c é lido como word (lw 0x0(v0)
// em 8005F098), por isso o tradutor assumiu elemento de 4 bytes — confirmado.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F058)]
    public static void FUN_8005f058(uint param_1)   // param_1: uint*
    {
        uint uVar1;

        W32(Enderecos.g_attract_mode, 1u);
        W32(0x80093D0C, param_1);
        uVar1 = FUN_8005f050(U32(param_1 + 1 * 4));
        srand(uVar1);
        W32(0x80093D10, FUN_8005f050(U32(U32(0x80093D0C))));
        W32(0x80093D14, 1u);
        return;
    }
}
