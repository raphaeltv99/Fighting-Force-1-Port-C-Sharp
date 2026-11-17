// PS1 0x80056840  FUN_80056840
// Traduzido de: referencia/GAME/80056840_FUN_80056840.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056840)]
    public static void FUN_80056840(uint param_1, int param_2)
    {
        ushort uVar1;
        uint piVar2;   // int*

        piVar2 = (uint)FUN_80056640();
        param_2 = param_2 * 0x600;
        if (param_2 < 0)
        {
            param_2 = param_2 + 0x3FF;
        }
        W32(piVar2, 1 << (int)(param_1 & 0x1Fu));
        uVar1 = (ushort)(((short)(param_2 >> 0xA)) - 0x600);
        W32(piVar2 + 1 * 4, 0x20u);
        W16((uint)(((int)piVar2) + 0x16), ((uVar1 * 2) & 0xFF00) + (uVar1 & 0x7F));
        SpuSetVoiceAttr(piVar2);
        return;
    }
}
