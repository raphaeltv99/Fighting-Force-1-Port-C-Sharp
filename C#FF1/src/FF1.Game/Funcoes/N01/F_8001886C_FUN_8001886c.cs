// PS1 0x8001886C  FUN_8001886c
// Traduzido de: referencia/GAME/8001886C_FUN_8001886c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001886C)]
    public static bool FUN_8001886c()
    {
        bool bVar1;
        int iVar2;
        byte bVar3;

        bVar1 = true;
        if (S32(0x800940B0) == 1)
        {
            bVar3 = (byte)1;
        }
        else
        {
            bVar3 = (byte)((0 < S16(0x800B435A) ? 1 : 0));
            if (0 < S16(0x800B444E))
            {
                bVar3 = (byte)(bVar3 | 2);
            }
            if (bVar3 == 0)
            {
                if (S32(0x80093DD4) != 0)
                {
                    return false;
                }
                W32(0x80093DD4, 1u);
                return false;
            }
        }
        if (S32(Enderecos.g_level) == 0)
        {
            if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0xA000000))
            {
                bVar1 = false;
            }
            if ((bVar3 & 2) == 0)
            {
                return bVar1;
            }
            iVar2 = 0x9FFFFFF;
        }
        else
        {
            if (S32(Enderecos.g_level) == 1)
            {
                if (((bVar3 & 1) != 0) && (-0x7000000 < S32(0x800B4348)))
                {
                    bVar1 = false;
                }
                if ((bVar3 & 2) == 0)
                {
                    return bVar1;
                }
                if (S32(0x800B443C) < -0x6FFFFFF)
                {
                    return bVar1;
                }
                return false;
            }
            if (S32(Enderecos.g_level) == 2)
            {
                if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0x3200000))
                {
                    bVar1 = false;
                }
                if ((bVar3 & 2) == 0)
                {
                    return bVar1;
                }
                iVar2 = 0x31FFFFF;
            }
            else if (S32(Enderecos.g_level) == 3)
            {
                if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0x7C00000))
                {
                    bVar1 = false;
                }
                if ((bVar3 & 2) == 0)
                {
                    return bVar1;
                }
                iVar2 = 0x7BFFFFF;
            }
            else if (S32(Enderecos.g_level) == 5)
            {
                if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0x9100000))
                {
                    bVar1 = false;
                }
                if ((bVar3 & 2) == 0)
                {
                    return bVar1;
                }
                iVar2 = 0x90FFFFF;
            }
            else if (S32(Enderecos.g_level) == 6)
            {
                if ((((bVar3 & 1) != 0) && (((uint)S32(0x800B4340) + 0xC4FFFFFu) < 0xC27FFFFu)) && (S32(0x800B4348) < 0x4A80000))
                {
                    bVar1 = false;
                }
                if ((bVar3 & 2) == 0)
                {
                    return bVar1;
                }
                if (0xC27FFFEu < (U32(0x800B4434) + 0xC4FFFFFu))
                {
                    return bVar1;
                }
                iVar2 = 0x4A7FFFF;
            }
            else
            {
                if (S32(Enderecos.g_level) == 7)
                {
                    if (((bVar3 & 1) != 0) && (-0x1D100000 < S32(0x800B4340)))
                    {
                        bVar1 = false;
                    }
                    if ((bVar3 & 2) == 0)
                    {
                        return bVar1;
                    }
                    if (S32(0x800B4434) < -0x1D0FFFFF)
                    {
                        return bVar1;
                    }
                    return false;
                }
                if (S32(Enderecos.g_level) == 8)
                {
                    if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0x7400000))
                    {
                        bVar1 = false;
                    }
                    if ((bVar3 & 2) == 0)
                    {
                        return bVar1;
                    }
                    iVar2 = 0x73FFFFF;
                }
                else if (S32(Enderecos.g_level) == 9)
                {
                    if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0xEA00000))
                    {
                        bVar1 = false;
                    }
                    if ((bVar3 & 2) == 0)
                    {
                        return bVar1;
                    }
                    iVar2 = 0xE9FFFFF;
                }
                else if (S32(Enderecos.g_level) == 0xA)
                {
                    if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0x1AE00000))
                    {
                        bVar1 = false;
                    }
                    if ((bVar3 & 2) == 0)
                    {
                        return bVar1;
                    }
                    iVar2 = 0x1ADFFFFF;
                }
                else
                {
                    if (S32(Enderecos.g_level) != 0xB)
                    {
                        if (S32(Enderecos.g_level) == 0xD)
                        {
                            if ((bVar3 & 1) != 0)
                            {
                                // DAT_800b4340._2_2_ (meia-palavra alta): o assembly le "lh 0x2a(a2)" = 0x800B4342.
                                iVar2 = (int)(S16(0x800B4342));
                                if (0x1BFF < iVar2)
                                {
                                    W8(0x80093DE0, (byte)1);
                                }
                                if (iVar2 < 0xC01)
                                {
                                    W8(0x80093DE0, (byte)0);
                                }
                                if (((uint)iVar2 - 0xC01u) < 0xFFFu)
                                {
                                    bVar1 = false;
                                }
                            }
                            if ((bVar3 & 2) != 0)
                            {
                                // DAT_800b4434._2_2_ (meia-palavra alta): "lh 0x2a(a3)" = 0x800B4436; o conferidor nao
                                // resolve a3, entao a mesma meia-palavra sai do byte 34 (palavra mascarada e
                                // dividida por 0x10000, exato para multiplos de 0x10000).
                                iVar2 = (int)((S32(0x800B4434) & -0x10000) / 0x10000);
                                if (0x1BFF < iVar2)
                                {
                                    W8(0x80093DE0, (byte)1);
                                }
                                if (iVar2 < 0xC01)
                                {
                                    W8(0x80093DE0, (byte)0);
                                }
                                if (((uint)iVar2 - 0xC01u) < 0xFFFu)
                                {
                                    bVar1 = false;
                                }
                            }
                            if ((S32(0x80093E04) == 0) && bVar1)
                            {
                                W32(0x80093E04, 1u);
                            }
                            return 0xD2 < S32(0x80093E04);
                        }
                        if (S32(Enderecos.g_level) == 0xE)
                        {
                            return false;
                        }
                        if (S32(Enderecos.g_level) != 0x16)
                        {
                            return false;
                        }
                        iVar2 = FUN_80047434(0x1E900000) ? 1 : 0;
                        if (iVar2 != 0)
                        {
                            return false;
                        }
                        return true;
                    }
                    if (((bVar3 & 1) != 0) && (S32(0x800B4348) < 0x1C600000))
                    {
                        bVar1 = false;
                    }
                    if ((bVar3 & 2) == 0)
                    {
                        return bVar1;
                    }
                    iVar2 = 0x1C5FFFFF;
                }
            }
        }
        if (S32(0x800B443C) <= iVar2)
        {
            bVar1 = false;
        }
        return bVar1;
    }
}
