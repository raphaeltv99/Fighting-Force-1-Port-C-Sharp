// PS1 0x80052944  FUN_80052944
// Traduzido de: referencia/GAME/80052944_FUN_80052944.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052944)]
    public static void FUN_80052944(int param_1)
    {
        using var quadro = new Quadro(136);   // moldura MIPS completa
        sbyte cVar1;
        short sVar2;
        ushort uVar3;
        int iVar4;
        uint uVar5;
        uint uVar6;
        int iVar7;
        uint uVar8;
        uint uVar9;
        int iVar10;
        uint endLocal68 = quadro.Endereco + 32;
        uint endLocal64 = quadro.Endereco + 36;
        uint endLocal60 = quadro.Endereco + 40;
        uint endLocal58 = quadro.Endereco + 48;
        uint endLocal54 = quadro.Endereco + 52;
        uint endLocal50 = quadro.Endereco + 56;
        uint endLocal48 = quadro.Endereco + 64;
        uint endLocal44 = quadro.Endereco + 68;
        uint endLocal40 = quadro.Endereco + 72;
        uint endLocal38 = quadro.Endereco + 80;
        uint endLocal34 = quadro.Endereco + 84;
        uint endLocal30 = quadro.Endereco + 88;
        iVar4 = param_1 * 0xF4;
        iVar10 = (int)((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))));
        uVar9 = U32(0x800B3BE8 + (uint)(iVar10 * 4));
        W32(0x800947EC, param_1);
        if (((U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))) == 0x30) && (((U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) & 2u) == 0u))
        {
            FUN_8004d64c(param_1, 0, (int)endLocal68);
            FUN_8004141c(0x36B, S32(endLocal68), S32(endLocal64), S32(endLocal60), U32(endLocal58), U32(endLocal54), U32(endLocal50));
            FUN_8004141c(0x36B, S32(endLocal48), S32(endLocal44), S32(endLocal40), U32(endLocal38), U32(endLocal34), U32(endLocal30));
        }
        if (((sbyte)(U8(0x800B438F + (uint)iVar4))) != 0)
        {
            iVar10 = ((sbyte)(U8(0x800B438F + (uint)iVar4))) + 1;
            W8(0x800B438F + (uint)iVar4, (sbyte)iVar10);
            uVar3 = U16(0x80092930);
            if (0x3C < ((iVar10 * 0x1000000) >> 0x18))
            {
                W32(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4), 0u);
                W16(0x800B434C + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
                if ((uVar3 & 1) != 0)
                {
                    if ((U8(0x8007F840 + (uint)((uVar3 >> 1) & 7))) == 0)
                    {
                        iVar10 = (int)rand();
                        iVar4 = iVar10;
                        if (iVar10 < 0)
                        {
                            iVar4 = iVar10 + 3;
                        }
                        iVar4 = (iVar10 + ((iVar4 >> 2) * -4)) + 0x251;
                    }
                    else
                    {
                        uVar5 = rand();
                        iVar4 = (int)((uVar5 & 1u) + 0x24Eu);
                    }
                    FUN_80016654(iVar4, (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), 0, (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))));
                }
                W16(0x80092930, U16(0x80092930) + 1);
            }
            if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x1000u) == 0u)
            {
                return;
            }
            Despacho.Chamar(U32(0x800BB9B0 + (U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) * 4), (uint)param_1);
            W16(0x800B436C + (uint)((param_1 * 0x7A) * 2), (U16(0x800B436C + (uint)((param_1 * 0x7A) * 2))) + 1);
            return;
        }
        sVar2 = (short)(U16(0x800B435A + (uint)((param_1 * 0x7A) * 2)));
        if (sVar2 < 1)
        {
            if (((sbyte)(U8(0x800B4392 + (uint)iVar4))) != -1)
            {
                W8(0x800B4390 + (uint)(((sbyte)(U8(0x800B4392 + (uint)iVar4))) * 0xF4), (byte)0xFF);
                W8(0x800B4392 + (uint)iVar4, (byte)0xFF);
            }
            FUN_8001b8dc(param_1);
            return;
        }
        if (((iVar10 == 0x35) && ((S32(0x80093DD0) & 3) == 0)) && (((int)sVar2) < (((short)(U16(0x800B4360 + (uint)((param_1 * 0x7A) * 2)))) + -1)))
        {
            W16(0x800B435A + (uint)((param_1 * 0x7A) * 2), sVar2 + 1);
        }
        if (0 < ((short)(U16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)))))
        {
            FUN_80053034(param_1);
            return;
        }
        if (S8(0x800B4390 + (uint)iVar4) == -1)
        {
            goto LAB_80052cec;
        }
        if (((U32(0x800B4394 + (uint)((param_1 * 0x3D) * 4))) & 0xFFFF00u) != 0xFFFF00u)
        {
            FUN_80017e30(param_1);
        }
        bool condicao = S32(0x80093DD0) < (int)U32(0x800B43C8 + (uint)(param_1 * 0x3D * 4));
        if (!condicao)
        {
            cVar1 = (sbyte)U8(0x800B4393 + (uint)iVar4);
            byte decrementado = unchecked((byte)(cVar1 - 1));
            W8(0x800B4393 + (uint)iVar4, decrementado);
            condicao = -1 < unchecked((int)((uint)decrementado << 0x18));
        }
        iVar7 = (int)U32(0x800B4324 + (uint)(param_1 * 0x3D * 4));
        // conferir-ignora: LAB_80052c88 foi absorvido pela condição equivalente abaixo para evitar goto para dentro de bloco.
        if (condicao || iVar7 != 0xAB)
        {
            if (iVar7 != 0x8B)
            {
                FUN_8004ada8((int)((sbyte)(U8(0x800B4390 + (uint)iVar4))), param_1);
            }
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
            {
                goto LAB_80052cec;
            }
            if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0xACu)
            {
                uVar8 = 0x4Du;
            }
            else
            {
                if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x4Du)
                {
                    W32(0x800B431C + (uint)((param_1 * 0x3D) * 4), 0u);
                    goto LAB_80052cec;
                }
                uVar8 = 0xABu;
            }
        }
        else
        {
            uVar8 = 0x24u;
        }
        FUN_8004c4d8((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)), (int)uVar9, (int)uVar8);
    LAB_80052cec:
        uVar5 = U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4));
        if ((uVar5 & 0x800u) != 0u)
        {
            W16(0x800B436A + (uint)((param_1 * 0x7A) * 2), (ushort)0);
        }
        if (((uVar5 & 1u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 1)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 2u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 2)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 4u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 3)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 8u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 4)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 0x10u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 5)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 0x20u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 6)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 0x40u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 7)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 0x80u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 8)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 0x100u) != 0u) && ((iVar7 = FUN_80048dbc(param_1, 9)) != 0))
        {
            FUN_80052878(param_1);
        }
        if (((uVar5 & 0x400u) != 0u) && ((iVar7 = FUN_8004930c(param_1)) != 0))
        {
            uVar6 = rand();
            FUN_80056670((int)((uVar6 & 1u) + 0x21u), 0xFF, 0x1800);
        }
        if ((uVar5 & 0x1000u) != 0u)
        {
            Despacho.Chamar(U32(0x800BB9B0 + (U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) * 4), (uint)param_1);
            W16(0x800B436C + (uint)((param_1 * 0x7A) * 2), (U16(0x800B436C + (uint)((param_1 * 0x7A) * 2))) + 1);
        }
        iVar7 = 0x34;
        if ((uVar5 & 0x4000u) != 0u)
        {
            uVar9 = 0x60u;
            if (iVar10 == 0x31)
            {
                iVar7 = 0x57;
                uVar9 = 0xFFu;
            }
            uVar5 = rand();
            FUN_80056670((int)((uint)iVar7 + (uVar5 & 3u)), (int)uVar9, 0x1800);
        }
        iVar10 = FUN_80054c90(param_1);
        if (iVar10 == 0)
        {
            Despacho.Chamar(U32(((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) * 4u) + (uint)(S32(0x800B43B8 + (uint)iVar4))), (uint)param_1);
        }
        return;
    }
}
