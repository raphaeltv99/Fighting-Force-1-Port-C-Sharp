// PS1 0x800553F0  FUN_800553f0
// Traduzido de: referencia/GAME/800553F0_FUN_800553f0.c
// Acumula o deslocamento vertical do personagem param_1 (0x800B4344 + 0x800B439A*0x10000, com o
// contador de 0x800B439A crescendo 4 por quadro e limitado por 0x80092934) e, quando o acumulador
// fica nao-negativo, zera-o, marca o alvo 0x800B43C4 em 0x8009A3E2 (passo 0x24) e troca a animacao
// para 0xCC/0xCE; no nivel 8 toca o som 0xE5. Sem tratador (0x800B431C = -1) reaplica a animacao atual.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800553F0)]
    public static void FUN_800553f0(int param_1)
    {
        int iVar4 = param_1 * 0xF4;
        sbyte cVar1 = S8(0x800B439Au + (uint)iVar4);
        uint uVar8 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        byte cVar2 = U8(0x800B439Au + (uint)iVar4);
        int iVar5 = S32(0x800B4344u + (uint)(param_1 * 0x3D * 4));
        W8(0x800B439Au + (uint)iVar4, (byte)(cVar2 + 4));
        int iVar6 = S32(0x80092934u);
        bool bVar3 = iVar6 < (sbyte)(cVar2 + 4);
        W32(0x800B4344u + (uint)(param_1 * 0x3D * 4), (uint)(iVar5 + cVar1 * 0x10000));
        if (bVar3)
        {
            W8(0x800B439Au + (uint)iVar4, (byte)iVar6);
        }
        if (-1 < S32(0x800B4344u + (uint)(param_1 * 0x3D * 4)))
        {
            iVar6 = S32(0x800B43C4u + (uint)iVar4);
            W32(0x800B4344u + (uint)(param_1 * 0x3D * 4), 0u);
            if (iVar6 != -1)
            {
                W16(0x8009A3E2u + (uint)(iVar6 * 0x24), 1);
            }
            uint uVar7;
            if (S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)) == 0xCB)
            {
                uVar7 = 0xCC;
            }
            else
            {
                uVar7 = 0xCE;
            }
            FUN_8004c4d8((int)(0x800B4318u + (uint)iVar4), (int)uVar8, (int)uVar7);
            if (S32(0x80093D58) == 8)
            {
                FUN_80056670(0xE5, 0xFF, 0x1800);
            }
        }
        if (U32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == 0xFFFFFFFFu)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)iVar4), (int)uVar8,
                         S32(0x800B4324u + (uint)(param_1 * 0x3D * 4)));
        }
        return;
    }
}
