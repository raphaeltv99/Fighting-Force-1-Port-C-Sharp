// PS1 0x8004E6AC  FUN_8004e6ac
// Traduzido de: referencia/GAME/8004E6AC_FUN_8004e6ac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004E6AC)]
    public static bool FUN_8004e6ac(int param_1)
    {
        using var quadro = new Quadro(32);   // locais com endereço: local_38 +0x0, local_34 +0x4, local_30 +0x8, local_2c +0xC, local_28 +0x10, local_1c +0x1C
        bool bVar1;
        int iVar2;

        W32(quadro.Endereco, 0x1F3u);
        W16(quadro.Endereco + 0x1C, (ushort)param_1);
        W32(quadro.Endereco + 0x4, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
        W32(quadro.Endereco + 0x8, (U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4))) + 0xFFC00000u);
        W32(quadro.Endereco + 0xC, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
        W16(quadro.Endereco + 0x10, (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) << 5);
        iVar2 = (int)FUN_8002fd90(quadro.Endereco, param_1);
        bVar1 = true;
        if (iVar2 == 0)
        {
            W32(quadro.Endereco + 0x4, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
            W32(quadro.Endereco + 0x8, (U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4))) + 0xFFC00000u);
            W32(quadro.Endereco + 0xC, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            W16(quadro.Endereco + 0x10, ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) + -0x180) * 0x20);
            iVar2 = (int)FUN_8002fd90(quadro.Endereco, param_1);
            bVar1 = true;
            if (iVar2 == 0)
            {
                W32(quadro.Endereco + 0x4, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
                W32(quadro.Endereco + 0x8, (U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4))) + 0xFFC00000u);
                W32(quadro.Endereco + 0xC, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
                W16(quadro.Endereco + 0x10, ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) + 0x180) * 0x20);
                iVar2 = (int)FUN_8002fd90(quadro.Endereco, param_1);
                bVar1 = iVar2 != 0;
            }
        }
        return bVar1;
    }
}
