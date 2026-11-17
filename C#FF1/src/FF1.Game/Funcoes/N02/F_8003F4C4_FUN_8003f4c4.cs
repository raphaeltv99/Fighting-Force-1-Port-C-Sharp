// PS1 0x8003F4C4  FUN_8003f4c4
// Traduzido de: referencia/GAME/8003F4C4_FUN_8003f4c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F4C4)]
    public static void FUN_8003f4c4(int param_1, uint param_2, uint param_3, uint param_4)
    {
        using var quadro = new Quadro(80);   // local_40 em sp+0x10 (a1 = sp+16)
        int iVar1;

        iVar1 = FUN_800199ac((int)param_2, (int)param_4);
        if (((-1 < iVar1) && (U32(0x8009EC84 + (uint)(iVar1 * 6) * 4) != 0)) &&
            (S32(U32(0x8009EC84 + (uint)(iVar1 * 6) * 4)) == 0x16F))
        {
            W32(quadro.Endereco + 0x10, 0u);
            W32(quadro.Endereco + 0x14, param_2);
            W32(quadro.Endereco + 0x18, param_3);
            W32(quadro.Endereco + 0x1C, param_4);
            FUN_80031c50(0x37E, param_2, param_3, param_4);
            FUN_8001f004(iVar1, quadro.Endereco + 0x10);
            W16((uint)(param_1 + 0x16), 0x28);
            W16((uint)(param_1 + 0x1E), 1);
            W16((uint)(param_1 + 0x18), 0xF);
        }
        return;
    }
}
