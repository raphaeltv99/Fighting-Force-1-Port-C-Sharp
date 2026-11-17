// PS1 0x80032A48  FUN_80032a48
// Traduzido de: referencia/GAME/80032A48_FUN_80032a48.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80032A48)]
    public static void FUN_80032a48(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        short sVar1;

        sVar1 = (short)FUN_8001614c(S16((uint)(param_1 + 6)), S16((uint)(param_1 + 0xE)),
            S16(0x800B4340 + 2), S16(0x800B4348 + 2));   // DAT_800b4340._2_2_ / DAT_800b4348._2_2_
        W16((uint)(param_1 + 0x10), sVar1);
        FUN_8001033c(sVar1);
        FUN_80032818(param_1);
        return;
    }
}
