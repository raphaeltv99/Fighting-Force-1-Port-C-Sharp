// PS1 0x80068258  FUN_80068258
// Traduzido de: referencia/GAME/80068258_FUN_80068258.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068258)]
    public static uint FUN_80068258()
    {
        using var quadro = new Quadro(288);   // moldura MIPS completa
        uint buffer = quadro.Endereco + 16;
        bool bVar1;
        uint uVar2;
        uint uVar3;
        uint puVar4;   // byte*
        int iVar5;

        bVar1 = true;
        while (true)
        {
            W32(Enderecos.front_guidance_idx, 0u);
            uVar2 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar3 = FUN_80068114(1);
                uVar2 = uVar2 | uVar3;
            }
            FUN_80067e20();
            FUN_80061800((uint)S32(0x80092454), buffer);
            FUN_800619e8(-1);
            puVar4 = 0x80093BF0u;
            if (!(bVar1))
            {
                puVar4 = 0x80093BE4u;
            }
            FUN_80062c0c((uint)S32(0x800924D8), 0x6E, 0xAAu, puVar4);
            puVar4 = 0x80093BE4u;
            if (!(bVar1))
            {
                puVar4 = 0x80093BF0u;
            }
            FUN_80062c0c((uint)S32(0x800924DC), 0xAA, 0xAAu, puVar4);
            FUN_80067358();
            if ((uVar2 & 0x80u) != 0u)
            {
                bVar1 = false;
                FUN_8004f468();
            }
            if ((uVar2 & 0x20u) != 0u)
            {
                bVar1 = true;
                FUN_8004f468();
            }
            if ((uVar2 & 0x4000u) != 0u)
            {
                break;
            }
            if ((uVar2 & 0x1000u) != 0u)
            {
                FUN_8004f490();
            LAB_80068474:
                FUN_800680cc();
                return 0xFFFFFFFFu;
            }
        }
        FUN_8004f490();
        FUN_800680cc();
        uVar2 = (uint)S32(0x80093C00);
        if (bVar1)
        {
            return 0xFFFFFFFFu;
        }
        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        FUN_800687e8((uint)S32(0x80092474));
        FUN_8006bdbc(0x80093C00u);
        if (uVar2 != (uint)S32(0x80093C00))
        {
            return 0xFFFFFFFFu;
        }
        FUN_800687e8((uint)S32(0x80092478));
        FUN_8006b6cc((byte)0);
        FUN_8006bdbc(0x80093C00u);
        iVar5 = 0;
        if ((S32(0x80093C00) & 3) == 1)
        {
            W32(Enderecos.front_guidance_idx, 1u);
            do
            {
                FUN_80067e20();
                FUN_80061adc((uint)S32(0x80092480), 0x78u);
                FUN_80067358();
                uVar2 = FUN_80068114(0);
                if (S32(0x800940B0) == 2)
                {
                    uVar3 = FUN_80068114(1);
                    uVar2 = uVar2 | uVar3;
                }
            } while (((uVar2 & 0xF000u) == 0u) && (++iVar5 < 0x96));
            FUN_800680cc();
            return 0u;
        }
        W32(Enderecos.front_guidance_idx, 1u);
        do
        {
            FUN_80067e20();
            FUN_80061800((uint)S32(0x8009247C), buffer);
            FUN_800619e8(-1);
            FUN_80067358();
            uVar2 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar3 = FUN_80068114(1);
                uVar2 = uVar2 | uVar3;
            }
            iVar5 = iVar5 + 1;
        } while (((uVar2 & 0xF000u) == 0u) && (iVar5 < 0x96));
        FUN_800680cc();
        return 0xFFFFFFFFu;
    }
}
