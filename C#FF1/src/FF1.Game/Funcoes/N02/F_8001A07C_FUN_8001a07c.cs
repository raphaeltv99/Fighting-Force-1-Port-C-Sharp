// PS1 0x8001A07C  FUN_8001a07c
// Traduzido de: referencia/GAME/8001A07C_FUN_8001a07c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// DAT_800b4340._2_2_ e afins = metade de 16 bits (offset +2) do dword: lh em 0x800B4342;
// DAT_800b4434._2_2_ = 0x800B4436 e DAT_800b443c._2_2_ = 0x800B443E.
// FUN_80016478 deixa v0 = FUN_800164cc (distancia); o C guarda como iVar1/iVar2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001A07C)]
    public static uint FUN_8001a07c(int param_1)
    {
        int iVar1;
        int iVar2;
        uint uVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;

        iVar1 = FUN_80016478((int)S16(0x800B4342), (int)S16(0x800B434A), (int)S16(0x800B4436), (int)S16(0x800B443E));
        iVar2 = FUN_8002371c((int)(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4)));
        if (iVar2 == 0x57)
        {
            iVar2 = 0x160;
        }
        else if ((iVar2 == 0x52) || (iVar2 == 0x45))
        {
            iVar2 = 0x118;
        }
        else
        {
            if (iVar2 != 0x9E)
            {
                return 0;
            }
            iVar2 = (int)U32(0x800B433C + (uint)((param_1 * 0x3D) * 4));
        }
        uVar3 = 0;
        if (U32(0x800940B0) == 2)
        {
            iVar4 = 1 - param_1;
            iVar5 = (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)) +
                          (uint)(S16(0x800802D0u + (uint)(S16(0x800B4350u + (uint)((param_1 * 0x7A) * 2)) * 2)) * iVar2));
            iVar6 = iVar5 - (int)U32(0x800B4340 + (uint)((iVar4 * 0x3D) * 4));
            iVar2 = (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)) -
                          (uint)(S16(0x800806D0u + (uint)(S16(0x800B4350u + (uint)((param_1 * 0x7A) * 2)) * 2)) * iVar2));
            iVar7 = iVar2 - (int)U32(0x800B4348 + (uint)((iVar4 * 0x3D) * 4));
            iVar2 = FUN_80016478((int)U32(0x800B4340 + (uint)((iVar4 * 0x3D) * 4)) >> 0x10,
                                 (int)U32(0x800B4348 + (uint)((iVar4 * 0x3D) * 4)) >> 0x10,
                                 iVar5 >> 0x10, iVar2 >> 0x10);
            if (S16(0x800B435Au + (uint)((param_1 * 0x7A) * 2)) < 1)
            {
                iVar7 = 0;
                iVar6 = 0;
            }
            if ((iVar2 < iVar1) || (S16(0x800B435Au + (uint)((iVar4 * 0x7A) * 2)) < 1))
            {
                iVar7 = 0;
                iVar6 = 0;
            }
            uVar3 = 1;
            if ((((uint)iVar6 + 0x4000000u) < 0x8000001u) && (((uint)iVar7 + 0x4000000u) < 0x8000001u))
            {
                uVar3 = 0;
            }
        }
        return uVar3;
    }
}
