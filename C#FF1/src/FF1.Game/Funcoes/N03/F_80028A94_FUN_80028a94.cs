// PS1 0x80028A94  FUN_80028a94
// Traduzido de: referencia/GAME/80028A94_FUN_80028a94.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Os limites sao 0x4000 e -0x4000 (slti 16385 / slti -16384 em 80028B58-80028B74).
// Em C o rotulo LAB_80028b24 fica dentro de um dos ramos do 'if' e o outro ramo salta para ele;
// C# nao deixa saltar para dentro de um bloco, entao os dois caminhos do rotulo usam sinaleiros
// (bLimite = grava 0x8009419C; bDb4 = chama FUN_80027db4 e pula FUN_800476e8). O salto para
// LAB_80028b88 (fim, antes de FUN_800474b8) e o caminho bDb4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80028A94)]
    public static void FUN_80028a94()
    {
        int iVar1;
        int iVar2;
        bool bLimite = false;
        bool bDb4 = false;

        if (S8(0x80093E00) == 0)
        {
            iVar1 = FUN_800472a8(0x10000000) ? 1 : 0;
            if ((iVar1 != 0) && (S32(0x80094008) < -0xA000000))
            {
                bLimite = true;
            }
            else
            {
                iVar2 = (0x4000000 - S32(0x80094004)) >> 0xD;
                iVar1 = iVar2;
                if (0x4000 < iVar2)
                {
                    iVar1 = 0x4000;
                }
                W16(0x8009419C, (short)iVar1);
                if (iVar2 < -0x4000)
                {
                    W16(0x8009419C, (short)-0x4000);
                }
            }
        }
        else
        {
            iVar1 = FUN_800472a8(0x10000000) ? 1 : 0;
            if ((iVar1 == 0) || (-0xA000001 < S32(0x80094008)))
            {
                bDb4 = true;
            }
            else
            {
                bLimite = true;
            }
        }
        if (bLimite)
        {
            W16(0x8009419C, (short)(((S32(0x80094008) + 0xE000000) >> 0xD) - 0x4000));
        }
        if (bDb4)
        {
            FUN_80027db4(S32(0x80093DF4) << 0x10, S32(0x80093DF8) << 0x10);
        }
        else
        {
            FUN_800476e8();
        }
        FUN_800474b8();
        return;
    }
}
