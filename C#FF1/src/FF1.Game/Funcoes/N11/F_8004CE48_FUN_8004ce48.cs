// PS1 0x8004CE48  FUN_8004ce48
// Traduzido de: referencia/GAME/8004CE48_FUN_8004ce48.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004CE48)]
    public static void FUN_8004ce48(int param_1)
    {
        short sVar1;
        int iVar2;
        int iVar3;
        uint uVar4;
        uint puVar5;   // uint*
        uint uVar6;

        iVar2 = param_1 * 0xF4;
        puVar5 = Enderecos.g_chars + (uint)(param_1 * 0x3D * 4);
        iVar3 = (int)((sbyte)(U8(0x800B4392 + (uint)iVar2)));
        uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
        if (iVar3 == -1)
        {
            FUN_800532b8(param_1);
        }
        else
        {
            FUN_800483bc(param_1, -0x4C00000, 0x1B00000);
            FUN_80023664((int)puVar5, (int)(Enderecos.g_chars + (uint)(iVar3 * 0x3D * 4)));
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) == 0xFFFFFFFFu)
            {
                sVar1 = (short)(FUN_8001614c((int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar2) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar2) + 2))), -0x4C0, 0x1B0));
                if ((S32(0x800941A0) < 0x101) || (((ushort)((uint)(sVar1 + ((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) * -0x20)) + 0x800u)) < 0x1001))
                {
                    W8(0x800B4392 + (uint)iVar2, (byte)0xFF);
                    W8(0x800B4390 + (uint)(iVar3 * 0xF4), (byte)0xFF);
                    W8(0x800B4399 + (uint)(iVar3 * 0xF4), (byte)param_1);
                    FUN_80019f00(puVar5, (int)uVar6, 0xB2);
                    uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar3 * 0x7A) * 2)))) * 4));
                    uVar4 = 0xB8u;
                }
                else
                {
                    FUN_800237cc((int)puVar5, uVar6, 0xA9);
                    uVar6 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar3 * 0x7A) * 2)))) * 4));
                    uVar4 = 0x4Du;
                }
                FUN_800237cc((int)(Enderecos.g_chars + (uint)(iVar3 * 0x3D * 4)), uVar6, (int)uVar4);
            }
        }
        return;
    }
}
