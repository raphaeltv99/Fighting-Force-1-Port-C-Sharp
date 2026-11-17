// PS1 0x80021220  FUN_80021220
// Traduzido de: referencia/GAME/80021220_FUN_80021220.c
// Ao estourar o contador (param_1+0x10) cria o item 0x1EC e marca 0x40 em 0x8009A3E0[i*0x12]
// e zera 0x8009A3E8[i*0x24]; gera a grade 3x3 de 0x180000/0x200000 em torno de param_2[1..3]
// com FUN_80031660 e avanca *param_2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80021220)]
    public static uint FUN_80021220(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        ushort uVar1 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
        W16(param_1 + 0x10, uVar1);
        if ((int)((uint)uVar1 << 0x10) < 0)
        {
            W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
            FUN_80056670(0x71, 0xFF, 0x1800);
            int iVar7 = S32(param_2 + 4);
            int iVar5 = S32(param_2 + 8);
            int iVar4 = S32(param_2 + 3 * 4);
            W32(param_2, S32(param_2) + 1);
            int iVar2 = FUN_800167c4(0x1EC, iVar7, iVar5, iVar4, 0);
            int iVar6 = iVar7 - 0x180000;
            int iVar3 = iVar5 - 0x200000;
            iVar4 = iVar4 - 0x100000;
            W16(0x8009A3E0u + (uint)(iVar2 * 0x12 * 2), 0x40);
            W16(0x8009A3E8u + (uint)(iVar2 * 0x24), 0);
            FUN_80031660(unchecked((uint)iVar6), unchecked((uint)iVar3), unchecked((uint)iVar4), 0);
            FUN_80031660(unchecked((uint)iVar7), unchecked((uint)iVar3), unchecked((uint)iVar4), 0);
            iVar2 = iVar7 + 0x180000;
            FUN_80031660(unchecked((uint)iVar2), unchecked((uint)iVar3), unchecked((uint)iVar4), 0);
            FUN_80031660(unchecked((uint)iVar6), unchecked((uint)iVar5), unchecked((uint)iVar4), 0);
            FUN_80031660(unchecked((uint)iVar7), unchecked((uint)iVar5), unchecked((uint)iVar4), 0);
            FUN_80031660(unchecked((uint)iVar2), unchecked((uint)iVar5), unchecked((uint)iVar4), 0);
            iVar5 = iVar5 + 0x200000;
            FUN_80031660(unchecked((uint)iVar6), unchecked((uint)iVar5), unchecked((uint)iVar4), 0);
            FUN_80031660(unchecked((uint)iVar7), unchecked((uint)iVar5), unchecked((uint)iVar4), 0);
            FUN_80031660(unchecked((uint)iVar2), unchecked((uint)iVar5), unchecked((uint)iVar4), 0);
        }
        return 1;
    }
}
