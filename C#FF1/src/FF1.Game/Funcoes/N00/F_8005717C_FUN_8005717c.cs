// PS1 0x8005717C  FUN_8005717c
// Traduzido de: referencia/GAME/8005717C_FUN_8005717c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005717C)]
    public static void FUN_8005717c()
    {
        ResetCallback();
        CdInit();
        CdSetDebug(0);
        W32(0x80093CB0, OpenEvent(0xF4000001u, 4, 0x2000, 0u));
        W32(0x80093CB4, OpenEvent(0xF4000001u, 0x8000, 0x2000, 0u));
        W32(0x80093CB8, OpenEvent(0xF4000001u, 0x100, 0x2000, 0u));
        W32(0x80093CBC, OpenEvent(0xF4000001u, 0x2000, 0x2000, 0u));
        W32(0x80093CC0, OpenEvent(0xF0000011u, 4, 0x2000, 0u));
        W32(0x80093CC4, OpenEvent(0xF0000011u, 0x8000, 0x2000, 0u));
        W32(0x80093CC8, OpenEvent(0xF0000011u, 0x100, 0x2000, 0u));
        W32(0x80093CCC, OpenEvent(0xF0000011u, 0x2000, 0x2000, 0u));
        InitCARD(0);
        InitPAD(Enderecos.pad1, 0x22, Enderecos.pad2, 0x22);
        StartCARD();
        _bu_init();
        StartPAD();
        ChangeClearPAD(0);
        ResetGraph(0);
        SetGraphDebug(0);
        EnableEvent((uint)S32(0x80093CB0));
        EnableEvent((uint)S32(0x80093CB4));
        EnableEvent((uint)S32(0x80093CB8));
        EnableEvent((uint)S32(0x80093CBC));
        EnableEvent((uint)S32(0x80093CC0));
        EnableEvent((uint)S32(0x80093CC4));
        EnableEvent((uint)S32(0x80093CC8));
        EnableEvent((uint)S32(0x80093CCC));
        return;
    }
}
