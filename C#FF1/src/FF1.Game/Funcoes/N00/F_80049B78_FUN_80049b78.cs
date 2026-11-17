// PS1 0x80049B78  FUN_80049b78
// Traduzido de: referencia/GAME/80049B78_FUN_80049b78.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80049B78)]
    public static void FUN_80049b78(int param_1)
    {
        int iVar1;
        int iVar2;
        uint puVar3;   // uint*
        int iVar4;
        uint piVar5;   // int*

        W32(0x80094370, 0x7FFFFFFFu);
        W32(0x800942E0, 0xFFFFFFFFu);
        iVar4 = 0;
        if (0 < S32(0x800940B0))
        {
            puVar3 = Enderecos.g_chars;
            do
            {
                if (0 < (S16((uint)(((int)puVar3) + 0x42))))
                {
                    iVar2 = (int)((U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))) - U32(puVar3 + 10 * 4));
                    if (iVar2 < 0)
                    {
                        iVar2 = -iVar2;
                    }
                    iVar1 = (int)((U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) - U32(puVar3 + 12 * 4));
                    if (iVar1 < 0)
                    {
                        iVar1 = -iVar1;
                    }
                    if (iVar1 < iVar2)
                    {
                        iVar2 = iVar2 + (iVar1 >> 1);
                    }
                    else
                    {
                        iVar2 = iVar1 + (iVar2 >> 1);
                    }
                    if (iVar2 < S32(0x80094370))
                    {
                        W32(0x800942E0, iVar4);
                        W32(0x80094370, iVar2);
                    }
                }
                iVar4 = iVar4 + 1;
                puVar3 = puVar3 + 61 * 4;
            } while (iVar4 < S32(0x800940B0));
        }
        piVar5 = 0x800B4530u;
        W32(0x8009418C, 0x7FFFFFFFu);
        iVar4 = 2;
        do
        {
            if (((((short)S32(piVar5 + 1 * 4)) != -1) && (0 < (S16((uint)(((int)piVar5) + 0x12))))) && (iVar4 != param_1))
            {
                iVar2 = (int)(((U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))) + (uint)(((short)(U16(0x800802D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)))) * 0x100)) - (uint)S32(piVar5 - 2 * 4));
                if (iVar2 < 0)
                {
                    iVar2 = -iVar2;
                }
                iVar1 = (int)(((U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))) + (uint)(((short)(U16(0x800806D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)))) * -0x100)) - (uint)S32(piVar5));
                if (iVar1 < 0)
                {
                    iVar1 = -iVar1;
                }
                if (iVar1 < iVar2)
                {
                    iVar2 = iVar2 + (iVar1 >> 1);
                }
                else
                {
                    iVar2 = iVar1 + (iVar2 >> 1);
                }
                if (iVar2 < S32(0x8009418C))
                {
                    W32(0x8009418C, iVar2);
                }
            }
            iVar4 = iVar4 + 1;
            piVar5 = piVar5 + 61 * 4;
        } while (iVar4 < 8);
        return;
    }
}
