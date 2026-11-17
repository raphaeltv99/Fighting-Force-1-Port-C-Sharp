// PS1 0x8006C178  FUN_8006c178
// Traduzido de: referencia/GAME/8006C178_FUN_8006c178.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006C178)]
    public static uint FUN_8006c178(ushort param_1)
    {
        uint uVar1;

        if (param_1 == 0x7682)
        {
            uVar1 = 0x57u;
        }
        else if (param_1 < 0x7683)
        {
            if (param_1 == 0x6682)
            {
                uVar1 = 0x47u;
            }
            else if (param_1 < 0x6683)
            {
                if (param_1 == 0x5782)
                {
                    uVar1 = 0x38u;
                }
                else if (param_1 < 0x5783)
                {
                    if (param_1 == 0x5382)
                    {
                        uVar1 = 0x34u;
                    }
                    else if (param_1 < 0x5383)
                    {
                        if (param_1 == 0x5082)
                        {
                            uVar1 = 0x31u;
                        }
                        else if (param_1 < 0x5083)
                        {
                            uVar1 = 0x30u;
                            if (param_1 != 0x4F82)
                            {
                                uVar1 = 0x20u;
                            }
                        }
                        else
                        {
                            uVar1 = 0x32u;
                            if (param_1 != 0x5182)
                            {
                                uVar1 = 0x20u;
                            }
                        }
                    }
                    else if (param_1 == 0x5582)
                    {
                        uVar1 = 0x36u;
                    }
                    else if (param_1 < 0x5583)
                    {
                        uVar1 = 0x35u;
                        if (param_1 != 0x5482)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                    else
                    {
                        uVar1 = 0x37u;
                        if (param_1 != 0x5682)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                }
                else if (param_1 == 0x6282)
                {
                    uVar1 = 0x43u;
                }
                else if (param_1 < 0x6283)
                {
                    if (param_1 == 0x6082)
                    {
                        uVar1 = 0x41u;
                    }
                    else if (param_1 < 0x6083)
                    {
                        uVar1 = 0x39u;
                        if (param_1 != 0x5882)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                    else
                    {
                        uVar1 = 0x42u;
                        if (param_1 != 0x6182)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                }
                else if (param_1 == 0x6482)
                {
                    uVar1 = 0x45u;
                }
                else if (param_1 < 0x6483)
                {
                    uVar1 = 0x44u;
                    if (param_1 != 0x6382)
                    {
                        uVar1 = 0x20u;
                    }
                }
                else
                {
                    uVar1 = 0x46u;
                    if (param_1 != 0x6582)
                    {
                        uVar1 = 0x20u;
                    }
                }
            }
            else if (param_1 == 0x6E82)
            {
                uVar1 = 0x4Fu;
            }
            else if (param_1 < 0x6E83)
            {
                if (param_1 == 0x6A82)
                {
                    uVar1 = 0x4Bu;
                }
                else if (param_1 < 0x6A83)
                {
                    if (param_1 == 0x6882)
                    {
                        uVar1 = 0x49u;
                    }
                    else if (param_1 < 0x6883)
                    {
                        uVar1 = 0x48u;
                        if (param_1 != 0x6782)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                    else
                    {
                        uVar1 = 0x4Au;
                        if (param_1 != 0x6982)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                }
                else if (param_1 == 0x6C82)
                {
                    uVar1 = 0x4Du;
                }
                else if (param_1 < 0x6C83)
                {
                    uVar1 = 0x4Cu;
                    if (param_1 != 0x6B82)
                    {
                        uVar1 = 0x20u;
                    }
                }
                else
                {
                    uVar1 = 0x4Eu;
                    if (param_1 != 0x6D82)
                    {
                        uVar1 = 0x20u;
                    }
                }
            }
            else if (param_1 == 0x7282)
            {
                uVar1 = 0x53u;
            }
            else if (param_1 < 0x7283)
            {
                if (param_1 == 0x7082)
                {
                    uVar1 = 0x51u;
                }
                else if (param_1 < 0x7083)
                {
                    uVar1 = 0x50u;
                    if (param_1 != 0x6F82)
                    {
                        uVar1 = 0x20u;
                    }
                }
                else
                {
                    uVar1 = 0x52u;
                    if (param_1 != 0x7182)
                    {
                        uVar1 = 0x20u;
                    }
                }
            }
            else if (param_1 == 0x7482)
            {
                uVar1 = 0x55u;
            }
            else if (param_1 < 0x7483)
            {
                uVar1 = 0x54u;
                if (param_1 != 0x7382)
                {
                    uVar1 = 0x20u;
                }
            }
            else
            {
                uVar1 = 0x56u;
                if (param_1 != 0x7582)
                {
                    uVar1 = 0x20u;
                }
            }
        }
        else if (param_1 == 0x8B82)
        {
            uVar1 = 0x6Bu;
        }
        else if (param_1 < 0x8B83)
        {
            if (param_1 == 0x8382)
            {
                uVar1 = 0x63u;
            }
            else if (param_1 < 0x8383)
            {
                if (param_1 == 0x8144)
                {
                    uVar1 = 0x2Eu;
                }
                else if (param_1 < 0x8145)
                {
                    if (param_1 == 0x7882)
                    {
                        uVar1 = 0x59u;
                    }
                    else if (param_1 < 0x7883)
                    {
                        uVar1 = 0x58u;
                        if (param_1 != 0x7782)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                    else
                    {
                        uVar1 = 0x5Au;
                        if (param_1 != 0x7982)
                        {
                            uVar1 = 0x20u;
                        }
                    }
                }
                else if (param_1 == 0x8182)
                {
                    uVar1 = 0x61u;
                }
                else if (param_1 < 0x8183)
                {
                    uVar1 = 0x2Du;
                    if (param_1 != 0x817C)
                    {
                        uVar1 = 0x20u;
                    }
                }
                else
                {
                    uVar1 = 0x62u;
                    if (param_1 != 0x8282)
                    {
                        uVar1 = 0x20u;
                    }
                }
            }
            else if (param_1 == 0x8782)
            {
                uVar1 = 0x67u;
            }
            else if (param_1 < 0x8783)
            {
                if (param_1 == 0x8582)
                {
                    uVar1 = 0x65u;
                }
                else if (param_1 < 0x8583)
                {
                    uVar1 = 0x64u;
                    if (param_1 != 0x8482)
                    {
                        uVar1 = 0x20u;
                    }
                }
                else
                {
                    uVar1 = 0x66u;
                    if (param_1 != 0x8682)
                    {
                        uVar1 = 0x20u;
                    }
                }
            }
            else if (param_1 == 0x8982)
            {
                uVar1 = 0x69u;
            }
            else if (param_1 < 0x8983)
            {
                uVar1 = 0x68u;
                if (param_1 != 0x8882)
                {
                    uVar1 = 0x20u;
                }
            }
            else
            {
                uVar1 = 0x6Au;
                if (param_1 != 0x8A82)
                {
                    uVar1 = 0x20u;
                }
            }
        }
        else if (param_1 == 0x9382)
        {
            uVar1 = 0x73u;
        }
        else if (param_1 < 0x9383)
        {
            if (param_1 == 0x8F82)
            {
                uVar1 = 0x6Fu;
            }
            else if (param_1 < 0x8F83)
            {
                if (param_1 == 0x8D82)
                {
                    uVar1 = 0x6Du;
                }
                else if (param_1 < 0x8D83)
                {
                    uVar1 = 0x6Cu;
                    if (param_1 != 0x8C82)
                    {
                        uVar1 = 0x20u;
                    }
                }
                else
                {
                    uVar1 = 0x6Eu;
                    if (param_1 != 0x8E82)
                    {
                        uVar1 = 0x20u;
                    }
                }
            }
            else if (param_1 == 0x9182)
            {
                uVar1 = 0x71u;
            }
            else if (param_1 < 0x9183)
            {
                uVar1 = 0x70u;
                if (param_1 != 0x9082)
                {
                    uVar1 = 0x20u;
                }
            }
            else
            {
                uVar1 = 0x72u;
                if (param_1 != 0x9282)
                {
                    uVar1 = 0x20u;
                }
            }
        }
        else if (param_1 == 0x9782)
        {
            uVar1 = 0x77u;
        }
        else if (param_1 < 0x9783)
        {
            if (param_1 == 0x9582)
            {
                uVar1 = 0x75u;
            }
            else if (param_1 < 0x9583)
            {
                uVar1 = 0x74u;
                if (param_1 != 0x9482)
                {
                    uVar1 = 0x20u;
                }
            }
            else
            {
                uVar1 = 0x76u;
                if (param_1 != 0x9682)
                {
                    uVar1 = 0x20u;
                }
            }
        }
        else if (param_1 == 0x9982)
        {
            uVar1 = 0x79u;
        }
        else if (param_1 < 0x9983)
        {
            uVar1 = 0x78u;
            if (param_1 != 0x9882)
            {
                uVar1 = 0x20u;
            }
        }
        else
        {
            uVar1 = 0x7Au;
            if (param_1 != 0x9A82)
            {
                uVar1 = 0x20u;
            }
        }
        return uVar1;
    }
}
