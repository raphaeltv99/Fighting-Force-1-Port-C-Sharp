// PS1 0x800686A8  FUN_800686a8
// Traduzido de: referencia/GAME/800686A8_FUN_800686a8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800686A8)]
    public static void FUN_800686a8(uint param_1)
    {
        uint uVar1;
        uint uVar2;
        int iVar3;

        DrawSync(0);
        FUN_80061448(3, 0x116000u);
        FUN_80060394(0);
        iVar3 = 0;
        FUN_800645e8();
        FUN_80011ccc(-0x100, -0x100, -0x100);
        W32(Enderecos.front_guidance_idx, 1u);
        do
        {
            iVar3 = iVar3 + 1;
            FUN_80067e20();
            FUN_80061adc(param_1, 0x7Du);
            FUN_80067358();
        } while (iVar3 < 2);
        do
        {
            uVar1 = FUN_80068114(0);
            if (S32(0x800940B0) == 2)
            {
                uVar2 = FUN_80068114(1);
                uVar1 = uVar1 | uVar2;
            }
        } while ((uVar1 & 0x5000u) == 0u);
        FUN_800680cc();
        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        return;
    }
}
