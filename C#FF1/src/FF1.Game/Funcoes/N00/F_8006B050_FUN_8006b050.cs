// PS1 0x8006B050  FUN_8006b050
// Traduzido de: referencia/GAME/8006B050_FUN_8006b050.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B050)]
    public static void FUN_8006b050()
    {
        // Handles dos eventos de cartão gravados em DAT_80093cb0, DAT_80093cb4, DAT_80093cb8,
        // DAT_80093cbc (0xF4000001) e DAT_80093cc0, DAT_80093cc4, DAT_80093cc8, DAT_80093ccc
        // (0xF0000011).
        W32(0x80093CB0, OpenEvent(0xF4000001u, 4, 0x2000, 0u));
        W32(0x80093CB4, OpenEvent(0xF4000001u, 0x8000, 0x2000, 0u));
        W32(0x80093CB8, OpenEvent(0xF4000001u, 0x100, 0x2000, 0u));
        W32(0x80093CBC, OpenEvent(0xF4000001u, 0x2000, 0x2000, 0u));
        W32(0x80093CC0, OpenEvent(0xF0000011u, 4, 0x2000, 0u));
        W32(0x80093CC4, OpenEvent(0xF0000011u, 0x8000, 0x2000, 0u));
        W32(0x80093CC8, OpenEvent(0xF0000011u, 0x100, 0x2000, 0u));
        W32(0x80093CCC, OpenEvent(0xF0000011u, 0x2000, 0x2000, 0u));
        InitCARD(0);
        StartCARD();
        _bu_init();
        ChangeClearPAD(0);
        EnableEvent(U32(0x80093CB0));
        EnableEvent(U32(0x80093CB4));
        EnableEvent(U32(0x80093CB8));
        EnableEvent(U32(0x80093CBC));
        EnableEvent(U32(0x80093CC0));
        EnableEvent(U32(0x80093CC4));
        EnableEvent(U32(0x80093CC8));
        EnableEvent(U32(0x80093CCC));
        return;
    }
}
