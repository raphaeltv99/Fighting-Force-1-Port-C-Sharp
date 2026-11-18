// PS1 0x80058634  FUN_80058634
// Traduzido de: referencia/GAME/80058634_FUN_80058634.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058634)]
    public static void FUN_80058634()
    {
        using var quadro = new Quadro(16); // FUN_800120bc escreve quatro words, mesmo com só local_1c sendo lido.
        short sVar1;
        uint uVar2;
        uint uVar3;
        int iVar4;
        uint uVar5;

        // MIPS 0x800586AC–B4 e 0x8005876C–7C confirma passos em bytes de 0x14 e 0x5C.
        DrawSync(0);
        LoadClut(0x800B50B8u, 0u, 0x1F3u);
        DrawSync(0);
        LoadImage(0x80093568u, 0x800A1990u);
        FUN_80067820();
        FUN_80011d9c();
        VSync(2);
        PutDispEnv(0x800947A0 + (uint)((S32(0x8008D4C4) & 1) * 0x14));
        FUN_80064684();
        iVar4 = 0x12 - S32(0x800941A8);
        if (iVar4 == 0)
        {
            trap(0x1C00u);
        }
        if ((iVar4 == -1) && ((S32(0x800941A8) & 1) == 0x4000000))
        {
            trap(0x1800u);
        }
        uVar5 = (uint)(S32(0x8008D4C4) & 1);
        sVar1 = (short)(((S32(0x800941A8) & 1) << 5) / iVar4);
        W16(0x800947A8 + (uVar5 * 0xAu) * 2, sVar1 + U16(0x80093D38));
        W16(0x800947AA + (uVar5 * 0xAu) * 2, sVar1 + U16(0x80093D3A));
        DrawOTagEnv((uint)S32(0x8008D4B8), 0x800B8938 + uVar5 * 0x5Cu);
        FUN_80011d50((uint)S32(0x8008D4B4));
        if (S32(Enderecos.g_level) < 0x1A)
        {
            FUN_800620bc();
        }
        if (0xBF < S32(0x80093DD4))
        {
            FUN_80061adc(0x80093570u, 0x6Eu);
        }
        if (((((int)S16(0x8001000C)) + ((int)S16(0x8001000E))) + ((int)S16(0x80010010))) != 0)
        {
            FUN_8006471c();
        }
        if (S32(0x80094190) != 0)
        {
            FUN_80064820();
        }
        FUN_80011d20(); // A função original não usa o a0=0 de 0x80058848.
        FUN_800101cc((int)S16(0x8008D492));
        FUN_800120bc(0u, 0, 0x7FFFu, quadro.Endereco);
        uVar3 = (uint)S32(0x8008D4AC);
        iVar4 = S32(0x8008D4A8);
        uVar2 = (uint)S32(0x8008D4A4);
        W32(0x8008D4D0, U32(quadro.Endereco + 4));
        if (S32(Enderecos.g_level) == 0)
        {
            goto LAB_80058bc0;
        }
        else if (S32(Enderecos.g_level) != 1)
        {
            if (S32(Enderecos.g_level) == 2)
            {
                FUN_800660dc();
                goto LAB_80058bd0;
            }
            if (S32(Enderecos.g_level) == 3)
            {
                FUN_80064c1c();
            }
            else if (S32(Enderecos.g_level) == 4)
            {
                FUN_80064f38();
            }
            else
            {
                if (S32(Enderecos.g_level) != 7)
                {
                    if (S32(Enderecos.g_level) == 0xA)
                    {
                        FUN_80064f38();
                        FUN_80064380();
                        goto LAB_80058bd0;
                    }
                    if ((((uint)S32(Enderecos.g_level) - 8u) < 2u) || (S32(Enderecos.g_level) == 0xB))
                    {
                        FUN_80065274();
                        FUN_80064380();
                        goto LAB_80058bd0;
                    }
                    if (((uint)S32(Enderecos.g_level) - 0xCu) < 2u)
                    {
                        FUN_80065918();
                        FUN_80064380();
                        goto LAB_80058bd0;
                    }
                    if (S32(Enderecos.g_level) == 0xE)
                    {
                        FUN_800659a8();
                        FUN_80064380();
                        goto LAB_80058bd0;
                    }
                    if (S32(Enderecos.g_level) == 0x11)
                    {
                        FUN_80065b3c();
                        FUN_80064380();
                        goto LAB_80058bd0;
                    }
                    if (S32(Enderecos.g_level) == 0x12)
                    {
                        FUN_8006494c();
                        W32(0x8008D4A4, (((int)((short)(U16(0x800802D0 + (uint)(((S32(0x80093DD0) & 0x7F) * 0x10) * 2))))) << 4) >> 2);
                        W32(0x8008D4A8, (S32(0x8008D4A8) + -0x3140000) >> 2);
                        W32(0x8008D4AC, (S32(0x80093DD0) << 0x17) >> 2);
                        FUN_80063eec();
                        W32(0x8008D4A4, uVar2);
                        W32(0x8008D4A8, iVar4);
                        W32(0x8008D4AC, uVar3);
                        goto LAB_80058bd0;
                    }
                    if (S32(Enderecos.g_level) != 0x13)
                    {
                        if (S32(Enderecos.g_level) == 0x16)
                        {
                            FUN_800660dc();
                            FUN_80064380();
                            goto LAB_80058bd0;
                        }
                        if (S32(Enderecos.g_level) == 0x17)
                        {
                            FUN_80066160();
                            goto LAB_80058bd0;
                        }
                        if (S32(Enderecos.g_level) != 0x18)
                        {
                            if (S32(Enderecos.g_level) == 0x1A)
                            {
                                FUN_8006686c();
                            }
                            else if ((((uint)S32(Enderecos.g_level) - 0x1Fu) < 2u) || (S32(Enderecos.g_level) == 0x21))
                            {
                                FUN_800664f0();
                            }
                            else
                            {
                                if (S32(Enderecos.g_level) != 0x22)
                                {
                                    goto LAB_80058bc0;
                                }
                                if (0x12C < S32(0x80093DD0))
                                {
                                    FUN_800667b8();
                                    goto LAB_80058bd0;
                                }
                                FUN_800660dc();
                            }
                            goto LAB_80058bc8;
                        }
                    }
                    FUN_80064c1c();
                    FUN_80064380();
                    goto LAB_80058bd0;
                }
                FUN_800655c0();
            }
        }
        goto LAB_80058bc8;
    LAB_80058bc0:
        FUN_8006494c();
    LAB_80058bc8:
        FUN_80063eec();
    LAB_80058bd0:
        if (S32(0x80093DD0) < 0x21)
        {
            iVar4 = (S32(0x80093DD0) * 8) + -0x100;
            FUN_80011ccc(iVar4, iVar4, iVar4); // 0x80058BE8–F4 mantém o mesmo valor em a0/a1/a2.
        }
        return;
    }
}
