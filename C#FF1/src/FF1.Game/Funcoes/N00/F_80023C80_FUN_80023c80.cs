// PS1 0x80023C80  FUN_80023c80
// Traduzido de: referencia/GAME/80023C80_FUN_80023c80.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80023C80)]
    public static uint FUN_80023c80(int param_1)
    {
        int iVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        int iVar5;

        iVar1 = param_1 * 0xF4;
        iVar4 = (int)(U32(0x800B431C + (uint)((param_1 * 0x3D) * 4)));
        if ((iVar4 < 0) || ((S16(0x800B4378 + (uint)iVar1)) <= iVar4))
        {
            uVar2 = 0u;
        }
        else
        {
            iVar3 = (int)(S16(0x800B4378 + (uint)iVar1));
            iVar5 = (iVar4 * 0x410) / iVar3;
            if (iVar3 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar3 == -1) && ((uint)(iVar4 * 0x410) == 0x80000000u))
            {
                trap(0x1800u);
            }
            if (0x400 < iVar5)
            {
                iVar5 = 0x400;
            }
            iVar4 = (((int)(S16(0x800B4376 + (uint)iVar1))) * ((int)((short)(U16(0x800806D0 + (uint)(iVar5 * 2)))))) >> 0xF;
            W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), ((S16(0x800B4372 + (uint)iVar1)) * 0x10000) - (((short)(U16(0x800802D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)))) * iVar4));
            W32(0x800B4348 + (uint)((param_1 * 0x3D) * 4), ((S16(0x800B4374 + (uint)iVar1)) * 0x10000) + (((short)(U16(0x800806D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)))) * iVar4));
            uVar2 = 1u;
        }
        return uVar2;
    }
}
