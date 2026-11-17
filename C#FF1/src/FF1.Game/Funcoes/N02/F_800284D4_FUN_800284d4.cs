// PS1 0x800284D4  FUN_800284d4
// Traduzido de: referencia/GAME/800284D4_FUN_800284d4.c
// Revisado contra o assembly. O C imprime "X + K >> n" (o >> teria precedencia), mas o assembly
// soma antes de deslocar. As comparacoes de 0x80094004 sao com sinal (slt), nao sem sinal como o C sugere.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800284D4)]
    public static void FUN_800284d4()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        short sVar1;
        short sVar2;
        int iVar3;

        if (S32(0x80093D60) < 5)
        {
            if ((S32(0x80094004) < 0x7500000) && (2 < S32(0x80093D60)))
            {
                sVar1 = (short)(unchecked((int)(U32(0x80094008) + 0x4800000u)) >> 0xC);
                sVar2 = 0x4000;
            }
            else
            {
                iVar3 = unchecked((int)(U32(0x80094004) - 0xF000000u));
                if (iVar3 < -0x5500000)
                {
                    iVar3 = -0x5500000;
                }
                else if (0x5500000 < iVar3)
                {
                    iVar3 = 0x5500000;
                }
                sVar2 = (short)(-iVar3 >> 0xC);
                sVar1 = (short)(sVar2 >> 2);
            }
        }
        else
        {
            sVar1 = (short)(unchecked((int)(U32(0x80094008) + 0x4800000u)) >> 0xE);
            sVar2 = 0x4000;
        }
        W16(0x8009419C, (ushort)(sVar2 - sVar1));
        FUN_800476e8();
        if (S32(0x80093D60) == 4)
        {
            iVar3 = 0x6430000;
        }
        else
        {
            iVar3 = -0xDB00000;
            if (S32(0x80093D60) != 6) goto fim;   // LAB_800285f8
        }
        if (iVar3 < S32(0x80094660))
        {
            W32(0x80094660, (uint)iVar3);
        }
    fim:
        FUN_800474b8();
        return;
    }
}
