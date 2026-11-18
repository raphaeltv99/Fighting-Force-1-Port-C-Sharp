// PS1 0x8003314C  FUN_8003314c
// Traduzido de: referencia/GAME/8003314C_FUN_8003314c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003314C)]
    public static void FUN_8003314c(int param_1)
    {
        int iVar1;

        if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x8000u) == 0u)
        {
            if (((U32(0x800B4334 + (uint)((param_1 * 0x3D) * 4))) & 0x800u) == 0u)
            {
                if ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) == 0x21u)
                {
                    if ((U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))) == 2)
                    {
                        iVar1 = (int)(FUN_80031c50(0x25Cu, U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)), 0u, U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))));
                        W16((uint)(iVar1 + 0x1C), (short)param_1);
                        FUN_80056670(0x13, 0x80, 0x1800);
                        W32(0x800941A8, 0x10u);
                        damage_enemies((int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4))), (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4))), (uint)iVar1);
                    }
                }
                else
                {
                    FUN_8002976c(param_1);
                }
            }
            else
            {
                FUN_80032ee0(param_1);
            }
        }
        else if (param_1 < 2)
        {
            W16(0x800B437A + (uint)((param_1 * 0x7A) * 2), (ushort)1);
            FUN_80057ca4(param_1 + 0x363);
            iVar1 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            if (iVar1 == 0x21)
            {
                if ((U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))) != 2)
                {
                    W16(0x800B437C + (uint)((param_1 * 0x7A) * 2), (ushort)1);
                    return;
                }
                iVar1 = (int)(U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)));
            }
            if ((iVar1 == 0x27) && ((U16(0x800B434C + (uint)((param_1 * 0x7A) * 2))) == 3))
            {
                W16(0x800B437C + (uint)((param_1 * 0x7A) * 2), (ushort)3);
            }
            else
            {
                W16(0x800B437C + (uint)((param_1 * 0x7A) * 2), (ushort)2);
            }
        }
        return;
    }
}
