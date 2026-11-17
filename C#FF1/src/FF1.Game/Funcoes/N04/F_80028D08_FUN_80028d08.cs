// PS1 0x80028D08  FUN_80028d08
// Traduzido de: referencia/GAME/80028D08_FUN_80028d08.c
// Camera do chefe final (fase 3): volume do som 0x800944B8 de 0x48 a 0xC0 por 0x80094008, tom pela
// tabela de seno 0x800802D0; angulo 0x8009419C de 0x80094004, FUN_80028c08 e, com 0x80094198 < 1,
// desloca 0x80094664/0x80094668 antes de FUN_800474b8. Na fase 1 com 0x80093DD9 == 1, se
// FUN_800473b0(0xEE480000) confirma, avanca a fase e apaga as armas que cairam abaixo de -0x11D00000.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028D08)]
    public static void FUN_80028d08()
    {
        int iVar2 = unchecked((-0x10000000 - S32(0x80094008u)) >> 0x12);
        int iVar3 = iVar2;
        if (iVar2 < 0x48)
        {
            iVar3 = 0x48;
        }
        if (0xC0 < iVar2)
        {
            iVar3 = 0xC0;
        }
        FUN_80056f08(U32(0x800944B8u), iVar3);
        FUN_80056840(U32(0x800944B8u),
                     unchecked((int)(((uint)U16(0x800802D0u + (uint)(S32(0x80093DD0u) & 0xFF) * 8 * 2) << 0x10))
                             >> 0x19) + 0x1800);
        W16(0x8009419Cu, unchecked((ushort)(unchecked(-S32(0x80094004u)) >> 0xD)));
        FUN_80028c08();
        if (S32(0x80094198u) < 1)
        {
            FUN_800476e8();
            W32(0x80094664u, unchecked((uint)(S16(0x800802D0u + (uint)(S32(0x80093DD0u) & 0xFF) * 8 * 2) * 0x40
                                                + S32(0x80094664u))));
            if (S32(0x80094668u) < -0x1DB00000)
            {
                W32(0x80094668u, unchecked((uint)-0x1DB00000));
            }
            FUN_800474b8();
            if (S32(0x80093D60u) == 1 && U8(0x80093DD9u) == 1)
            {
                iVar3 = FUN_800473b0(unchecked((int)0xEE480000u)) ? 1 : 0;
                iVar2 = 0;
                if (iVar3 != 0)
                {
                    W32(0x80093D60u, S32(0x80093D60u) + 1);
                    W8(0x80093DD9u, 0);
                    uint piVar1 = Enderecos.g_weapons;
                    do
                    {
                        if (S32(piVar1) != -1 && S32(piVar1 + 3 * 4) < -0x11D00000)
                        {
                            W32(piVar1, unchecked((uint)-1));
                        }
                        iVar2 = iVar2 + 1;
                        piVar1 = piVar1 + 9 * 4;
                    } while (iVar2 < 0x40);
                    W16(U32(0x800941CCu) + 0xC, 3);
                    FUN_80056b78();
                }
            }
        }
        else
        {
            if (S32(0x80094668u) < -0x1DB00000)
            {
                W32(0x80094668u, unchecked((uint)-0x1DB00000));
            }
            FUN_800474b8();
        }
    }
}
