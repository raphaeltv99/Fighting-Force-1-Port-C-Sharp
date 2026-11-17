// PS1 0x800403DC  FUN_800403dc
// Traduzido de: referencia/GAME/800403DC_FUN_800403dc.c
// Rascunho revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800403DC)]
    public static void FUN_800403dc(int param_1)
    {
        using var quadro = new Quadro(64);   // local_30 em sp+0x10, local_2c[9] em sp+0x14
        short sVar1;
        uint uVar2;
        int iVar3;

        if (S16((uint)(param_1 + 0x16)) == 0)
        {
            sVar1 = (short)FUN_80056670(0xF3, 0xFF, 0x1800);
            W16((uint)(param_1 + 0x16), sVar1 + 1);
        }
        else
        {
            FUN_80046884(param_1 + 4, quadro.Endereco + 0x10, quadro.Endereco + 0x14);
            FUN_800568c8((uint)(S16((uint)(param_1 + 0x16)) - 1), S32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14));
        }
        if (S16((uint)(param_1 + 0x1E)) == 1)
        {
            W32((uint)(param_1 + 8), 0xFA240000u);
            // MIPS 0x8004045C: sra v1,v1,5 sobre (short +0x10) + 0x6000
            uVar2 = (uint)((S16((uint)(param_1 + 0x10)) + 0x6000) >> 5);
            sVar1 = S16(0x800802D0 + (uVar2 & 0x7FFu) * 2);
            // MIPS 0x800404A0..0x800404B4: * 25000 (0x61A8)
            W32((uint)(param_1 + 4), S32(0x800B4340) + S16(0x800802D0 + ((uVar2 + 0x200u) & 0x7FFu) * 2) * 25000);
            iVar3 = S32(0x800B4348);
            W16((uint)(param_1 + 0x14), (ushort)0xF800);
            W16((uint)(param_1 + 0x10), S16((uint)(param_1 + 0x10)) + 0x40);
            W32((uint)(param_1 + 0xC), iVar3 + sVar1 * 25000);
        }
        else
        {
            if (S16((uint)(param_1 + 0x1E)) == 2)
            {
                W32((uint)(param_1 + 8), 0xFA240000u);
                W32((uint)(param_1 + 4), S32((uint)(param_1 + 4)) + 0x780000);
                iVar3 = S32(0x800B4348);
                W16((uint)(param_1 + 0x12), (ushort)0x400);
                W16((uint)(param_1 + 0x10), (ushort)0x4000);
                iVar3 = iVar3 + 0xFA00000;
            }
            else
            {
                W32((uint)(param_1 + 8), 0xF4480000u);
                W16((uint)(param_1 + 0x18), (ushort)200);
                if (S16((uint)(param_1 + 0x1A)) < 2)
                {
                    if (S16((uint)(param_1 + 0x14)) < 0)
                    {
                        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + 0x400);
                    }
                    if (S16((uint)(param_1 + 0x1A)) == 0)
                    {
                        if (S32((uint)(param_1 + 0xC)) < -0x9600000)
                        {
                            W16((uint)(param_1 + 0x1A), (ushort)2);
                        }
                    }
                    else if ((S16((uint)(param_1 + 0x1A)) == 1) && (0x3E800000 < S32((uint)(param_1 + 0xC))))
                    {
                        W16((uint)(param_1 + 0x1A), (ushort)2);
                    }
                }
                else if (S16((uint)(param_1 + 0x1A)) == 2)
                {
                    W16((uint)(param_1 + 0x10), S16((uint)(param_1 + 0x10)) + 0x100);
                    if (-0x1000 < S16((uint)(param_1 + 0x14)))
                    {
                        W16((uint)(param_1 + 0x14), S16((uint)(param_1 + 0x14)) + -0x140);
                    }
                    // MIPS 0x80040608/0x80040620: lhu + srl 5
                    if ((U16((uint)(param_1 + 0x10)) >> 5) == 0)
                    {
                        W16((uint)(param_1 + 0x1A), (ushort)0);
                    }
                    if ((U16((uint)(param_1 + 0x10)) >> 5) == 0x400)
                    {
                        W16((uint)(param_1 + 0x1A), (ushort)1);
                    }
                }
                uVar2 = (uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10) >> 0x15));
                sVar1 = S16(0x800802D0 + ((uVar2 + 0x200u) & 0x7FFu) * 2);
                W32((uint)(param_1 + 4), S32((uint)(param_1 + 4)) + S16((uint)(param_1 + 0x18)) * (int)S16(0x800802D0 + (uVar2 & 0x7FFu) * 2));
                iVar3 = S32((uint)(param_1 + 0xC)) - S16((uint)(param_1 + 0x18)) * (int)sVar1;
            }
            W32((uint)(param_1 + 0xC), iVar3);
        }
        W16((uint)(param_1 + 0x1C), S16((uint)(param_1 + 0x1C)) + 0x100);
        return;
    }
}
