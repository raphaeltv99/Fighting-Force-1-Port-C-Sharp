// PS1 0x80068520  FUN_80068520
// Traduzido de: referencia/GAME/80068520_FUN_80068520.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068520)]
    public static int FUN_80068520(uint param_1, int param_2, int param_3)
    {
        using var quadro = new Quadro(296);   // moldura MIPS completa
        uint buffer = quadro.Endereco + 16;
        uint uVar1;
        uint uVar2;
        int iVar3;
        uint puVar4;   // byte*

        W32(Enderecos.front_guidance_idx, 0u);
        do
        {
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
            test_cards();
            iVar3 = FUN_8006bd9c(0x80093C00u) ? 1 : 0;
            if ((param_3 == 1) && (iVar3 == 0))
            {
                goto LAB_80068664;
            }
            FUN_80067e20();
            FUN_80061800(param_1, buffer);
            FUN_800619e8(-1);
            puVar4 = 0x80093BF0u;
            if (param_2 == 0)
            {
                puVar4 = 0x80093BE4u;
            }
            FUN_80062c0c((uint)S32(0x800924D8), 0x6E, 0xAAu, puVar4);
            puVar4 = 0x80093BE4u;
            if (param_2 == 0)
            {
                puVar4 = 0x80093BF0u;
            }
            FUN_80062c0c((uint)S32(0x800924DC), 0xAA, 0xAAu, puVar4);
            FUN_80067358();
            if ((uVar1 & 0x80u) != 0u)
            {
                param_2 = 0;
                FUN_8004f468();
            }
            if ((uVar1 & 0x20u) != 0u)
            {
                param_2 = 1;
                FUN_8004f468();
            }
            if ((uVar1 & 0x4000u) != 0u)
            {
                FUN_8004f490();
                FUN_800680cc();
                return param_2;
            }
        } while ((uVar1 & 0x1000u) == 0u);
        FUN_8004f490();
    LAB_80068664:
        FUN_800680cc();
        return 1;
    }
}
