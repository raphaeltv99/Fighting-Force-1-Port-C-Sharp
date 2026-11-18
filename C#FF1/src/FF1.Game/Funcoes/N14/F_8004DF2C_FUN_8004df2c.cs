// PS1 0x8004DF2C  FUN_8004df2c
// Traduzido de: referencia/GAME/8004DF2C_FUN_8004df2c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004DF2C)]
    public static void FUN_8004df2c(int param_1)
    {
        int iVar1;
        int iVar2;
        uint uVar3;
        uint uVar4;
        uint uVar5;

        iVar1 = param_1 * 0xF4;
        W32(0x800947EC, param_1);
        if (0 < ((short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2)))))
        {
            // O C do Ghidra omite o argumento; a0 ainda contém param_1 no jal.
            FUN_8004db94(param_1);
        }
        if (S32(0x800944B8) == -1)
        {
            W32(0x800944B8, FUN_80056670(0xB5, 0, 0x1600));
            W32(0x800944C0, FUN_80056670(0xB8, 0xFF, 0x1800));
            W32(0x800944C4, FUN_80056670(0xBC, 0, 0x1900));
        }
        if (((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) - 0x10Eu) < 2u)
        {
            iVar2 = S32(0x800944BC) + 8;
            if (0xF7 < S32(0x800944BC))
            {
                goto LAB_8004e060;
            }
        }
        else
        {
            iVar2 = S32(0x800944BC) + -8;
            if (S32(0x800944BC) < 1)
            {
                goto LAB_8004e060;
            }
        }
        W32(0x800944BC, iVar2);
        FUN_80056840((uint)S32(0x800944B8), (iVar2 * 4) + 0x1400);
        FUN_80056f08((uint)S32(0x800944B8), S32(0x800944BC));
    LAB_8004e060:
        uVar4 = 0u;
        if (((U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 1u) != 0u)
        {
            FUN_80040cf4(param_1);
            uVar4 = 0xFFu;
            W32(0x800B4400 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 0xFFFFFFFEu);
        }
        FUN_80056f08((uint)S32(0x800944C0), (int)uVar4);
        if (((sbyte)(U8(0x800B438F + (uint)iVar1))) == 0)
        {
            if (((short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2)))) < 1)
            {
                if (((sbyte)(U8(0x800B4392 + (uint)iVar1))) != -1)
                {
                    W8(0x800B4390 + (uint)(((sbyte)(U8(0x800B4392 + (uint)iVar1))) * 0xF4), (byte)0xFF);
                    W8(0x800B4392 + (uint)iVar1, (byte)0xFF);
                }
                FUN_8001b8dc(param_1);
            }
            else if (((short)(U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)))) < 1)
            {
                uVar5 = U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4));
                if ((uVar5 & 0x800u) != 0u)
                {
                    W16(0x800B436A + (uint)((param_1 * 0x7A) * 2), (ushort)0);
                }
                if (((uVar5 & 1u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 1)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 2u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 2)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 4u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 3)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 8u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 4)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 0x10u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 5)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 0x20u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 6)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 0x40u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 7)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 0x80u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 8)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 0x100u) != 0u) && ((iVar2 = FUN_80048dbc(param_1, 9)) != 0))
                {
                    FUN_80052878(param_1);
                }
                if (((uVar5 & 0x400u) != 0u) && ((iVar2 = FUN_8004930c(param_1)) != 0))
                {
                    uVar3 = rand();
                    FUN_80056670((int)((uVar3 & 1u) + 0x21u), 0xFF, 0x1800);
                }
                if ((uVar5 & 0x1000u) != 0u)
                {
                    Despacho.Chamar(U32(0x800BB9B0 + (U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) * 4), (uint)param_1);
                    W16(0x800B436C + (uint)((param_1 * 0x7A) * 2), (U16(0x800B436C + (uint)((param_1 * 0x7A) * 2))) + 1);
                }
                iVar2 = FUN_80054c90(param_1);
                if (iVar2 == 0)
                {
                    Despacho.Chamar(U32(((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) * 4u) + (uint)(S32(0x800B43B8 + (uint)iVar1))), (uint)param_1);
                }
            }
            else
            {
                FUN_8004e3d8(param_1);
            }
        }
        else
        {
            iVar2 = ((sbyte)(U8(0x800B438F + (uint)iVar1))) + 1;
            W8(0x800B438F + (uint)iVar1, (sbyte)iVar2);
            if (0x3C < ((iVar2 * 0x1000000) >> 0x18))
            {
                W32(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4), 0u);
                W16(0x800B434C + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
            }
        }
        return;
    }
}
