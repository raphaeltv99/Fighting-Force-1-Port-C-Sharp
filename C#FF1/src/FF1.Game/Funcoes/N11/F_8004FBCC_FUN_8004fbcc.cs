// PS1 0x8004FBCC  FUN_8004fbcc
// Traduzido de: referencia/GAME/8004FBCC_FUN_8004fbcc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// conferir-ignora: 0x13 0x14 0x15 0x16 0x17 — índices inválidos do Ghidra; os três sw em 0x8004FD88–0x8004FD90 usam -0x30/-0x2C/-0x28.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004FBCC)]
    public static uint FUN_8004fbcc()
    {
        short sVar1;
        ushort uVar2;
        int iVar3;
        uint uVar4;
        int iVar5;
        int iVar6;
        uint piVar7;   // int*
        uint psVar8;   // short*
        int iVar9;
        uint puVar10;   // uint*
        ushort uVar11;
        uint puVar12;   // uint*

        W32(0x80093D68, 0u);
        memset(Enderecos.g_chars, 0, 0x7A0);
        reset_game_vars();
        W32(0x80093D50, 0u);
        find_player_pads();
        iVar3 = FUN_80069f78() ? 1 : 0;
        uVar4 = 1u;
        if (iVar3 == 0)
        {
            FUN_8005eccc((short)0x40);
            FUN_80018318();
            FUN_80013a30();
            FUN_80013848();
            W32(Enderecos.g_level, 0x1Au);
            FUN_80061448(0x1F, 0x116000u);
            W32(0x800946BC, S32(0x800B3E68));
            Despacho.Chamar(U32(0x800A86D8 + (uint)(S32(Enderecos.g_level) * 4)));
            FUN_80060394(1);
            FUN_80056ccc(0xC5u);
            W16(0x800B434C, (ushort)3);
            W16(0x800B4534, (ushort)1);
            W16(0x800B4440, (ushort)0);
            W16(0x800B4628, (ushort)2);
            FUN_80040aa0();
            W32(0x80092784, S32(0x800940B0));
            psVar8 = 0x800B434Cu;
            uVar11 = (ushort)0xFF40;
            uVar2 = (ushort)0x740;
            puVar12 = Enderecos.g_chars;
            do
            {
                W16(psVar8 + 2 * 2, uVar2);
                W8(psVar8 + 35 * 2, (byte)0xFF);
                W16(psVar8 + 3 * 2, (ushort)0);
                W16(psVar8 + 4 * 2, (ushort)0);
                W16(psVar8 + 1 * 2, (ushort)0);
                W16(psVar8 + 5 * 2, S16(psVar8 + 2 * 2));
                W32(psVar8 - 6 * 2, S16(0x800802D0 + (uint)(S16(psVar8 + 2 * 2) * 2)) << 0xA);
                W32(psVar8 - 2 * 2, S16(0x800802D0 + (((uint)S16(psVar8 + 2 * 2) + 0x200u) & 0x7FFu) * 2) * -0x400 + -0xD000000);
                W32(puVar12, 0u);
                sVar1 = S16(psVar8);
                // 0x8004FD88–0x8004FD90: três sw, apesar dos seis shorts com índices inválidos no C.
                W32(psVar8 - 0x30, 0xFFFFFFFFu);
                W32(psVar8 - 0x2C, 0u);
                W32(psVar8 - 0x28, 0x45u);
                uVar11 = (ushort)(uVar11 + 0x80);
                psVar8 = psVar8 + 122 * 2;
                puVar10 = puVar12 + 61 * 4;
                FUN_80019f00(puVar12, (int)U32(0x800B3BE8 + (uint)(sVar1 * 4)), 0x45);
                uVar2 = (ushort)(uVar11 & 0x7FF);
                puVar12 = puVar10;
            } while (puVar10 < 0x800B46E8u);
            find_player_pads();
            FUN_8005fb00(0);
            FUN_8005fb00(1);
            FUN_8006a50c();
            FUN_80057630();
            W16(0x8008D492, (ushort)0xD100);
            W32(0x8008D4A8, 0xFEF00000u);
            W16(0x800941A6, (ushort)0);
            W16(0x8009419C, (ushort)0);
            W32(0x800942D8, 0u);
            W32(0x800942D0, 0u);
            W32(0x800942C8, 0u);
            W32(0x8009447C, 0u);
            W32(0x80094478, 0u);
            W32(0x80094474, 0u);
            W16(0x8008D490, (ushort)0);
            W32(0x8008D4A4, 0u);
            W32(0x8008D4AC, 0xEF800000u);
            FUN_8004f980(0x8008D4A4u, (short)0, (short)-0x2F00);
            FUN_80063870(0x18);
            W32(0x80092788, 0u);
            W32(0x8009278C, 0u);
            W8(0x80093CF8, (byte)0);
            W32(0x80092738, FUN_80056670(0, 0, 0x1F00));
            W32(0x80092744, FUN_80056670(1, 0, 0x1F00));
            W32(0x80092794, 0xFFFFFFFFu);
            W32(0x80092790, 0xFFFFFFFFu);
            W32(0x800927EC, 0x80050270u);
            W32(0x80092770, 0u);
            W32(0x8009276C, 0u);
            W32(0x80092778, 0u);
            W32(0x80092774, 0u);
            W8(0x80094000, (byte)0);
            W32(0x80092730, 0u);
            W32(0x8009272C, 0u);
            W32(0x80092734, 0u);
            do
            {
                do
                {
                    FUN_80058c14();
                    FUN_8004f520();
                    W32(0x80093DD0, S32(0x80093DD0) + 1);
                    W16(0x80093D34, U16(0x8008D490));
                    W16(0x80093D36, U16(0x8008D492));
                    W32(0x80093D28, S32(0x8008D4A4));
                    W32(0x80093D2C, S32(0x8008D4A8));
                    W32(0x80093D30, S32(0x8008D4AC));
                    FUN_80058634();
                    if (S32(0x80092788) == 0)
                    {
                        Despacho.Chamar(U32(0x800927EC));
                    }
                    if (S32(0x80092734) == 0)
                    {
                        iVar3 = 0;
                        FUN_8001e168();
                        FUN_80050cc8();
                        FUN_80058e24(0x8009277Cu, S32(0x80092784));
                        piVar7 = 0x800B89F0u;
                        if (0 < S32(0x8009403C))
                        {
                            do
                            {
                                if ((U32(0x800BBF78 + (uint)(S32(piVar7) * 4))) != 0u)
                                {
                                    Despacho.Chamar(U32(0x800BBF78 + (uint)(S32(piVar7) * 4)), piVar7);
                                }
                                iVar3 = iVar3 + 1;
                                piVar7 = piVar7 + 9 * 4;
                            } while (iVar3 < S32(0x8009403C));
                        }
                        iVar3 = 0;
                        FUN_8005c17c();
                        FUN_8001ee44();
                        FUN_80011d20();
                        FUN_800101cc(S16(0x8008D492));
                        piVar7 = 0x8009276Cu;
                        puVar12 = Enderecos.pad_ids;
                        FUN_8001033c(S16(0x8008D490));
                        FUN_8001ef68();
                        FUN_8001edb8();
                        FUN_8001ed1c();
                        do
                        {
                            uVar2 = (ushort)(FUN_8005f5ac((int)U32(puVar12)));
                            if (uVar2 != 0)
                            {
                                W32(piVar7, S32(0x80093DD0));
                            }
                            if ((uVar2 & 0x8680) != 0x8680)
                            {
                                W32(0x80092774 + (uint)(iVar3 * 4), S32(0x80093DD0));
                            }
                            piVar7 = piVar7 + 1 * 4;
                            iVar3 = iVar3 + 1;
                            puVar12 = puVar12 + 1 * 4;
                        } while (iVar3 < 2);
                        if (S8(0x80094000) != 0)
                        {
                            W32(Enderecos.g_level, (int)S8(0x800947D4));
                            W32(0x800940B0, (int)S8(0x80094816));
                            goto LAB_80050238;
                        }
                    }
                    else
                    {
                        W32(0x80092734, 0u);
                    }
                } while (S32(0x80092788) == 0);
                iVar9 = S32(0x8009278C) + -0xF;
                W32(0x8009278C, S32(0x8009278C) + 1);
                iVar3 = iVar9 * 8;
                if (iVar9 < 0)
                {
                    iVar3 = 0;
                }
                iVar3 = 0x100 - iVar3;
                if (iVar3 < 0)
                {
                    iVar3 = 0;
                }
                FUN_8005ee58(iVar3);
                iVar3 = S32(0x80092784);
            } while (S32(0x8009278C) != 0x30);
            iVar9 = 0;
            if (0 < S32(0x80092784))
            {
                piVar7 = 0x8009277Cu;
                iVar6 = 0;
                do
                {
                    iVar5 = S32(piVar7);
                    piVar7 = piVar7 + 1 * 4;
                    iVar9 = iVar9 + 1;
                    W16((uint)((unchecked((int)0x800B434Cu)) + iVar6), (short)(U32(0x800927A4 + (uint)(iVar5 * 4))));
                    iVar6 = iVar6 + 0xF4;
                } while (iVar9 < iVar3);
            }
            if ((S32(0x80093D68) & 2) == 0)
            {
                W32(Enderecos.g_level, 0u);
            }
            else
            {
                W32(Enderecos.g_level, S32(0x800927B4));
            }
            W32(0x800940B0, S32(0x80092784));
        LAB_80050238:
            W32(0x80093D1C, 0xFFFFFFFFu);
            FUN_8005f214();
            FUN_80056ecc();
            uVar4 = 0u;
        }
        return uVar4;
    }
}
