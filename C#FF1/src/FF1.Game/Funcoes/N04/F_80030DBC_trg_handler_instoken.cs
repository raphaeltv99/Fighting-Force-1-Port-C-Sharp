// PS1 0x80030DBC  trg_handler_instoken
// Traduzido de: referencia/GAME/80030DBC_trg_handler_instoken.c
// Gatilho "instoken": se o personagem param_2 (registro de 0xF4 bytes em 0x800B4394) usa a arma 0x202
// e o objeto apontado por param_1[10] (+0x14) esta no estado 299, toca 0x97, marca 0x80094190 = 4,
// promove o objeto a 300, libera a arma (0xFF no byte +2 e 0xFFFFFFFF em g_weapons) e acerta o outro
// objeto da tabela 0x8009EC70 (passo 0xC shorts) que compartilha o mesmo piVar4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030DBC)]
    public static void trg_handler_instoken(uint param_1, int param_2)
    {
        int iVar2 = S8(0x800B4394u + unchecked((uint)(param_2 * 0xF4)) + 2u);
        if ((iVar2 != -1) && ((int)U32(Enderecos.g_weapons + (uint)(iVar2 * 9 * 4)) == 0x202))
        {
            uint piVar4 = U32(param_1 + 0x14);
            if (S32(piVar4) == 299)
            {
                FUN_80056670(0x97, 0xC0, 0x1800);
                W32(0x80094190u, 4);
                W32(piVar4, 300);
                W8(0x800B4394u + unchecked((uint)(param_2 * 0xF4)) + 2u, 0xFF);
                W32(Enderecos.g_weapons + (uint)(iVar2 * 9 * 4), 0xFFFFFFFFu);
                W16(param_1 + 0xC, 0);
                W16(param_1 + 8, 0x11);
                uint psVar3 = 0x8009EC70u;
                int iVar8 = 0;
                if (0 < S32(0x8009479Cu))
                {
                    do
                    {
                        if ((U32(psVar3 + 0x14) == piVar4) && (psVar3 != param_1))
                        {
                            short sVar1 = (short)(S16(piVar4 + 6) + 0x20);
                            W16(psVar3 + 4, unchecked((ushort)sVar1));
                            W16(psVar3, unchecked((ushort)sVar1));
                            sVar1 = S16(piVar4 + 0xE);
                            // C: psVar3[3] = sVar1; (índice de short 3 => +0x6)
                            W16(psVar3 + 6, unchecked((ushort)sVar1));
                            W16(psVar3 + 2, unchecked((ushort)sVar1));
                            FUN_8003b77c((int)psVar3, 300);
                            W32(0x8009479Cu, (uint)(S32(0x8009479Cu) - 1));
                            return;
                        }
                        iVar8 = iVar8 + 1;
                        psVar3 = psVar3 + 0xC * 2;
                    } while (iVar8 < S32(0x8009479Cu));
                }
            }
        }
    }
}
