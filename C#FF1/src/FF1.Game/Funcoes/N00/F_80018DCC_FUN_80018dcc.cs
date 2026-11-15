// PS1 0x80018DCC  FUN_80018dcc
// Traduzido de: referencia/GAME/80018DCC_FUN_80018dcc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80018DCC)]
    public static void FUN_80018dcc()
    {
        sbyte cVar1;
        uint pcVar2;   // char*
        uint puVar3;   // byte*

        cVar1 = (sbyte)(U8(U32(0x80093CFC)));
        pcVar2 = U32(0x80093CFC);
        while (true)
        {
            if (cVar1 == 0)
            {
                W32(0x80093CFC, pcVar2);
                return;
            }
            W32(0x80093CFC, pcVar2 + 1);
            if (S8(pcVar2) == 0xD)
            {
                break;
            }
            cVar1 = (sbyte)(U8(U32(0x80093CFC)));
            pcVar2 = U32(0x80093CFC);
        }
        W8(pcVar2, (byte)0);
        puVar3 = U32(0x80093CFC) + 1;
        W8(U32(0x80093CFC), (byte)0);
        W32(0x80093CFC, puVar3);
        return;
    }
}
