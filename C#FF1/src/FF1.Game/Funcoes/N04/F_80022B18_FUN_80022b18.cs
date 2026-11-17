// PS1 0x80022B18  FUN_80022B18
// Traduzido de: referencia/GAME/80022B18_FUN_80022b18.c
// Projetil com raio (8x FUN_80031894, altura 0x200): conta em g_weapons quantas armas 0x202 estao
// ativas e, se houver menos de 4, cria mais uma 0x202 com brilho aleatorio em 0x8009A3D8.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80022B18)]
    public static uint FUN_80022B18(uint param_1, uint param_2, uint param_3)
    {
        int iVar4 = 0;
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 2 * 4));
        do
        {
            iVar4 = iVar4 + 1;
            FUN_80031894(U32(param_3), U32(param_3 + 4), U32(param_3 + 2 * 4), 0x200);
        } while (iVar4 < 8);
        uint uVar2 = 0x17;
        uint uVar3;
        if (U32(param_3 + 3 * 4) == 0)
        {
            uVar2 = 0x21;
            uVar3 = 0xFF;
        }
        else
        {
            uVar3 = 0xC0;
        }
        FUN_80056670((int)uVar2, (int)uVar3, 0x1800);
        iVar4 = 0;
        uint piVar6 = Enderecos.g_weapons;
        int iVar5 = 0x3F;
        do
        {
            if (S32(piVar6) == 0x202)
            {
                iVar4 = iVar4 + 1;
            }
            iVar5 = iVar5 - 1;
            piVar6 = piVar6 + 9 * 4;
        } while (-1 < iVar5);
        if (iVar4 < 4)
        {
            iVar4 = FUN_80016654(0x202, S32(param_2 + 4), unchecked((int)0xFF800000u),
                                 unchecked(S32(param_2 + 0xC) + -0x200000));
            ushort uVar1 = (ushort)rand();
            W16(0x8009A3E0u + (uint)iVar4 * 0x12 * 2, unchecked((ushort)((uVar1 & 0xFu) + 0x30u)));
            uVar1 = (ushort)rand();
            W16(0x8009A3E8u + (uint)iVar4 * 0x24, unchecked((ushort)((uVar1 & 0xFu) + 0x40u)));
            uVar1 = (ushort)rand();
            W16(0x8009A3D8u + (uint)iVar4 * 0x12 * 2, unchecked((ushort)((uVar1 & 0xFFFu) + 0xB800u)));
            W16(0x8009A3EAu + (uint)iVar4 * 0x24, 1);
        }
        return 2;
    }
}
