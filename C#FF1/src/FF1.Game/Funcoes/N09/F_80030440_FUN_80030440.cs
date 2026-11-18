// PS1 0x80030440  FUN_80030440
// Traduzido de: referencia/GAME/80030440_FUN_80030440.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030440)]
    public static uint FUN_80030440(int param_1)
    {
        using var quadro = new Quadro(48);   // locais com endereço: auStack_48 +0x0, local_38 +0x10, local_34 +0x14, local_30 +0x18, local_2c +0x1C, local_1c +0x2C
        int iVar1;
        uint uVar2;
        uint uVar3;
        uint piVar4;   // int*

        iVar1 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + (param_1 * 0xF4)) + 2)));
        if (iVar1 == -1)
        {
            iVar1 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + (param_1 * 0xF4)) + 1)));
        }
        piVar4 = Enderecos.g_weapons + (uint)((iVar1 * 9) * 4);
        uVar2 = 0x18u;
        if (S32(piVar4) == 0x1F8)
        {
            uVar2 = 0x1Bu;
            uVar3 = 0x1500u;
        }
        else
        {
            uVar3 = 0x1800u;
        }
        FUN_80056670((int)uVar2, 0xFF, (int)uVar3);
        FUN_80056670(0x13, 0x80, 0x2000);
        FUN_8001b9f4(param_1, 3, quadro.Endereco);
        W16(quadro.Endereco + 0x2C, (ushort)param_1);
        if ((((uint)S32(piVar4) - 0x1F3u) < 5u) || (((uint)S32(piVar4) - 0x1F8u) < 2u))
        {
            W32(quadro.Endereco + 0x10, S32(piVar4));
        }
        else
        {
            W32(quadro.Endereco + 0x10, 0x1F3u);
        }
        W32(quadro.Endereco + 0x14, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
        W32(quadro.Endereco + 0x1C, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
        W32(quadro.Endereco + 0x18, U32(quadro.Endereco + 0x4));
        W16(quadro.Endereco + 0x20, U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) << 5);
        iVar1 = (int)FUN_8002fd90(quadro.Endereco + 0x10, param_1);
        if (iVar1 == 0)
        {
            W16(quadro.Endereco + 0x20, S16(quadro.Endereco + 0x20) + -0x180);
            W32(quadro.Endereco + 0x14, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
            W32(quadro.Endereco + 0x1C, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            iVar1 = (int)FUN_8002fd90(quadro.Endereco + 0x10, param_1);
            if (iVar1 == 0)
            {
                W16(quadro.Endereco + 0x20, S16(quadro.Endereco + 0x20) + 0x300);
                W32(quadro.Endereco + 0x14, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
                W32(quadro.Endereco + 0x1C, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
                FUN_8002fd90(quadro.Endereco + 0x10, param_1);
            }
        }
        return 0u;
    }
}
