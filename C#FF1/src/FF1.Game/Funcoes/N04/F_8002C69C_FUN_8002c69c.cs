// PS1 0x8002C69C  FUN_8002c69c
// Traduzido de: referencia/GAME/8002C69C_FUN_8002c69c.c e do desmonte.
// Inicializa o som (0x1E) quando zero, senao atualiza volume (FUN_800568c8/FUN_80056840). Dentro da
// janela (uint)(0x80093DD0-0x1A4) < 0xD2 roda o ramo do motor; fora dela reposiciona o objeto nos
// marcos 0x78/0xF0/0x276 e segue o angulo pelo seno/cosseno das tabelas 0x800802D0/0x800806D0.
// Offsets de palavra do C: param_1[1]=+4, [2]=+8, [3]=+0xC, [4]=+0x10, [5]=+0x14, [6]=+0x18, [7]=+0x1C.
// Deslocamentos conferidos no assembly (sra/srl/sltiu).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002C69C)]
    public static void FUN_8002c69c(int param_1)
    {
        using var quadro = new Quadro(32);
        // o C declara local_3c[9], mas FUN_80046884 so grava um word (local_3c[0]).
        uint p40 = quadro.Endereco + 0x10;
        uint p3c = quadro.Endereco + 0x14;

        if (S16((uint)(param_1 + 0x1E)) == 0)
        {
            uint s = FUN_80056670(0xD6, 0, 0x1800);
            W16((uint)(param_1 + 0x1E), unchecked((short)(s + 1)));
        }
        else
        {
            FUN_80046884(param_1 + 4, p40, p3c);
            W32(p40, unchecked((uint)FUN_80042820(S32(p40), 0xA0)));
            FUN_800568c8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)), S32(p40), S32(p3c));
            FUN_80056840(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)),
                         (int)S16((uint)(param_1 + 0x18)) * 2 + 0x1800);
        }

        int dd0 = S32(0x80093DD0u);
        if (unchecked((uint)(dd0 - 0x1A4)) < 0xD2u)
        {
            uint uu = U16((uint)(param_1 + 0x10));
            int raw = unchecked((int)((uu * 0xFFFFFFE0u + 0x4000u) * 0x10000u));
            int iVar6 = unchecked(S16((uint)(param_1 + 0x1C)) +
                                  (((raw >> 0x15) - (int)S16((uint)(param_1 + 0x1C))) >> 4));
            W16((uint)(param_1 + 0x1C), (short)iVar6);
            uint uVar10 = unchecked((uu * 0x20u + (uint)iVar6) & 0xFFFFu) >> 5;
            W16((uint)(param_1 + 0x10), (short)uVar10);
            if (uVar10 - 0x1E1u < 0x3Fu)
            {
                int t = unchecked((int)(0xFE800000u - U32((uint)(param_1 + 4))));
                W32((uint)(param_1 + 4), unchecked((uint)((t >> 5) + (int)U32((uint)(param_1 + 4)))));
                int a1 = unchecked((int)(0x13780000u - U32((uint)(param_1 + 0xC))));
                a1 >>= 13;
                a1 = -a1;
                int v1 = S16((uint)(param_1 + 0x14));
                v1 = v1 + ((a1 - v1) >> 4);
                W16((uint)(param_1 + 0x14), (short)v1);
                W32((uint)(param_1 + 0xC), unchecked(U32((uint)(param_1 + 0xC)) - (uint)((v1 << 16) >> 8)));
                int a = S16((uint)(param_1 + 0x14));
                W16((uint)(param_1 + 0x18), (short)(a >= 0 ? a >> 6 : (-a) >> 6));
            }
        }
        else
        {
            if (dd0 < 2)
            {
                W32((uint)(param_1 + 4), 0x30000000u);
                W32((uint)(param_1 + 0xC), 0x60000000u);
                W16(0x80093DECu, unchecked((ushort)-0x1000));
                W16(0x80093DEEu, 0x3000);
            }
            if (dd0 == 0x78)
            {
                W16(0x80093DECu, unchecked((ushort)-0xC00));
                W16(0x80093DEEu, 0x3000);
            }
            if (dd0 == 0xF0)
            {
                W16(0x80093DECu, unchecked((ushort)-0x100));
                W16(0x80093DEEu, 0x1400);
            }
            if (dd0 == 0x276)
            {
                W16(0x80093DECu, unchecked((ushort)-0x6000));
                W16(0x80093DEEu, 0x6000);
            }
            uint uVar1 = U16((uint)(param_1 + 0x10));
            uint uVar2 = U16((uint)(param_1 + 0x12));
            uint uVar3 = U16((uint)(param_1 + 0x14));
            int iVar6 = unchecked(FUN_8001614c((int)S16((uint)(param_1 + 6)), (int)S16((uint)(param_1 + 0xE)),
                                               (int)S16(0x80093DECu), (int)S16(0x80093DEEu)) -
                                  (int)(uVar1 * 0x20u));
            short sVar4 = (short)iVar6;
            int iVar7 = unchecked(iVar6 * 0x10000);
            if ((iVar6 * 0x10000 >> 0x10) > 0x2000)
            {
                sVar4 = 0x2000;
                iVar7 = 0x20000000;
            }
            if ((iVar7 >> 0x10) < -0x2000)
            {
                sVar4 = -0x2000;
            }
            if (unchecked((uint)(dd0 - 0x169)) < 0xEFu)
            {
                sVar4 = 0;
            }
            iVar6 = unchecked((int)uVar3 - (((int)(short)uVar3 + (int)sVar4) >> 4));
            uint uVar10 = unchecked((uint)(uVar1 - (uint)((iVar6 * 0x10000) >> 0x1A)) & 0x7FFu);
            int a1v = S32(0x800941A0u) + -0x400;
            if (0x400 < a1v)
            {
                a1v = 0x400;
            }
            if (unchecked((uint)(dd0 - 0x10E)) > 0x167u)
            {
                a1v = a1v << 1;
            }
            uint uVar8 = unchecked((uint)((int)uVar2 + ((a1v - (int)(short)uVar2) >> 5)));
            ushort uVar1b = U16(0x800802D0u + ((uVar8 >> 4) & 0xFFEu));
            int iVar9 = (int)((uint)uVar1b << 0x10) >> 0x15;
            W16((uint)(param_1 + 0x18), (short)iVar9);
            int iVar7b = (int)(uVar10 << 0x10) >> 0xF;
            W32((uint)(param_1 + 4), unchecked((uint)(
                iVar9 * (int)S16(0x800802D0u + unchecked((uint)iVar7b)) + (int)U32((uint)(param_1 + 4)))));
            W32((uint)(param_1 + 0xC), unchecked(U32((uint)(param_1 + 0xC)) -
                (uint)(iVar9 * (int)S16(0x800806D0u + unchecked((uint)iVar7b)))));
            W16((uint)(param_1 + 0x10), (short)uVar10);
            W16((uint)(param_1 + 0x12), (short)uVar8);
            W16((uint)(param_1 + 0x14), (short)iVar6);
        }

        W32((uint)(param_1 + 8), unchecked((uint)(
            (S16(0x800802D0u + unchecked((uint)((dd0 << 4) & 0xFF0))) << 4) + unchecked((int)0xFE900000u))));
        if (dd0 == 0x41A)
        {
            W32((uint)param_1, 0x37u);
            FUN_800567f8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)));
        }
    }
}
