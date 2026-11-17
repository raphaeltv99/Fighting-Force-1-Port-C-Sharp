// PS1 0x800619E8  FUN_800619e8
// Traduzido de: referencia/GAME/800619E8_FUN_800619e8.c
// Redimensiona/reposiciona as entradas 0x800940D8[i] conforme o numero de jogadores
// DAT_80094330: com -1 encolhe cada uma em DAT_80094330*8 e desloca por i*0x10+0x78
// (sll a1,s0,4; addiu 0x78; sll v1,0x4330,3; subu em 80061A30-80061A44); senao usa
// param_1 + (i*4 + i)*2 (addu a1,a1,s0; sll a1,a1,1 em 80061A90-80061A94).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800619E8)]
    public static void FUN_800619e8(int param_1)
    {
        int iVar1;
        int iVar2;

        if (param_1 == -1)
        {
            iVar2 = 0;
            if (0 < S32(0x80094330u))
            {
                iVar1 = 0;
                do
                {
                    FUN_80061adc(U32(0x800940D8u + (uint)iVar1),
                                 unchecked((uint)(iVar2 * 0x10 + 0x78 + S32(0x80094330u) * -8)));
                    iVar2 = iVar2 + 1;
                    iVar1 = iVar2 * 4;
                } while (iVar2 < S32(0x80094330u));
            }
        }
        else
        {
            iVar2 = 0;
            if (0 < S32(0x80094330u))
            {
                iVar1 = 0;
                do
                {
                    FUN_80061adc(U32(0x800940D8u + (uint)iVar1),
                                 unchecked((uint)(param_1 + (iVar1 + iVar2) * 2)));
                    iVar2 = iVar2 + 1;
                    iVar1 = iVar2 * 4;
                } while (iVar2 < S32(0x80094330u));
            }
        }
        return;
    }
}
