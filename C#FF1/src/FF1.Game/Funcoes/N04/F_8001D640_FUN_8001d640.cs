// PS1 0x8001D640  FUN_8001d640
// Traduzido de: referencia/GAME/8001D640_FUN_8001d640.c
// Frame geral do jogo: suaviza a posicao cinematografica dos BMPs 0x45 (0x800BA210, passo 0x7E
// words), atualiza os 8 personagens (0x800B4318, passo 0xF4), anima a camera do nivel 0x17,
// chama os callbacks das entidades (0x800B89F0, tabela em 0x800BBF78) e trata a troca do nivel 1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001D640)]
    public static void FUN_8001d640()
    {
        using var quadro = new Quadro(64);   // moldura original (addiu sp,sp,-64)
        int iVar9 = S32(0x800940B0u);
        uint uVar2 = U32(0x80093DD0u);
        if (0 < S32(0x80094190u))
        {
            W32(0x80094190u, S32(0x80094190u) - 1);
        }
        if (0 < S32(0x800941A8u))
        {
            W32(0x800941A8u, S32(0x800941A8u) - 1);
        }
        int iVar8 = 0;
        if (0 < S32(0x800940B0u))
        {
            uint puVar5 = 0x800BA210u;
            int iVar6 = 0;
            do
            {
                int iVar3 = 0;
                if (S32(0x800B4324u + (uint)iVar6) == 0x45)
                {
                    iVar3 = (int)((uint)U16(0x800802D0u + (uint)((uVar2 * 0x20) & 0xFE0)) << 0x10) >> 0x16;
                }
                iVar6 = iVar6 + 0xF4;
                iVar8 = iVar8 + 1;
                int iVar1 = (int)(U32(puVar5) << 0x14) >> 0x14;
                W32(puVar5, (iVar1 + ((iVar3 - iVar1) >> 3)) & 0xFFE);
                puVar5 = puVar5 + 0x7E * 4;
            } while (iVar8 < iVar9);
        }
        iVar9 = 0;
        iVar8 = 0;
        do
        {
            if (S16(0x800B434Cu + (uint)iVar8) != -1)
            {
                if (0 < S16(0x800B4362u + (uint)iVar8))
                {
                    W16(0x800B4362u + (uint)iVar8, S16(0x800B4362u + (uint)iVar8) - 1);
                }
                if (S32(0x800B4318u + (uint)iVar8) == 0)
                {
                    W32(0x800B431Cu + (uint)iVar8, 0xFFFFFFFFu);
                }
                if ((S32(0x800B431Cu + (uint)iVar8) != -1) &&
                    (S16(0x800B434Cu + (uint)iVar8) != 0x11))
                {
                    FUN_8001aef4(iVar9);
                }
                W16(0x800B437Eu + (uint)iVar8, 0);
                FUN_80019ca4(iVar9);
            }
            iVar9 = iVar9 + 1;
            iVar8 = iVar8 + 0xF4;
        } while (iVar9 < 8);
        if (S32(0x80093D58u) == 0)
        {
            W32(0x80094470u, S32(0x80094470u) + 1);
        }
        if (S32(0x80093D58u) == 0x17)
        {
            if ((0x20 < (int)U32(0x80093DD0u)) && (S32(0x80093DACu) < 0x10))
            {
                W32(0x80093DACu, S32(0x80093DACu) + 1);
            }
            W32(0x80093DB8u, S32(0x80093DB8u) + S32(0x80093DACu));
            if (0x13E00 < S32(0x80093DB8u))
            {
                W32(0x80093DB8u, 0x13E00);
            }
            W32(0x80093DA8u, S32(0x80093DA8u) + S32(0x80093DACu));
            if (0x9F00 < S32(0x80093DA8u))
            {
                W32(0x80093DA8u, 0x9F00);
            }
            if ((S32(0x80093D60u) == 0) && (0x8BC0 < S32(0x80093DA8u)))
            {
                W32(0x80093DA8u, S32(0x80093DA8u) - 0x1B00);
            }
            if (U8(0x80093DD0u) == 0)
            {
                uVar2 = (uint)rand();
                FUN_80056670(0xF2, 0x7F, (int)((uVar2 & 0x3FF) + 0x1300));
                W16(0x8008E4F0u, 0x1E);
            }
        }
        if (0 < S32(0x8009403Cu))
        {
            uint piVar7 = 0x800B89F0u;
            iVar9 = 0;
            do
            {
                uint alvo = U32(0x800BBF78u + (uint)(S32(piVar7) * 4));
                if (alvo != 0)
                {
                    Despacho.Chamar(alvo, piVar7);
                }
                iVar9 = iVar9 + 1;
                piVar7 = piVar7 + 9 * 4;
            } while (iVar9 < S32(0x8009403Cu));
        }
        if ((U8(0x80093DD9u) == 1) && (S32(0x80093D58u) == 1) && (S32(0x80093D60u) == 1) &&
            FUN_80047434(unchecked((int)0xFF000000u)))
        {
            uint piVar7 = 0x800B89F0u;
            W8(0x80093DD9u, 0);
            W32(0x80093D60u, S32(0x80093D60u) + 1);
            iVar9 = S32(0x8009403Cu) - 1;
            W32(0x8009403Cu, iVar9);
            iVar8 = S32(0x8009479Cu);
            while (0 < iVar9)
            {
                if (S32(piVar7) == 0x7C)
                {
                    W32(piVar7, 0x37);
                }
                piVar7 = piVar7 + 9 * 4;
                iVar9 = iVar9 - 1;
            }
            if (0 < iVar8)
            {
                uint psVar4 = 0x8009EC7Cu;
                do
                {
                    if (S16(psVar4) == 0)
                    {
                        W16(psVar4, 3);
                    }
                    iVar8 = iVar8 - 1;
                    psVar4 = psVar4 + 0xC * 2;
                } while (0 < iVar8);
            }
        }
    }
}
