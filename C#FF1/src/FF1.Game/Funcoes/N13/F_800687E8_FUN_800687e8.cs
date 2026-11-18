// PS1 0x800687E8  FUN_800687e8
// Traduzido de: referencia/GAME/800687E8_FUN_800687e8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800687E8)]
    public static void FUN_800687e8(uint param_1)
    {
        // Moldura MIPS de 288 bytes; o buffer de 256 bytes começa em sp+16 = sp anterior-272.
        using var quadro = new Quadro(272);
        int iVar1;

        W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
        iVar1 = 0;
        do
        {
            iVar1 = iVar1 + 1;
            FUN_80067e20();
            FUN_80061800(param_1, quadro.Endereco);
            FUN_800619e8(-1);
            FUN_80067358();
        } while (iVar1 < 2);
        return;
    }
}
