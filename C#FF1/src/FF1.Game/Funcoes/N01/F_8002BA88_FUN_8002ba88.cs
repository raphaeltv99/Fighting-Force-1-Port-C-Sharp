// PS1 0x8002BA88  FUN_8002ba88
// Traduzido de: referencia/GAME/8002BA88_FUN_8002ba88.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002BA88)]
    public static void FUN_8002ba88(int param_1, int param_2)
    {
        using var quadro = new Quadro(16); // O handler recebe o vetor x/y/z contíguo em a2.
        int iVar1;
        int iVar2;
        uint psVar3;   // short*
        int iVar4;
        int iVar5;
        int iVar6;

        W32(quadro.Endereco, S32((uint)(param_1 + 4)));
        W32(quadro.Endereco + 0x4, U32((uint)(param_1 + 8)));
        W32(quadro.Endereco + 0x8, S32((uint)(param_1 + 0xC)));
        iVar6 = S32(quadro.Endereco) >> 0x10;
        if (0 < S32(0x8009479C))
        {
            iVar5 = S32(quadro.Endereco + 0x8) >> 0x10;
            psVar3 = 0x8009EC70u;
            iVar4 = 0;
            if (0 < S32(0x8009479C))
            {
                do
                {
                    if ((((2 < S16(psVar3 + 6 * 2)) || (S16(psVar3 + 6 * 2) == 1)) && (1u < (uint)U16(psVar3 + 6 * 2) - 0x17u)) && (-1 < S16(psVar3 + 8 * 2)))
                    {
                        if (S16(psVar3 + 5 * 2) == 0)
                        {
                            iVar1 = (((int)S16(psVar3)) + ((int)S16(psVar3 + 2 * 2))) >> 1;
                            iVar2 = (((int)S16(psVar3 + 1 * 2)) + ((int)S16(psVar3 + 3 * 2))) >> 1;
                        }
                        else
                        {
                            iVar1 = (int)S16(psVar3 + 2 * 2);
                            iVar2 = (int)S16(psVar3 + 3 * 2);
                        }
                        iVar1 = FUN_800163f4(iVar6, iVar5, iVar1, iVar2);
                        if (iVar1 < param_2)
                        {
                            W16(psVar3 + 8 * 2, (ushort)0xFFFF);
                            Despacho.Chamar(U32(0x80094040 + (uint)(S16(psVar3 + 6 * 2) * 4)), psVar3, U32(psVar3 + 10 * 2), quadro.Endereco, 0u);
                        }
                    }
                    iVar4 = iVar4 + 1;
                    psVar3 = psVar3 + 12 * 2;
                } while (iVar4 < S32(0x8009479C));
            }
        }
        return;
    }
}
