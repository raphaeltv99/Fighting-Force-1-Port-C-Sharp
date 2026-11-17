// PS1 0x8006C6E8  FUN_8006c6e8
// Traduzido de: referencia/GAME/8006C6E8_FUN_8006c6e8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Loop: lhu a0,0(s0) (compara com 0); a1 do callee recebe a0 zero-estendido.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006C6E8)]
    public static void FUN_8006c6e8(uint param_1, uint param_2)   // param_1: byte*, param_2: short*
    {
        short sVar1;
        byte uVar2;

        sVar1 = S16(param_2);
        while (sVar1 != 0)
        {
            param_2 = param_2 + 1 * 2;
            uVar2 = (byte)FUN_8006c178((ushort)sVar1);
            W8(param_1, uVar2);
            param_1 = param_1 + 1;
            sVar1 = S16(param_2);
        }
        W8(param_1, (byte)0);
        return;
    }
}
