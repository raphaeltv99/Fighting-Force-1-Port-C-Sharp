// PS1 0x8006A108  FUN_8006a108
// Traduzido de: referencia/GAME/8006A108_FUN_8006a108.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006A108)]
    public static void FUN_8006a108(uint param_1, uint param_2, uint param_3)
    {
        uint uVar1;

        FUN_800678e8();
        FUN_8005703c();
        do
        {
            FUN_80058634();
            FUN_8005c2a0();
            FUN_80061b7c(param_1, 0x20, 0x40u);
            FUN_80061b7c(param_2, 0x20, 0x50u);
            FUN_80061b7c(param_3, 0x20, 0x60u);
            FUN_80058c14();
            uVar1 = (uint)(FUN_8005f5ac(S32(Enderecos.pad_ids)));
        } while ((uVar1 & 8u) == 0u);
        return;
    }
}
