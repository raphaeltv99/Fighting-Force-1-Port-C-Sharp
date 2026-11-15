// PS1 0x80044D90  FUN_80044d90
// Traduzido de: referencia/GAME/80044D90_FUN_80044d90.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80044D90)]
    public static void FUN_80044d90(uint param_1)   // param_1: uint*
    {
        ushort uVar1;
        int iVar2;
        short sVar3;
        int iVar4;
        uint uVar5;
        uint puVar6;   // ushort*
        int iVar7;
        uint uVar8;
        uint uVar9;
        int iVar10;
        int iVar11;

        if (S32(0x80091BF8) == 2)
        {
            iVar10 = 0;
            do
            {
                uVar1 = (ushort)rand();
                W16(0x800B9F40 + (uint)((iVar10 * 4) * 2), (uVar1 & 0xFFF) + 0x3000);
                W16(0x800B9F42 + (uint)((iVar10 * 4) * 2), (ushort)0);
                W16(0x800B9F44 + (uint)((iVar10 * 4) * 2), (ushort)0);
                iVar7 = iVar10 * 4;
                iVar10 = iVar10 + 1;
                W16(0x800B9F46 + (uint)(iVar7 * 2), (ushort)0);
            } while (iVar10 < 0x20);
            W32(param_1 + 2 * 4, 0xF4000000u);
            W16((uint)(((int)param_1) + 0x1A), (ushort)0);
            W32(0x80091BF8, 3u);
        }
        iVar10 = 0;
        if (S32(0x80091BF8) != 0)
        {
            iVar7 = 0;
            uVar9 = (uint)(U16((uint)(((int)param_1) + 6)));
            uVar8 = (uint)(U16((uint)(((int)param_1) + 0xA)));
            sVar3 = S16((uint)(((unchecked((int)0x800B4344u)) + (S16(param_1 + 6 * 4) * 0xF4)) + 2));
            iVar11 = 0;
            puVar6 = 0x800B9F40u;
            do
            {
                if ((S16((uint)(((int)param_1) + 0x1A))) == 0)
                {
                    W16(puVar6, U16(puVar6) + U16(puVar6 + 1 * 2));
                    if (((short)uVar8) < sVar3)
                    {
                        W16(puVar6 + 1 * 2, (ushort)0);
                        W16(puVar6, (ushort)0);
                    }
                    iVar4 = (int)((short)U16(puVar6));
                    if (iVar4 < 0)
                    {
                        iVar4 = -iVar4;
                    }
                    iVar4 = ((int)((short)U16(puVar6 + 1 * 2))) * (0x8000 - iVar4);
                    if (iVar4 < 0)
                    {
                        iVar4 = iVar4 + 0x3FFFF;
                    }
                    iVar2 = ((short)(U16(0x800802D0 + (uint)((U16(puVar6) >> 5) * 2)))) * 0x60;
                    if (iVar2 < 0)
                    {
                        iVar2 = iVar2 + 0x1FFF;
                    }
                    W16(puVar6 + 1 * 2, U16(puVar6 + 1 * 2) - (((short)(iVar4 >> 0x12)) + ((short)(iVar2 >> 0xD))));
                    iVar4 = iVar7;
                    if (-1 < iVar7)
                    {
                        iVar4 = -iVar7;
                    }
                    if ((iVar4 + 0x30000) < 1)
                    {
                        W16(puVar6 + 1 * 2, (ushort)0);
                    }
                    else
                    {
                        W16(puVar6 + 1 * 2, (ushort)((((int)((short)U16(puVar6 + 1 * 2))) * (iVar4 + 0x30000)) / 0x30000));
                    }
                    iVar7 = iVar7 + ((short)U16(puVar6));
                    uVar5 = (uint)((iVar7 >> 4) & 0xFFE);
                    uVar9 = uVar9 + (uint)(((S16(0x800802D0u + uVar5)) * 3) >> 0xA);
                    uVar8 = uVar8 + (uint)(((S16(0x800806D0u + uVar5)) * 3) >> 0xA);
                    W16(puVar6 + 2 * 2, (ushort)uVar9);
                    W16(puVar6 + 3 * 2, (ushort)uVar8);
                }
                else if ((S16((uint)(((int)param_1) + 0x1A))) == 1)
                {
                    W16(puVar6, (ushort)0);
                }
                else
                {
                    W16(puVar6 + 3 * 2, U16(puVar6 + 3 * 2) - U16(puVar6));
                    uVar1 = U16(puVar6);
                    W16(puVar6, uVar1 + 4);
                    if (0x40 < ((short)(uVar1 + 4)))
                    {
                        W16(puVar6, (ushort)0x40);
                    }
                    if (((short)U16(puVar6 + 3 * 2)) < ((short)(U16((uint)(((int)param_1) + 0xA)))))
                    {
                        W16(puVar6 + 3 * 2, U16((uint)(((int)param_1) + 0xA)));
                    }
                    else
                    {
                        iVar10 = iVar10 + 1;
                    }
                }
                iVar11 = iVar11 + 1;
                puVar6 = puVar6 + 4 * 2;
            } while (iVar11 < 0x20);
            sVar3 = S16((uint)(((int)param_1) + 0x1A));
            if ((sVar3 == 2) && (iVar10 == 0))
            {
                W32(param_1, 0xFFFFFFFFu);
                sVar3 = S16((uint)(((int)param_1) + 0x1A));
            }
            if (sVar3 == 1)
            {
                W16((uint)(((int)param_1) + 0x1A), (ushort)2);
            }
        }
        return;
    }
}
