// PS1 0x800690D8  do_memorycard_load
// Traduzido de: referencia/GAME/800690D8_do_memorycard_load.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800690D8)]
    public static void do_memorycard_load()
    {
        using var quadro = new Quadro(560);   // moldura MIPS; auStack_220 = sp+0x10, auStack_120 = sp+0x110
        uint uVar1;
        uint uVar2;
        int iVar3;
        uint uVar4;

        uVar4 = (uint)S32(0x800924C8);
        if (S32(0x80093D3C) == 0)
        {
            uVar4 = (uint)S32(0x8009245C);
        }
        strcpy(0x80094628u, uVar4);
        W32(0x80093BA4, 1u);
        DrawSync(0);
        FUN_800680cc();
        do
        {
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
        } while (uVar1 != 0u);
        FUN_800687e8((uint)S32(0x80092474));
        W8(0x80093CF0, (byte)0xFF);
        test_cards();
        FUN_8006b998();
        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
    LAB_800691c0:
        do
        {
            FUN_80067e20();
            find_player_pads();
            test_cards();
            iVar3 = FUN_8006bd9c(0x80093C00u) ? 1 : 0;
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
            uVar4 = (uint)S32(0x800924A8);
            if (iVar3 != 0)
            {
                uVar4 = (uint)S32(0x800924AC);
            }
            if ((iVar3 == 0) || (S32(0x80093C00) == 2))
            {
                FUN_80061800(uVar4, quadro.Endereco + 0x10);
                FUN_800619e8(-1);
                W32(Enderecos.front_guidance_idx, 3u);
            LAB_80069324:
                if ((uVar1 & 0x1000u) != 0u)
                {
                LAB_8006951c:
                    FUN_8004f490();
                    FUN_800680cc();
                    return;
                }
                FUN_80067358();
                goto LAB_800691c0;
            }
            FUN_8006ba58(quadro.Endereco + 0x110);
            FUN_80061800(quadro.Endereco + 0x110, quadro.Endereco + 0x10);
            FUN_800619e8(-1);
            iVar3 = S32(Enderecos.njpad);
            if (S32(Enderecos.njpad) == 0)
            {
                iVar3 = 1;
            }
            if ((((S32(0x80093C00) & 3) == 1) && (-1 < S8(0x80093CF0))) && (S8(0x80093CF1) <= iVar3))
            {
                W32(Enderecos.front_guidance_idx, 4u);
            }
            else
            {
                W32(Enderecos.front_guidance_idx, 3u);
            }
            if (((uVar1 & 0x4000u) == 0u) || (S32(Enderecos.front_guidance_idx) != 4))
            {
                if ((uVar1 & 0x1000u) != 0u)
                {
                    FUN_8004f490();
                    FUN_800680cc();
                    return;
                }
                FUN_80067358();
                goto LAB_800691c0;
            }
            FUN_8006b998();
            iVar3 = FUN_8006b1c8((byte)0, 0x80093C04u) ? 1 : 0;
            if (iVar3 == 0)
            {
                if ((uVar1 & 0x1000u) != 0u)
                {
                    FUN_8004f490();
                    FUN_800680cc();
                    return;
                }
                FUN_80067358();
                goto LAB_800691c0;
            }
            FUN_8004f490();
            FUN_800680cc();
            while (true)
            {
                iVar3 = (int)FUN_80068180();
                if (iVar3 != 0)
                {
                    break;
                }
                FUN_800687e8((uint)S32(0x800924B0));
                iVar3 = (int)(FUN_8006b77c((byte)0, 0x80093C04u, 0xE2D40u));
                if (iVar3 == 1)
                {
                    FUN_80067bac();
                    if (S32(0x80093D3C) == 0)
                    {
                        W8(0x800947D4, U8(0x000E2F40));
                        W8(0x80094816, U8(0x000E2F41));
                        W16(0x800B434C, (sbyte)U8(0x000E2F42));
                        W16(0x800B4440, (sbyte)U8(0x000E2F43));
                        W16(0x800B435A, U16(0x000E2F44));
                        W16(0x800B444E, U16(0x000E2F46));
                        W32(0x80094030, S32(0x000E2F48));
                        W32(0x80094034, S32(0x000E2F4C));
                        W32(0x800941B0, S32(0x000E2F50));
                        W32(0x800941B4, S32(0x000E2F54));
                        W32(0x80093D50, S32(0x000E2F58));
                        W8(0x80093DE0, U8(0x000E2F5C));
                        W8(0x80094000, (byte)1);
                    }
                    W32(Enderecos.front_guidance_idx, 1u);
                    do
                    {
                        FUN_80067e20();
                        FUN_80061adc((uint)S32(0x800924B8), 0x78u);
                        FUN_80067358();
                        uVar1 = FUN_80068114(0);
                        if (S32(0x800940B0) == 2)
                        {
                            uVar2 = FUN_80068114(1);
                            uVar1 = uVar1 | uVar2;
                        }
                    } while ((uVar1 & 0xF000u) == 0u);
                    FUN_8004f490();
                    FUN_800680cc();
                    return;
                }
                iVar3 = (int)FUN_80068180();
                if (iVar3 != 0)
                {
                    break;
                }
                iVar3 = FUN_80068520((uint)S32(0x800924B4), 0, 1);
                if (iVar3 != 0)
                {
                    break;
                }
            }
        } while (true);
    }
}
