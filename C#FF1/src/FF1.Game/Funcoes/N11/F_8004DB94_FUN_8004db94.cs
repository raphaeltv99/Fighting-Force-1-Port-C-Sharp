// PS1 0x8004DB94  FUN_8004db94
// Traduzido de: referencia/GAME/8004DB94_FUN_8004db94.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004DB94)]
    public static void FUN_8004db94(int param_1)
    {
        bool bVar1;
        short sVar2;
        int iVar3;
        uint puVar4;   // uint*
        uint piVar5;   // int*
        int iVar6;

        puVar4 = Enderecos.g_chars;
        bVar1 = false;
        if (((-0x1000001 < ((int)((U32(0x800B4344 + (uint)((param_1 * 0x3D) * 4))) + (U32(0x800B4328 + (uint)((param_1 * 0x3D) * 4)))))) && (1u < ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) - 0x112u))) && (U32(0x800B4324 + (uint)(param_1 * 0xF4)) != 0x114u))
        {
            iVar6 = 0;
            if (0 < S32(0x800940B0))
            {
                piVar5 = 0x800B43C8u;
                do
                {
                    if (((S16(piVar5 - 31 * 4)) != -1) && (0 < (S16((uint)(((int)piVar5) + -0x6E)))))
                    {
                        sVar2 = (short)(FUN_8001614c((int)(S16((uint)(((unchecked((int)0x800B4340u)) + (param_1 * 0xF4)) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + (param_1 * 0xF4)) + 2))), (int)(S16((uint)(((int)piVar5) + -0x86))), (int)(S16((uint)(((int)piVar5) + -0x7E)))));
                        if ((S32(0x800941A0) < 0x500) && (((int)(U32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4)))) < (S32(0x80093DD0) + 0x14)))
                        {
                            W32(0x800B4400 + (uint)((param_1 * 0x3D) * 4), (U32(0x800B4400 + (uint)((param_1 * 0x3D) * 4))) | 1u);
                        }
                        if (((S32(0x800941A0) < 0x1C0) && ((iVar3 = S32(piVar5 - 41 * 4)) != 0x93)) && ((iVar3 != 0x94) && (((iVar3 != 0xFC) && (iVar3 != 0xFB)) && (((int)(U32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4)))) <= S32(0x80093DD0)))))
                        {
                            FUN_80040e14(param_1, iVar6);
                            FUN_80019f00(puVar4, (int)(U32(0x800B3BE8 + (uint)((S16(piVar5 - 31 * 4)) * 4))), 0xFB);
                            W16(piVar5 - 30 * 4, (sVar2 >> 5) ^ 0x400);
                            FUN_8001f230(param_1, (uint)iVar6, 0x14);
                            FUN_80056670(0xB9, 0xFF, 0x1800);
                            bVar1 = true;
                            iVar3 = S32(0x80093DD0) + 0x14;
                            W32(piVar5 + 14 * 4, S32(piVar5 + 14 * 4) | 1);
                            W32(piVar5, iVar3);
                        }
                    }
                    iVar6 = iVar6 + 1;
                    piVar5 = piVar5 + 61 * 4;
                    puVar4 = puVar4 + 61 * 4;
                } while (iVar6 < S32(0x800940B0));
            }
            if (bVar1)
            {
                W32(0x800B43C8 + (uint)((param_1 * 0x3D) * 4), S32(0x80093DD0) + 0x50);
                FUN_800532b8(param_1);
            }
        }
        return;
    }
}
