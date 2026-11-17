// PS1 0x8004A4CC  FUN_8004a4cc
// Traduzido de: referencia/GAME/8004A4CC_FUN_8004a4cc.c
// iVar9/a03c0 etc. são deslocamentos em bytes: o assembly (8004A4F8-8004A518) soma 0x800B0000 ao
// índice (0x1e8 = 2 * 0xF4, passo 0xF4), por isso 0x800B434C/0x800B43BC/0x800B43C0 + i*0xF4.
// (&DAT_800b4340 + idx * 0xf4 + 2): short 0x800B4342 (lh 0x4342 encadeado com o índice da
// personagem, 8004A550-8004A56C).
// piVar8 = &DAT_800b45a4 + i * 0x3d words = 0x800B45A4 + i * 0xF4 (addiu t3, t3, 244).
// (&DAT_800b43bc + iVar2 * 0xf4) = 0x800B43BC + iVar2 * 0xF4 (8004A6C8).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004A4CC)]
    public static void FUN_8004a4cc()
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        uint piVar5;
        int iVar6;
        uint piVar7;
        uint piVar8;
        int iVar9;
        int iVar10;
        uint puVar11;

        iVar10 = 2;
        puVar11 = 0x80093F48u;
        iVar9 = 0x1E8;
        do
        {
            if (((S16(0x800B434C + (uint)iVar9) != -1) &&
                 ((uint)(S32(0x800B43BC + (uint)iVar9) - 1) < 2u)) &&
                (S32(0x800B43C0 + (uint)iVar9) != -1))
            {
                iVar2 = S16(0x800B4342 + (uint)iVar9);
                iVar4 = S16(0x800B4342 + (uint)(S32(0x800B43C0 + (uint)iVar9) * 0xf4));
                uVar1 = FUN_800163f4(iVar2, iVar2, iVar4, iVar4);
                W32(puVar11, (uint)uVar1);
            }
            puVar11 = puVar11 + 4;
            iVar10 = iVar10 + 1;
            iVar9 = iVar9 + 0xf4;
        } while (iVar10 < 8);
        iVar10 = 2;
        piVar8 = 0x800B45A4u;
        iVar9 = 0x1E8;
        piVar7 = 0x80093F48u;
        do
        {
            if (((S16(0x800B434C + (uint)iVar9) != -1) && (S32(piVar8) == 1)) &&
                (S32(0x800B43C0 + (uint)iVar9) != -1))
            {
                iVar6 = S32(piVar7);
                iVar3 = 2;
                piVar5 = 0x80093F48u;
                iVar4 = 0x1E8;
                iVar2 = iVar10;
                do
                {
                    if (((iVar3 != iVar10) && (S16(0x800B434C + (uint)iVar4) != -1)) &&
                        ((S32(0x800B43BC + (uint)iVar4) == 2 &&
                          ((S32(0x800B43C0 + (uint)iVar4) == S32(0x800B43C0 + (uint)iVar9) &&
                            (S32(piVar5) < iVar6))))))
                    {
                        iVar6 = S32(piVar7);
                        iVar2 = iVar3;
                    }
                    piVar5 = piVar5 + 4;
                    iVar3 = iVar3 + 1;
                    iVar4 = iVar4 + 0xf4;
                } while (iVar3 < 8);
                if (iVar2 != iVar10)
                {
                    W32(piVar8, 2);
                    W32(0x800B43BC + (uint)(iVar2 * 0xf4), 1);
                }
            }
            piVar8 = piVar8 + 61 * 4;
            iVar9 = iVar9 + 0xf4;
            iVar10 = iVar10 + 1;
            piVar7 = piVar7 + 4;
        } while (iVar10 < 8);
        return;
    }
}
