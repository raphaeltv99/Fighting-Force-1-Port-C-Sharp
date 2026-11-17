// PS1 0x80027DF8  FUN_80027df8
// Traduzido de: referencia/GAME/80027DF8_FUN_80027df8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80027DF8)]
    public static void FUN_80027df8()
    {
        uint piVar1;   // int*
        uint uVar2;
        int iVar3;

        if (S32(0x80093D60) == 0)
        {
            uVar2 = 0x8C0u;
            iVar3 = (((-0x7000000 - S32(0x800B4348)) * 2) + -0x7000000) >> 0x10;
        }
        else
        {
            if (S32(0x80093D60) == 1)
            {
                W16(0x8009419C, FUN_8001614c(0x100, 0xD40, (int)(S16(0x80094004 + 2)), (int)(S16(0x80094008 + 2))));
                FUN_800476e8();
                iVar3 = FUN_800473b0(-0x6000000) ? 1 : 0;   // o C guarda o bool do callee em int
                if ((iVar3 != 0) && ((iVar3 = 0) == 0) && (S8(0x80093DD9) == 1))
                {
                    W32(0x80093D60, S32(0x80093D60) + 1);
                    W8(0x80093DD9, (byte)0);
                    piVar1 = Enderecos.g_weapons;
                    do
                    {
                        if ((S32(piVar1) != -1) && (S32(piVar1 + 3 * 4) < -0x7000000))
                        {
                            W32(piVar1, 0xFFFFFFFFu);
                        }
                        iVar3 = iVar3 + 1;
                        piVar1 = piVar1 + 9 * 4;
                    } while (iVar3 < 0x40);
                    W16((uint)(S32(0x800941CC) + 0xC), (ushort)3);
                }
                goto LAB_80027f88;
            }
            uVar2 = 0x100u;
            if (S32(0x80093D60) == 2)
            {
                iVar3 = -0x700;
            }
            else
            {
                uVar2 = 0x80u;
                if (S8(0x800941A4) == 0)
                {
                    uVar2 = 0u;
                    iVar3 = -0x180;
                }
                else
                {
                    iVar3 = 0xD40;
                }
            }
        }
        W16(0x8009419C, FUN_8001614c((int)uVar2, iVar3, (int)(S16(0x80094004 + 2)), (int)(S16(0x80094008 + 2))));
        FUN_800476e8();
    LAB_80027f88:
        FUN_800474b8();
        return;
    }
}
