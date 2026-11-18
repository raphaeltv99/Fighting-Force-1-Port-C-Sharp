// PS1 0x80015720  do_cutscene
// Traduzido de: referencia/GAME/80015720_do_cutscene.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80015720)]
    public static uint do_cutscene(int param_1)
    {
        uint uVar1;
        int iVar2;
        uint uVar3;
        uint uVar4;
        uint puVar5;   // uint*

        uVar1 = (uint)S32(Enderecos.g_level);
        FUN_8005eccc((short)((int)(S16(0x8007A11C + (uint)(param_1 * 2)))));
        W32(Enderecos.g_level, param_1 + 0x1B);
        W32(0x80094844, U32(0x80093CFC));
        FUN_80018318();
        FUN_80013a30();
        FUN_80061448(param_1 + 0x20, 0x116000u);
        W32(0x800946BC, U32(0x800B3E6C + (uint)(param_1 * 4)));
        Despacho.Chamar(U32(0x800A8744 + (uint)(param_1 * 4)));
        FUN_80060394(0);
        if ((S32(Enderecos.g_level) == 0x1F) || (S32(Enderecos.g_level) == 0x21))
        {
            FUN_80056ccc(0xABu);
        }
        if (S32(Enderecos.g_level) == 0x1B)
        {
            FUN_80039578();
        }
        if (S32(Enderecos.g_level) == 0x1C)
        {
            FUN_80039a10();
        }
        if (S32(Enderecos.g_level) == 0x1D)
        {
            FUN_80039c88();
        }
        if (S32(Enderecos.g_level) == 0x1E)
        {
            FUN_80039e18();
        }
        if (S32(Enderecos.g_level) == 0x1F)
        {
            FUN_80039fdc();
        }
        if (S32(Enderecos.g_level) == 0x20)
        {
            FUN_8003a12c();
        }
        if (S32(Enderecos.g_level) == 0x21)
        {
            FUN_8003a2c0();
        }
        if (S32(Enderecos.g_level) == 0x22)
        {
            FUN_8003a4d4();
        }
        if (S32(Enderecos.g_level) == 0x23)
        {
            FUN_8003a664();
        }
        FUN_80057630();
        if ((S32(Enderecos.g_level) == 0x22) && (S32(0x8008D4DC) != 0))
        {
            goto LAB_80015ba0;
        }
        W32(0x8008D4DC, 0u);
        if ((S32(Enderecos.g_level) == 0x22) && ((iVar2 = FUN_8005a690()) != 0))
        {
            goto LAB_80015ba0;
        }
        {
            iVar2 = 0x6AC;
            do
            {
                W32((uint)((unchecked((int)0x800B431Cu)) + iVar2), 0xFFFFFFFFu);
                iVar2 = iVar2 + -0xF4;
            } while (-1 < iVar2);
            uVar4 = 8u;
            if (S32(Enderecos.g_level) == 0x1B)
            {
                uVar4 = 6u;
            }
            if (S32(Enderecos.g_level) == 0x1C)
            {
                uVar4 = 7u;
            }
            if (S32(Enderecos.g_level) == 0x1D)
            {
                uVar4 = 3u;
            }
            if (S32(Enderecos.g_level) == 0x1E)
            {
                uVar4 = 8u;
            }
            if (S32(Enderecos.g_level) == 0x1F)
            {
                uVar4 = 9u;
            }
            if (S32(Enderecos.g_level) == 0x20)
            {
                uVar4 = 0xAu;
            }
            if (S32(Enderecos.g_level) == 0x21)
            {
                uVar4 = 0xBu;
            }
            if (S32(Enderecos.g_level) == 0x22)
            {
                uVar4 = 4u;
            }
            if (S32(Enderecos.g_level) == 0x23)
            {
                uVar4 = 4u;
            }
            if (S32(Enderecos.g_level) != 0x22)
            {
                FUN_8005ed78();
            }
            FUN_800638b8((int)uVar4);
            if (S32(Enderecos.g_level) == 0x1C)
            {
                iVar2 = 0;
                do
                {
                    VSync(2);
                    iVar2 = iVar2 + 1;
                } while (iVar2 < 0xD);
            }
            FUN_8005ed78();
            FUN_8005ee58(0);
            do
            {
                FUN_8001559c();
                W16(0x80093D34, U16(0x8008D490));
                W16(0x80093D36, U16(0x8008D492));
                W32(0x80093D28, S32(0x8008D4A4));
                W32(0x80093D2C, S32(0x8008D4A8));
                W32(0x80093D30, S32(0x8008D4AC));
                FUN_80058634();
                FUN_8005c17c();
                FUN_8001ef68();
                FUN_8001ee44();
                if ((S32(Enderecos.g_level) == 0x1B) && (0x190 < S32(0x80093DD0)))
                {
                    FUN_8005a8f4();
                }
                FUN_8001e168();
                FUN_8001d640();
                FUN_8001edb8();
                FUN_8001ed1c();
                FUN_80058c14();
                if ((S32(0x800942CC) - S32(0x80093DD0)) < 0x10)
                {
                    FUN_8005ee58((S32(0x800942CC) - S32(0x80093DD0)) * 0x10);
                }
                iVar2 = 0;
                if (0 < S32(0x800940B0))
                {
                    puVar5 = Enderecos.pad_ids;
                    do
                    {
                        uVar3 = (uint)(FUN_8005f5ac((int)U32(puVar5)));
                        if ((uVar3 & 0x4008u) != 0u)
                        {
                            W32(0x8008D4DC, (uint)((uVar3 & 8u) != 0u ? 1 : 0));
                            FUN_8005ed78();
                            FUN_80056ecc();
                            if (S32(Enderecos.g_level) == 0x22)
                            {
                                goto LAB_80015ba0;
                            }
                            goto LAB_80015ba8;
                        }
                        iVar2 = iVar2 + 1;
                        puVar5 = puVar5 + 1 * 4;
                    } while (iVar2 < S32(0x800940B0));
                }
            } while (S32(0x80093DD0) != S32(0x800942CC));
            FUN_8001453c(0u);
            FUN_8001453c(0u);
            iVar2 = 0;
            FUN_8005ed78();
            do
            {
                VSync(2);
                iVar2 = iVar2 + 1;
            } while (iVar2 < 0x1E);
            FUN_80056ecc();
            if (S32(Enderecos.g_level) == 0x22)
            {
                run_end_credits();
            }
            uVar4 = 1u;
            W32(0x8008D4DC, 0u);
        }
        goto LAB_80015c44;
    LAB_80015ba0:
        run_end_credits();
    LAB_80015ba8:
        uVar4 = 0u;
    LAB_80015c44:
        W32(Enderecos.g_level, uVar1);
        return uVar4;
    }
}
