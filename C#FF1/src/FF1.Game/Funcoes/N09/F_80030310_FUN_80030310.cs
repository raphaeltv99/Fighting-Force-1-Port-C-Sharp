// PS1 0x80030310  FUN_80030310
// Traduzido de: referencia/GAME/80030310_FUN_80030310.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030310)]
    public static uint FUN_80030310(int param_1)
    {
        using var quadro = new Quadro(48);   // locais com endereço: auStack_48 +0x0, local_38 +0x10, local_34 +0x14, local_30 +0x18, local_2c +0x1C, local_28 +0x20, local_1c +0x2C
        int iVar1;
        uint puVar2;   // uint*
        int iVar3;
        uint puVar4;   // uint*
        uint uVar5;

        iVar1 = param_1 * 0xF4;
        iVar3 = (int)(S8((uint)(((unchecked((int)0x800B4394u)) + iVar1) + 2)));
        if (iVar3 == -1)
        {
            if ((S8((uint)(((unchecked((int)0x800B4394u)) + iVar1) + 1))) == -1)
            {
                return 0u;
            }
            puVar4 = (uint)((S8((uint)(((unchecked((int)0x800B4394u)) + iVar1) + 1))) * 0x24);
            puVar2 = Enderecos.g_weapons;
        }
        else
        {
            puVar4 = Enderecos.g_weapons;
            puVar2 = (uint)(iVar3 * 0x24);
        }
        FUN_80056670(0x13, 0xA0, 0x1C00);
        if ((U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))) == 2)
        {
            uVar5 = 2u;
        }
        else
        {
            uVar5 = 3u;
        }
        FUN_8001b9f4(param_1, (int)uVar5, quadro.Endereco);
        W32(quadro.Endereco + 0x10, U32((uint)(((int)puVar4) + ((int)puVar2))));
        W16(quadro.Endereco + 0x2C, (ushort)param_1);
        W32(quadro.Endereco + 0x14, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
        W32(quadro.Endereco + 0x1C, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
        W32(quadro.Endereco + 0x18, U32(quadro.Endereco + 0x4));
        W16(quadro.Endereco + 0x20, (U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) << 5);
        FUN_8002fd90(quadro.Endereco + 0x10, param_1);
        return 0u;
    }
}
