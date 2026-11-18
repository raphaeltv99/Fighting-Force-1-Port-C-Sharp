// PS1 0x8005DBBC  FUN_8005dbbc
// Traduzido de: referencia/GAME/8005DBBC_FUN_8005dbbc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005DBBC)]
    public static uint FUN_8005dbbc()
    {
        bool bVar1;
        byte bVar2;
        uint uVar3;
        int iVar4;
        int iVar5;
        uint puVar6;   // byte*
        uint uVar7;

        uVar7 = (uint)((U8(0x80093DD8) & 2) != 0 ? 1 : 0);
        FUN_800678e8();
        FUN_8005703c();
        do
        {
            FUN_80058634();
            FUN_8005c2a0();
            FUN_80058c14();
            uVar3 = (uint)(FUN_8005f5ac((int)U32(Enderecos.pad_ids + uVar7 * 4)));
        } while ((uVar3 & 8u) != 0u);
        do
        {
            FUN_80058634();
            FUN_8005c2a0();
            FUN_80058c14();
            uVar3 = (uint)(FUN_8005f5ac((int)U32(Enderecos.pad_ids + uVar7 * 4)));
            if (S8(0x80094114) == -1)
            {
                W8(0x80093DD8, U8(0x80093DD8) | ((byte)(4 << (int)uVar7)));
            }
            else
            {
                W8(0x80093DD8, U8(0x80093DD8) & (~((byte)(4 << (int)uVar7))));
            }
            if ((uVar3 & 8u) != 0u)
            {
                W8(0x80093DD8, U8(0x80093DD8) & (~((byte)(1 << (int)uVar7))));
            }
            bVar1 = false;
            if ((uVar3 & 1u) != 0u)
            {
                bVar2 = (byte)(4 << (int)uVar7);
                do
                {
                    uVar3 = (uint)(FUN_8005f5ac((int)U32(Enderecos.pad_ids + uVar7 * 4)));
                    if (S8(0x80094114) == -1)
                    {
                        W8(0x80093DD8, U8(0x80093DD8) | bVar2);
                    }
                    else
                    {
                        W8(0x80093DD8, U8(0x80093DD8) & (~bVar2));
                    }
                    if (((uVar3 & 0x80u) != 0u) && (bVar1))
                    {
                        bVar1 = false;
                        FUN_8004f468();
                    }
                    if (((uVar3 & 0x20u) != 0u) && (!(bVar1)))
                    {
                        bVar1 = true;
                        FUN_8004f468();
                    }
                    FUN_80067d3c();
                    FUN_80061120();
                    FUN_80058634();
                    FUN_8005c2a0();
                    iVar4 = FUN_8005efb8((uint)S32(0x800924F0));
                    iVar5 = FUN_8005efb8((uint)S32(0x800924EC));
                    puVar6 = 0x80093BF0u;
                    iVar4 = ((0x140 - iVar4) - iVar5) >> 1;
                    if (!(bVar1))
                    {
                        puVar6 = 0x80093BE4u;
                    }
                    FUN_80062c0c((uint)S32(0x800924EC), iVar4, 0xA0u, puVar6);
                    puVar6 = 0x80093BF0u;
                    if (bVar1)
                    {
                        puVar6 = 0x80093BE4u;
                    }
                    iVar5 = FUN_8005efb8((uint)S32(0x800924EC));
                    FUN_80062c0c((uint)S32(0x800924F0), (iVar4 + iVar5) + 0xA, 0xA0u, puVar6);
                    FUN_80061adc((uint)S32(0x80094694), 0xD6u);
                    FUN_80058c14();
                } while ((uVar3 & 0x4000u) == 0u);
                FUN_8004f490();
                do
                {
                    uVar3 = (uint)(FUN_8005f5ac((int)U32(Enderecos.pad_ids + uVar7 * 4)));
                } while ((uVar3 & 0x4000u) != 0u);
                if (bVar1)
                {
                    bVar2 = (byte)(4 << (int)uVar7);
                    do
                    {
                        uVar3 = (uint)(FUN_8005f5ac((int)U32(Enderecos.pad_ids + uVar7 * 4)));
                        if (S8(0x80094114) == -1)
                        {
                            W8(0x80093DD8, U8(0x80093DD8) | bVar2);
                        }
                        else
                        {
                            W8(0x80093DD8, U8(0x80093DD8) & (~bVar2));
                        }
                        if (((uVar3 & 0x80u) != 0u) && (bVar1))
                        {
                            bVar1 = false;
                            FUN_8004f468();
                        }
                        if (((uVar3 & 0x20u) != 0u) && (!(bVar1)))
                        {
                            bVar1 = true;
                            FUN_8004f468();
                        }
                        FUN_80067d3c();
                        FUN_80061120();
                        FUN_80058634();
                        FUN_8005c2a0();
                        FUN_80061adc((uint)S32(0x800924F4), 0x96u);
                        puVar6 = 0x80093BF0u;
                        if (!(bVar1))
                        {
                            puVar6 = 0x80093BE4u;
                        }
                        FUN_80062c0c((uint)S32(0x800924D8), 0x6E, 0xA0u, puVar6);
                        puVar6 = 0x80093BF0u;
                        if (bVar1)
                        {
                            puVar6 = 0x80093BE4u;
                        }
                        FUN_80062c0c((uint)S32(0x800924DC), 0xAA, 0xA0u, puVar6);
                        FUN_80061adc((uint)S32(0x80094694), 0xD6u);
                        FUN_80058c14();
                    } while ((uVar3 & 0x4000u) == 0u);
                    FUN_8004f490();
                    if (!(bVar1))
                    {
                        iVar4 = 0;
                        do
                        {
                            VSync(2);
                            iVar4 = iVar4 + 1;
                        } while (iVar4 < 0x3C);
                        return 1u;
                    }
                }
                else
                {
                    W8(0x80093DD8, (byte)0);
                }
            }
            if (U8(0x80093DD8) == 0)
            {
                do
                {
                    FUN_80058634();
                    FUN_8005c2a0();
                    FUN_80058c14();
                    uVar3 = (uint)(FUN_8005f5ac((int)U32(Enderecos.pad_ids + uVar7 * 4)));
                    if (S8(0x80094114) == -1)
                    {
                        W8(0x80093DD8, U8(0x80093DD8) | ((byte)(4 << (int)uVar7)));
                    }
                } while ((uVar3 & 8u) != 0u);
                FUN_80058634();
                FUN_8005c2a0();
                FUN_80058c14();
                FUN_80067908();
                FUN_800570f0();
                return 0u;
            }
        } while (true);
    }
}
