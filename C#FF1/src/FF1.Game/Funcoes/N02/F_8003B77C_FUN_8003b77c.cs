// PS1 0x8003B77C  FUN_8003b77c
// Traduzido de: referencia/GAME/8003B77C_FUN_8003b77c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003B77C)]
    public static void FUN_8003b77c(int param_1, int param_2)
    {
        using var quadro = new Quadro(56);   // moldura original (addiu sp,sp,-56)
        short sVar1;
        short sVar2;
        uint p84;

        p84 = 0x80086F84;
        sVar2 = S16(0x80086F84);
        sVar1 = S16(0x80086F84);
        while (sVar1 != -1)
        {
            if (sVar2 == param_2)
            {
                FUN_80016a28((uint)param_1, param_2, (sbyte)S16(p84 + 2), S8(p84 + 3), (sbyte)S16(p84 + 4));
                W16((uint)(param_1 + 0x12), S8(p84 + 5));
            }
            p84 = p84 + 6;   // psVar3 = psVar3 + 3 (short*)
            sVar2 = S16(p84);
            sVar1 = S16(p84);
        }
        return;
    }
}
