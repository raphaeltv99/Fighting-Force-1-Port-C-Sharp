// PS1 0x8001BBE8  FUN_8001bbe8
// Traduzido de: referencia/GAME/8001BBE8_FUN_8001bbe8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001BBE8)]
    public static uint FUN_8001bbe8(uint param_1, int param_2)   // param_1: int*
    {
        ushort uVar1;
        short sVar2;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        uint psVar8;   // short*
        int iVar9;
        int iVar11;
        uint psVar12;   // short*
        int iVar13;

        // &g_chars + param_2 * 0x3d: g_chars e undefined4 (0xF4 bytes por personagem); o assembly
        // (8001BBEC) monta 0x800B4318 + param_2 * 0xF4, que e o mesmo que * 0x3d * 4.
        uint baseChars = Enderecos.g_chars + (uint)((param_2 * 0x3D) * 4);
        // LAB_8001bd6c e um ponto de juncao dos caminhos "caixa" e "elipse fora do corpo";
        // os dois montam pcVar3/uVar10 e caem no mesmo jalr (8001BD74) com a1 = valor lido.
        uint pcVar3 = 0;
        uint uVar10 = 0;
        bool chamar = false;

        if (((S16(0x800B436A + (uint)((param_2 * 0x7A) * 2)) & 0x8000) == 0) && (0 < S32(0x8009479C)))
        {
            psVar12 = 0x8009EC70u;
            iVar9 = 0;
            iVar13 = S32(param_1) >> 0x10;
            iVar7 = S32(param_1 + 2 * 4) >> 0x10;
            if (0 < S32(0x8009479C))
            {
                psVar8 = 0x8009EC76u;
                do
                {
                    if (((2 < S16(psVar8 + 3 * 2)) || (S16(psVar8 + 3 * 2) == 1)) && (-1 < S16(psVar8 + 5 * 2)))
                    {
                        if (S16(psVar8 + 2 * 2) == 0)
                        {
                            if ((((S16(psVar12) < iVar13) && (iVar13 < S16(psVar8 - 1 * 2))) && (S16(psVar8 - 2 * 2) < iVar7)) && (iVar7 < S16(psVar8)))
                            {
                                uVar10 = U32(psVar8 + 7 * 2);
                                W16(0x800B436A + (uint)((param_2 * 0x7A) * 2), (U16(0x800B436A + (uint)((param_2 * 0x7A) * 2))) | 0x8000);
                                pcVar3 = U32(0x80094040 + (uint)(S16(psVar8 + 3 * 2) * 4));
                                chamar = true;
                            }
                        }
                        else if (S16(psVar8 + 2 * 2) == 1)
                        {
                            iVar11 = S32(psVar8 + 7 * 2);
                            uVar1 = (ushort)((U16((uint)(iVar11 + 0x10))) >> 5);
                            iVar5 = iVar13 - (S16((uint)(iVar11 + 6)));
                            iVar4 = iVar7 - (S16((uint)(iVar11 + 0xE)));
                            iVar6 = ((iVar5 * S16(0x800806D0 + (uint)(uVar1 * 2))) + (iVar4 * S16(0x800802D0 + (uint)(uVar1 * 2)))) >> 0xF;
                            iVar4 = ((iVar4 * S16(0x800806D0 + (uint)(uVar1 * 2))) - (iVar5 * S16(0x800802D0 + (uint)(uVar1 * 2)))) >> 0xF;
                            if ((((-((int)S16(psVar12))) < iVar6) && (iVar6 < S16(psVar12))) && (((-((int)S16(psVar8 - 2 * 2))) < iVar4) && (iVar4 < S16(psVar8 - 2 * 2))))
                            {
                                sVar2 = (short)FUN_8001627c(iVar6, iVar4, 0, 0);
                                iVar7 = (int)sVar2;
                                sVar2 = (short)(FUN_8001627c(0, 0, (int)S16(psVar12), -((int)S16(psVar8 - 2 * 2))));
                                iVar9 = (int)sVar2;
                                if ((iVar7 < iVar9) || ((0x800 - iVar9) < iVar7))
                                {
                                    W32(0x8009411C, 0u);
                                }
                                else if (iVar7 < (0x400 - iVar9))
                                {
                                    W32(0x8009411C, 1u);
                                }
                                else
                                {
                                    W32(0x8009411C, 2u);
                                    if ((iVar9 + 0x400) <= iVar7)
                                    {
                                        W32(0x8009411C, 3u);
                                    }
                                }
                                W16(0x800B436A + (uint)((param_2 * 0x7A) * 2), (U16(0x800B436A + (uint)((param_2 * 0x7A) * 2))) | 0x8000);
                                uVar10 = Despacho.Chamar(U32(0x80094040 + (uint)(S16(psVar8 + 3 * 2) * 4)), psVar12, (uint)iVar11, param_1, baseChars);
                                return uVar10;
                            }
                        }
                        else
                        {
                            iVar4 = FUN_800163f4(iVar13, iVar7, (int)S16(psVar8 - 1 * 2), (int)S16(psVar8));
                            if (iVar4 < S16(psVar12))
                            {
                                uVar10 = U32(psVar12 + 10 * 2);
                                W16(0x800B436A + (uint)((param_2 * 0x7A) * 2), (U16(0x800B436A + (uint)((param_2 * 0x7A) * 2))) | 0x8000);
                                pcVar3 = U32(0x80094040 + (uint)(S16(psVar12 + 6 * 2) * 4));
                                chamar = true;
                            }
                        }
                    }
                    if (chamar)
                    {
                        return Despacho.Chamar(pcVar3, psVar12, uVar10, param_1, baseChars);
                    }
                    iVar9 = iVar9 + 1;
                    psVar8 = psVar8 + 12 * 2;
                    psVar12 = psVar12 + 12 * 2;
                } while (iVar9 < S32(0x8009479C));
            }
        }
        return 0u;
    }
}
