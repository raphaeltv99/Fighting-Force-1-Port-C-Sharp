// PS1 0x8006A870  FUN_8006a870
// Traduzido de: referencia/GAME/8006A870_FUN_8006a870.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006A870)]
    public static void FUN_8006a870(int param_1, uint param_2, uint param_3)
    {
        int iVar1;
        uint uVar2;

        using var quadro = new Quadro(0x90); // C: undefined1 auStack_90[128]
        uVar2 = U32(0x8009252Cu);
        if (param_1 != 0)
        {
            uVar2 = U32(0x80092534u);
            if (param_1 == 1)
            {
                uVar2 = U32(0x80092530u);
            }
        }
        FUN_80061800(uVar2, quadro.Endereco + 0x10);
        FUN_800619e8(0x20);
        FUN_80061800(U32(0x80092538u), quadro.Endereco + 0x10);
        FUN_800619e8(0x40);
        FUN_80061adc(U32(0x8009253Cu), 0x70);
        FUN_80061adc(U32(0x80094694u), 0xD6);
        sprintf(quadro.Endereco + 0x10, 0x80093C64u, param_2);
        FUN_80061adc(quadro.Endereco + 0x10, 0x58);
        iVar1 = FUN_8005efb8(param_3);
        FUN_80062c0c(param_3, 0xA0 - (iVar1 >> 1), 0x90, 0x80093BE4u);
        return;
    }
}
