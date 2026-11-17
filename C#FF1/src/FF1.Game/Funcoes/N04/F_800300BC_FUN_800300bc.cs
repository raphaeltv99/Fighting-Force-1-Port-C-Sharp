// PS1 0x800300BC  FUN_800300bc
// Traduzido de: referencia/GAME/800300BC_FUN_800300bc.c
// Tremor de tela: sem 0x800941A4 zera +0x1E; senao cresce o angulo do objeto 0x800940D0 (+0x10) por
// (angulo+0x21)>>4 (ate 0x100), toca 0x7C quando passa de 0x30, e ao passar de 0x4000 toca 0x14, poe
// 0x800941A8=8, trava em 0x4000 e zera o canal 0x800941C8; espelha o negativo em 0x800940D4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800300BC)]
    public static void FUN_800300bc(int param_1)
    {
        if (U8(0x800941A4u) == 0)
        {
            W16((uint)(param_1 + 0x1E), 0);
        }
        else
        {
            int iVar1 = S16(U32(0x800940D0u) + 0x10);
            if (iVar1 < 0x4000)
            {
                int iVar2 = (iVar1 + 0x21) >> 4;
                if (0x30 < iVar2 && S16((uint)(param_1 + 0x1E)) == 0)
                {
                    FUN_80056670(0x7C, 0xFF, 0x1200);
                    W16((uint)(param_1 + 0x1E), 1);
                }
                if (0x100 < iVar2)
                {
                    iVar2 = 0x100;
                }
                iVar1 = iVar1 + iVar2;
            }
            if (0x4000 < iVar1)
            {
                FUN_80056670(0x14, 0xFF, 0x1600);
                W32(0x800941A8u, 8u);
                iVar1 = 0x4000;
                W16(U32(0x800941C8u) + 0xC, 0);
            }
            W16(U32(0x800940D0u) + 0x10, (short)iVar1);
            W16(U32(0x800940D4u) + 0x10, unchecked((short)-iVar1));
        }
    }
}
