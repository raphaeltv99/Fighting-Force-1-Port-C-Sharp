// PS1 0x80029090  FUN_80029090
// Trazido de: referencia/GAME/80029090_FUN_80029090.c
// DAT_80093DD9 == 1 ajusta o angulo da camera (0x4000 - (0x80094008 + 0x5a00000) >> 13); senao
// restaura a posicao salva em 0x800B4528/0x800B4530 (lw 0x0/0x8 em 800290E8/800290EC).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80029090)]
    public static void FUN_80029090()
    {
        if (S8(0x80093DD9) == 0x01)
        {
            W16(0x8009419C, (short)(0x4000 - (short)((S32(0x80094008) + 0x5A00000) >> 0xD)));
            FUN_800476e8();
        }
        else
        {
            FUN_80027d68((int)U32(0x800B4528), (int)U32(0x800B4530));
        }
        FUN_800474b8();
        return;
    }
}
