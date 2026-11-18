// PS1 0x80068180  FUN_80068180
// Traduzido de: referencia/GAME/80068180_FUN_80068180.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80068180)]
    public static uint FUN_80068180()
    {
        using var quadro = new Quadro(296);   // moldura MIPS completa; local_118 em +16, auStack_110 em +24
        uint uVar1;
        uint uVar2;
        uint uVar3;

        FUN_800687e8((uint)S32(0x80092474));
        FUN_8006bdbc(quadro.Endereco + 16);
        if (S32(quadro.Endereco + 16) == S32(0x80093C00))
        {
            uVar3 = 0u;
        }
        else
        {
            W32(Enderecos.front_guidance_idx, 1u);
            do
            {
                FUN_80067e20();
                FUN_80061800((uint)S32(Enderecos.txt_memcard_msgs), quadro.Endereco + 24);
                FUN_800619e8(-1);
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
            uVar3 = 1u;
        }
        return uVar3;
    }
}
