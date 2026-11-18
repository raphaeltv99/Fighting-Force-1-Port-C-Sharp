// PS1 0x800420F8  FUN_800420f8
// Traduzido de: referencia/GAME/800420F8_FUN_800420f8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800420F8)]
    public static void FUN_800420f8(uint param_1)   // param_1: uint*
    {
        using var quadro = new Quadro(64);   // locais com endereço: local_50 +0x0, local_34 +0x1C, local_28 +0x28, local_24 +0x2C
        short sVar1;
        uint uVar2;
        uint uVar3;
        int iVar4;
        int iVar5;
        int iVar6;

        iVar5 = S16(0x800B4340 + 2);
        iVar6 = S16(0x800B4348 + 2);
        if (S32(0x80093D60) < 3)
        {
            return;
        }
        if (S16(param_1 + 7 * 4) == 0)
        {
            sVar1 = (short)FUN_80056670(0xF3, 0xFF, 0x1800);
            W16(param_1 + 7 * 4, sVar1 + 1);
        }
        else
        {
            FUN_80046884((int)(param_1 + 1 * 4), quadro.Endereco + 0x28, quadro.Endereco + 0x2C);
            W32(quadro.Endereco + 0x28, FUN_80042820((int)U32(quadro.Endereco + 0x28), 0x80));
            FUN_800568c8((uint)(S16(param_1 + 7 * 4) + -1), (int)U32(quadro.Endereco + 0x28), (int)U32(quadro.Endereco + 0x2C));
        }
        W32(0x800947C8, param_1);
        if ((S16((uint)(((int)param_1) + 0x1A))) == 0)
        {
            FUN_80041f5c((int)param_1, (uint)iVar5, (uint)iVar6);
            if (S32(0x800941A0) < 0xC00)
            {
                W16((uint)(((int)param_1) + 0x1A), (ushort)1);
                W16((uint)(((int)param_1) + 0x16), (ushort)0);
                W16(param_1 + 8 * 4, U16((uint)(((int)param_1) + 0xA)));
            }
        }
        else if ((S16((uint)(((int)param_1) + 0x1A))) == 1)
        {
            iVar5 = FUN_8001614c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), iVar5, iVar6);
            iVar5 = (int)((uint)(iVar5 + 0x2000) - ((uint)U16(param_1 + 4 * 4)));
            iVar6 = iVar5 * 0x10000;
            if (0x1000 < ((iVar5 * 0x10000) >> 0x10))
            {
                iVar5 = 0x1000;
                iVar6 = 0x10000000;
            }
            sVar1 = (short)iVar5;
            if ((iVar6 >> 0x10) < -0x1000)
            {
                iVar5 = -0x1000;
                sVar1 = (short)-0x1000;
            }
            W16(param_1 + 4 * 4, S16(param_1 + 4 * 4) + (sVar1 >> 4));
            W16((uint)(((int)param_1) + 0x12), (S16((uint)(((int)param_1) + 0x12))) - ((S16((uint)(((int)param_1) + 0x12))) >> 3));
            uVar2 = (uint)(((U16((uint)(((int)param_1) + 0x16))) + 0x20) & 0x7FF);
            W16((uint)(((int)param_1) + 0x16), (short)uVar2);
            W32(param_1 + 2 * 4, (S16(param_1 + 8 * 4) * 0x10000) + (((short)U16(0x800802D0 + uVar2 * 2)) * 0x10));
            if ((((uint)iVar5 + 0x3FFu) & 0xFFFFu) < 0x7FFu)
            {
                W16((uint)(((int)param_1) + 0x1A), (ushort)2);
                W16(param_1 + 6 * 4, (short)(S32(0x800941A0) >> 1));
                sVar1 = (short)FUN_80056670(0xB4, 0xFF, 0x1800);
                W16((uint)(((int)param_1) + 0x1E), sVar1 + 1);
            }
        }
        else
        {
            if ((S16((uint)(((int)param_1) + 0x1A))) == 2)
            {
                iVar5 = FUN_8001614c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), iVar5, iVar6);
                uVar2 = rand();
                uVar2 = (((uint)(iVar5 + 0x2000) + ((uVar2 & 0x200u) - 0x2100u)) & 0xFFFFu) >> 5;
                iVar6 = (int)((uint)(iVar5 + 0x2000) - ((uint)U16(param_1 + 4 * 4)));
                sVar1 = (short)iVar6;
                iVar5 = iVar6 * 0x10000;
                if (0x1000 < ((iVar6 * 0x10000) >> 0x10))
                {
                    sVar1 = (short)0x1000;
                    iVar5 = 0x10000000;
                }
                if ((iVar5 >> 0x10) < -0x1000)
                {
                    sVar1 = (short)-0x1000;
                }
                W16(param_1 + 4 * 4, S16(param_1 + 4 * 4) + (sVar1 >> 3));
                W16((uint)(((int)param_1) + 0x12), (S16((uint)(((int)param_1) + 0x12))) - ((S16((uint)(((int)param_1) + 0x12))) >> 3));
                uVar3 = (uint)(((U16((uint)(((int)param_1) + 0x16))) + 0x20) & 0x7FF);
                W16((uint)(((int)param_1) + 0x16), (short)uVar3);
                W32(param_1 + 2 * 4, (S16(param_1 + 8 * 4) * 0x10000) + (((short)U16(0x800802D0 + uVar3 * 2)) * 0x10));
                if ((S32(0x80093DD0) & 1) == 0)
                {
                    sVar1 = S16(param_1 + 6 * 4);
                    iVar6 = (((int)sVar1) * ((int)((short)U16(0x800802D0 + uVar2 * 2)))) * 2;
                    iVar5 = ((int)sVar1) * ((int)((short)U16(0x800806D0 + uVar2 * 2)));
                    W16(param_1 + 6 * 4, sVar1 + 0x80);
                    if (((S32(0x800941A0) >> 1) + S32(0x800941A0)) < ((int)((short)(sVar1 + 0x80))))
                    {
                        W16(param_1 + 6 * 4, (short)(S32(0x800941A0) >> 1));
                        W16((uint)(((int)param_1) + 0x22), (S16((uint)(((int)param_1) + 0x22))) + 1);
                    }
                    FUN_80031b20(0x36F, (int)((uint)iVar6 + U32(param_1 + 1 * 4)), 0, (int)(U32(param_1 + 3 * 4) + (uint)(iVar5 * -2)), (short)0, (ushort)0, (ushort)0);
                    W32(quadro.Endereco, 0x1F3u);
                    W16(quadro.Endereco + 0x1C, (ushort)0xFFFF);
                    iVar4 = weap_enemy((int)((uint)iVar6 + U32(param_1 + 1 * 4)), (int)(U32(param_1 + 3 * 4) + (uint)(iVar5 * -2)), (int)quadro.Endereco);
                    if (-1 < iVar4)
                    {
                        FUN_800322c8((int)((uint)iVar6 + U32(param_1 + 1 * 4)), (int)(U32(param_1 + 3 * 4) + (uint)(iVar5 * -2)), quadro.Endereco);
                    }
                    uVar2 = rand();
                    if ((uVar2 & 3u) == 0u)
                    {
                        uVar2 = rand();
                        uVar3 = rand();
                        FUN_80056670((int)((uVar2 & 3u) + 0x88u), (int)((uVar3 & 0x3Fu) + 0x10u), 0x1880);
                    }
                }
                if (0x1000 < S32(0x800941A0))
                {
                    W16((uint)(((int)param_1) + 0x1A), (ushort)3);
                }
                if (4 < (S16((uint)(((int)param_1) + 0x22))))
                {
                    W16((uint)(((int)param_1) + 0x1A), (ushort)4);
                    W8(0x80093DD9, (byte)0);
                }
                iVar5 = (int)(S16((uint)(((int)param_1) + 0x1E)));
                if ((iVar5 == 0) || ((S16((uint)(((int)param_1) + 0x1A))) == 2))
                {
                    goto LAB_80042730;
                }
            }
            else
            {
                if ((S16((uint)(((int)param_1) + 0x1A))) == 3)
                {
                    iVar5 = FUN_8001614c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), iVar5, iVar6);
                    iVar5 = (int)((uint)iVar5 - ((uint)U16(param_1 + 4 * 4)));
                    iVar6 = iVar5 * 0x10000;
                    if (0x1000 < ((iVar5 * 0x10000) >> 0x10))
                    {
                        iVar5 = 0x1000;
                        iVar6 = 0x10000000;
                    }
                    sVar1 = (short)iVar5;
                    if ((iVar6 >> 0x10) < -0x1000)
                    {
                        iVar5 = -0x1000;
                        sVar1 = (short)-0x1000;
                    }
                    W16(param_1 + 4 * 4, S16(param_1 + 4 * 4) + (sVar1 >> 3));
                    iVar6 = (S32(0x800941A0) + -0xC00) * 4;
                    if (0xC00 < (S32(0x800941A0) + -0xC00))
                    {
                        iVar6 = 0x3000;
                    }
                    W16((uint)(((int)param_1) + 0x12), (S16((uint)(((int)param_1) + 0x12))) + ((short)((iVar6 - (S16((uint)(((int)param_1) + 0x12)))) >> 4)));
                    uVar2 = (uint)(((U16((uint)(((int)param_1) + 0x16))) + 0x20) & 0x7FF);
                    W16((uint)(((int)param_1) + 0x16), (short)uVar2);
                    W32(param_1 + 2 * 4, (S16(param_1 + 8 * 4) * 0x10000) + (((short)U16(0x800802D0 + uVar2 * 2)) * 0x10));
                    if ((((uint)iVar5 + 0x3FFu) & 0xFFFFu) < 0x7FFu)
                    {
                        W16((uint)(((int)param_1) + 0x1A), (ushort)0);
                        W32(param_1 + 2 * 4, ((int)S16(param_1 + 8 * 4)) << 0x10);
                    }
                    goto LAB_80042730;
                }
                if ((S16((uint)(((int)param_1) + 0x1A))) != 4)
                {
                    goto LAB_80042730;
                }
                W32(0x800947C8, 0u);
                FUN_80041f5c((int)param_1, 0u, 0x7000u);
                if (0xBFF < S32(0x800941A0))
                {
                    goto LAB_80042730;
                }
                W32(param_1, 0x37u);
                if ((S16((uint)(((int)param_1) + 0x1E))) != 0)
                {
                    FUN_800567f8((uint)((S16((uint)(((int)param_1) + 0x1E))) + -1));
                }
                iVar5 = (int)S16(param_1 + 7 * 4);
                if (iVar5 == 0)
                {
                    goto LAB_80042730;
                }
            }
            FUN_800567f8((uint)(iVar5 + -1));
        }
    LAB_80042730:
        if (((int)U32(param_1 + 1 * 4)) < -0x10100000)
        {
            W32(param_1 + 1 * 4, 0xEFF00000u);
        }
        else if (0 < ((int)U32(param_1 + 1 * 4)))
        {
            W32(param_1 + 1 * 4, 0u);
        }
        return;
    }
}
