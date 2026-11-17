// PS1 0x80031DA8  FUN_80031da8
// Trazido de: referencia/GAME/80031DA8_FUN_80031da8.c
// Igual a 0x80031CD8, mas o angulo inicial vem de param_5 (-0x100 + sorteio & 0x7ff) e o
// parametro vertical depende de 0x386 <= param_1 < 0x38a (sltiu com -902 em 80031E30):
// nessa faixa sorteia 0xa0..0xdf, senao 0x50..0x8f. param_5 chega em 0x40(sp) (5o argumento).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80031DA8)]
    public static void FUN_80031da8(int param_1, int param_2, int param_3, int param_4, short param_5)
    {
        ushort uVar1;
        short sVar2;
        uint piVar3;

        piVar3 = FUN_80030f44();
        if (piVar3 != 0)
        {
            uVar1 = (ushort)rand();
            W32(piVar3, (uint)param_1);
            W32(piVar3 + 1 * 4, (uint)param_2);
            W32(piVar3 + 2 * 4, (uint)param_3);
            W32(piVar3 + 3 * 4, (uint)param_4);
            W16(piVar3 + 4 * 4, (short)(param_5 + -0x100 + (uVar1 & 0x1FF) & 0x7FF));
            sVar2 = (short)rand();
            W16(piVar3 + 0x12, (short)(sVar2 << 1));
            sVar2 = (short)rand();
            W16(piVar3 + 5 * 4, (short)(sVar2 << 1));
            if ((uint)(param_1 - 0x386) < 4)
            {
                uVar1 = (ushort)rand();
                sVar2 = (short)((uVar1 & 0x3F) + 0xA0);
            }
            else
            {
                uVar1 = (ushort)rand();
                sVar2 = (short)((uVar1 & 0x3F) + 0x50);
            }
            W16(piVar3 + 6 * 4, sVar2);
            uVar1 = (ushort)rand();
            W16(piVar3 + 8 * 4, (short)((uVar1 & 0x3F) + 0x50));
            FUN_8002f828(piVar3);
            W16(piVar3 + 0x1A, 0);
            FUN_8002f828(piVar3);
            W16(piVar3 + 0x1A, 0);
        }
        return;
    }
}
