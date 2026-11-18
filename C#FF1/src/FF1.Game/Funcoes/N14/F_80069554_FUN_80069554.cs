// PS1 0x80069554  FUN_80069554
// Traduzido de: referencia/GAME/80069554_FUN_80069554.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80069554)]
    public static void FUN_80069554()
    {
        using var quadro = new Quadro(296);   // moldura MIPS completa
        uint buffer = quadro.Endereco + 16;
        uint uVar1;
        uint uVar2;
        int iVar3;
        uint uVar4;

        DrawSync(0);
        FUN_80056ccc(0xC5u);
        FUN_80061448(3, 0x116000u);
        FUN_80060394(0);
        FUN_800645e8();
        FUN_80011ccc(-0x100, -0x100, -0x100);
        FUN_800687e8((uint)S32(0x80092474));
        do
        {
            FUN_80067e20();
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
            test_cards();
            FUN_8006b998();
            iVar3 = FUN_8006bd9c(0x80093C00u) ? 1 : 0;
            uVar4 = (uint)S32(0x800924C4);
            if (iVar3 == 0)
            {
                // conferir-ignora: LAB_80069740 foi expandido nos dois caminhos para evitar goto para dentro de bloco.
                FUN_80061800(uVar4, buffer);
                FUN_800619e8(-1);
                FUN_80061adc((uint)S32(0x8009467C), 0xD6u);
                if ((uVar1 & 0x4000u) != 0u)
                {
                    FUN_8005ed78();
                    return;
                }
            }
            else
            {
                if ((S32(0x80093C00) & 3) == 2)
                {
                    FUN_80061800((uint)S32(0x800924BC), buffer);
                    FUN_800619e8(-1);
                    FUN_80061adc((uint)S32(0x8009467C), 0xD6u);
                    if ((uVar1 & 0x4000u) != 0u)
                    {
                        FUN_8005ed78();
                        return;
                    }
                }
                if ((S32(0x80093C00) & 3) == 1)
                {
                    // O quarto argumento do call site é ignorado: o callee sobrescreve a3 e usa 0x2000 internamente.
                    iVar3 = (int)FUN_8006b77c((byte)0, 0x80093C04u, 0xE2D40u);
                    if (iVar3 == 1)
                    {
                        FUN_80067bac();
                        // conferir-ignora: LAB_8006977c é a saída comum, expandida nos chamadores.
                        FUN_8005ed78();
                        return;
                    }
                    if (((S32(0x80093C00) & 3) == 1) && ((iVar3 = FUN_8006b1c8(0, 0x80093C04u) ? 1 : 0) != 1))
                    {
                        FUN_8006bffc(0u, 0x116000u, 0x126000u);
                        test_cards();
                        FUN_8006b998();
                        iVar3 = FUN_8006bd9c(0x80093C00u) ? 1 : 0;
                        if (iVar3 == 0)
                        {
                            W32(0x80093CA0, 0u);
                        }
                        uVar4 = (uint)S32(0x800924C0);
                        if (S32(0x80093CA0) == 0)
                        {
                            FUN_80061800(uVar4, buffer);
                            FUN_800619e8(-1);
                            FUN_80061adc((uint)S32(0x8009467C), 0xD6u);
                            if ((uVar1 & 0x4000u) != 0u)
                            {
                                FUN_8005ed78();
                                return;
                            }
                        }
                        else
                        {
                            FUN_8005ed78();
                            return;
                        }
                    }
                }
            }
            FUN_80067358();
        } while (true);
    }
}
