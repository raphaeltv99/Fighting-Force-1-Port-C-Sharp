// PS1 0x80033A6C  FUN_80033a6c
// Traduzido de: referencia/GAME/80033A6C_FUN_80033a6c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033A6C)]
    public static void FUN_80033a6c(int param_1)
    {
        using var quadro = new Quadro(12); // local_30, local_2c e local_28 são contíguos no MIPS.
        uint local_30;
        short sVar1;
        int iVar2;
        uint uVar3;
        int iVar4;
        uint local_2c;
        uint local_28;

        iVar2 = param_1 * 0xF4;
        if ((U16(0x800B436C + (uint)((param_1 * 0x7A) * 2))) == 0)
        {
            if (((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) - 0x8Du) < 2u)
            {
                W32(0x80094190, 4u);
                FUN_8001b9f4(param_1, 1, quadro.Endereco);
                local_30 = U32(quadro.Endereco);
                local_2c = U32(quadro.Endereco + 4);
                local_28 = U32(quadro.Endereco + 8);
                uVar3 = 0x4Eu;
                if (((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x8Eu) && ((U16(0x800B434C + (uint)((((sbyte)(U8(0x800B4399 + (uint)iVar2))) * 0x7A) * 2))) == 0x31))
                {
                    uVar3 = 0xACu;
                }
                FUN_80056670((int)uVar3, 0xFF, 0x1800);
                FUN_8001697c(0x361, (int)local_30, (int)local_2c, (int)local_28);
                sVar1 = (short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)));
                iVar4 = 0;
                do
                {
                    FUN_8003124c(param_1, local_30, local_2c, local_28, (short)((int)sVar1));
                    iVar4 = iVar4 + 1;
                } while (iVar4 < 4);
                iVar4 = 0;
                do
                {
                    FUN_80031164(param_1, local_30, local_2c, local_28, (short)((int)sVar1));
                    iVar4 = iVar4 + 1;
                } while (iVar4 < 0xC);
            }
            FUN_8001f41c((uint)((int)((sbyte)(U8(0x800B4399 + (uint)iVar2)))), (uint)param_1, (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))));
            FUN_8001b850((int)((sbyte)(U8(0x800B4399 + (uint)iVar2))), param_1);
        }
        else
        {
            FUN_800317d0(param_1);
        }
        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x800u) != 0u)
        {
            FUN_80031c50(0x25Eu, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), 0u, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
            char_fall_sfx(param_1);
        }
        return;
    }
}
