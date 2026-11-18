// PS1 0x8004CB88  FUN_8004cb88
// Traduzido de: referencia/GAME/8004CB88_FUN_8004cb88.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004CB88)]
    public static void FUN_8004cb88(int param_1)
    {
        short sVar1;
        int iVar2;
        int iVar3;
        uint uVar4;

        iVar2 = param_1 * 0xF4;
        uVar4 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
        {
            iVar3 = (int)((sbyte)(U8(0x800B4392 + (uint)iVar2)));
            if (iVar3 == -1)
            {
                FUN_800532b8(param_1);
            }
            else
            {
                sVar1 = (short)(FUN_8001614c((int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar2) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar2) + 2))), -0x4C0, 0x1B0));
                if ((S32(0x800941A0) < 0x201) || (((ushort)((uint)(sVar1 + ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) * -0x20)) + 0x1000u)) < 0x2001))
                {
                    W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
                    W8(0x800B4390 + (uint)(iVar3 * 0xF4), (byte)0xFF);
                    W8(0x800B4399 + (uint)(iVar3 * 0xF4), (byte)param_1);
                    iVar2 = (int)rand();
                    if (S32(0x80092380) == 0)
                    {
                        trap(0x1C00u);
                    }
                    if ((S32(0x80092380) == -1) && ((uint)iVar2 == 0x80000000u))
                    {
                        trap(0x1800u);
                    }
                    iVar2 = (iVar2 % S32(0x80092380)) * 8;
                    FUN_80019f00(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4), (int)uVar4, (int)(U32(0x8007F784 + (uint)iVar2)));
                    FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar3 * 0x3D) * 4)), U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar3 * 0x7A) * 2)))) * 4)), (int)(U32(0x8007F788 + (uint)iVar2)));
                }
                else
                {
                    FUN_80019f00(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4), (int)uVar4, 0xA7);
                    W8(0x800B4391, (byte)1);
                    FUN_800237cc((int)(Enderecos.g_chars + (uint)((iVar3 * 0x3D) * 4)), U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar3 * 0x7A) * 2)))) * 4)), 0xAC);
                }
            }
        }
        return;
    }
}
