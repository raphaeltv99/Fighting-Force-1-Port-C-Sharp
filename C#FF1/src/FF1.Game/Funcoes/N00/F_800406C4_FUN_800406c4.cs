// PS1 0x800406C4  FUN_800406c4
// Traduzido de: referencia/GAME/800406C4_FUN_800406c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800406C4)]
    public static uint FUN_800406c4(uint param_1, int param_2)   // param_1: uint*
    {
        ushort uVar1;
        uint uVar2;
        uint uVar3;
        uint puVar4;   // uint*
        uint puVar5;   // uint*

        puVar5 = param_1;
        if (param_2 == 0x340)
        {
            puVar5 = param_1 - 9 * 4;
            W32(param_1 - 8 * 4, 0xF0000000u);
            W32(param_1 - 7 * 4, 0xDC000000u);
            W32(param_1 - 6 * 4, 0x10000000u);
            W16(param_1 - 5 * 4, (ushort)0x3000);
            W16((uint)(((int)param_1) + -0x12), (ushort)0);
            W16(param_1 - 4 * 4, (ushort)0);
        }
        puVar4 = puVar5;
        if (param_2 == 0x341)
        {
            puVar4 = puVar5 - 9 * 4;
            W32(puVar5 - 8 * 4, 0x1000000u);
            W32(puVar5 - 7 * 4, 0xEF000000u);
            W32(puVar5 - 6 * 4, 0u);
            W16(puVar5 - 5 * 4, (ushort)0);
            W16((uint)(((int)puVar5) + -0x12), (ushort)0);
            W16(puVar5 - 4 * 4, (ushort)0);
        }
        puVar5 = puVar4;
        if (param_2 == 0x343)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 5 * 4, (ushort)0x2000);
        }
        puVar4 = puVar5;
        if (param_2 == 0x344)
        {
            puVar4 = puVar5 - 9 * 4;
            W16(puVar5 - 5 * 4, (ushort)0xD000);
        }
        puVar5 = puVar4;
        if (param_2 == 0x2E3)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 5 * 4, (ushort)0xED00);
            W16((uint)(((int)puVar4) + -0xE), (short)((U32(puVar4 - 8 * 4) + (uint)(S16(0x800805A0) * -0x4000)) >> 0x10));
            W16(puVar4 - 3 * 4, (short)((U32(puVar4 - 6 * 4) + (uint)(((short)(U16(0x800802D0 + (uint)((U16(puVar4 - 5 * 4) >> 5) * 2)))) * -0x4000)) >> 0x10));
        }
        puVar4 = puVar5;
        if (param_2 == 0x195)
        {
            puVar4 = puVar5 - 9 * 4;
            W16(puVar5 - 3 * 4, (ushort)0);
            W16((uint)(((int)puVar5) + -0xA), (ushort)0);
        }
        puVar5 = puVar4;
        if (param_2 == 0x2F2)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 3 * 4, (ushort)0);
            W16((uint)(((int)puVar4) + -0xA), (ushort)0);
        }
        puVar4 = puVar5;
        if (param_2 == 0xA8)
        {
            puVar4 = puVar5 - 9 * 4;
            W16((uint)(((int)puVar5) + -0xA), (ushort)0xFFFF);
            W16((uint)(((int)puVar5) + -6), (ushort)0xFFFF);
        }
        puVar5 = puVar4;
        if (param_2 == 0xA6)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 5 * 4, (ushort)0x7C00);
            W16((uint)(((int)puVar4) + -0xA), (ushort)0xFFFF);
        }
        puVar4 = puVar5;
        if (param_2 == 0xAF)
        {
            puVar4 = puVar5 - 9 * 4;
            W16(puVar5 - 5 * 4, (ushort)0xC000);
        }
        puVar5 = puVar4;
        if (param_2 == 0xA0)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 5 * 4, (ushort)0xC000);
            W16((uint)(((int)puVar4) + -0xA), (ushort)0xFFFF);
        }
        puVar4 = puVar5;
        if (param_2 == 0x2AF)
        {
            puVar4 = puVar5 - 9 * 4;
            W32(puVar5 - 6 * 4, 0x40000000u);
            W16(puVar5 - 2 * 4, (ushort)0);
        }
        puVar5 = puVar4;
        if (param_2 == 0xC7)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 5 * 4, (ushort)0xF000);
            W16(puVar4 - 3 * 4, (ushort)0x14);
        }
        puVar4 = puVar5;
        if (param_2 == 0xCA)
        {
            puVar4 = puVar5 - 9 * 4;
            W16(puVar5 - 5 * 4, (ushort)0xF000);
        }
        puVar5 = puVar4;
        if (param_2 == 0xCD)
        {
            puVar5 = puVar4 - 9 * 4;
            W16(puVar4 - 5 * 4, (ushort)0x1000);
        }
        puVar4 = puVar5;
        if (((uint)param_2 - 0x2B1u) < 2u)
        {
            puVar4 = puVar5 - 9 * 4;
            W16(puVar5 - 5 * 4, (ushort)0x1800);
        }
        // REVISAR resolvido: o C é `if ((param_2 - 0x204U < 2) || (puVar5 = puVar4, param_2 == 0x206))`.
        // Operador vírgula (doc 03, 7.2): `puVar5 = puVar4` só acontece se o primeiro teste falhar
        // (curto-circuito do ||); no caso verdadeiro o corpo sobrescreve puVar5 de qualquer jeito.
        bool bVirgula = ((uint)param_2 - 0x204u) < 2u;
        if (!bVirgula)
        {
            puVar5 = puVar4;
            bVirgula = param_2 == 0x206;
        }
        if (bVirgula)
        {
            puVar5 = puVar4 - 9 * 4;
            uVar1 = (ushort)rand();
            W16((uint)(((int)puVar4) + -0xA), uVar1 & 0x1F);
        }
        if (param_2 == 0x2B8)
        {
            uVar2 = rand();
            W32(puVar5 + 1 * 4, (uint)(((short)(U16(0x800802D0 + (uVar2 & 0x7FFu) * 2))) * 0x40) + U32(puVar5 - 8 * 4));
            W32(puVar5 + 3 * 4, (uint)(((short)(U16(0x800806D0 + (uVar2 & 0x7FFu) * 2))) * 0x40) + U32(puVar5 - 6 * 4));
            W32(puVar5, 0x1D9u);
            W32(puVar5 + 2 * 4, 0xFF700000u);
            W16(puVar5 + 4 * 4, U16(puVar5 - 5 * 4));
            W16((uint)(((int)puVar5) + 0x12), U16((uint)(((int)puVar5) + -0x12)));
            W16(puVar5 + 5 * 4, U16(puVar5 - 4 * 4));
            W16((uint)(((int)puVar5) + 0x1A), (ushort)0);
            // puVar5 + 0x1ffd1d84 (elementos de 4 bytes) = puVar5 + 0x7FF47610 = puVar5 - 0x800B89F0 (32 bits);
            // * 0x38E38E39 >> 2 é a divisão exata por 36 que o compilador gerou (assembly 800409C8–800409FC:
            // a0 = s0 - 0x800B89F0, multiplicação por 0x38E38E39 em shifts, sra 2, sh -6(s0)). Índice de
            // registro de 36 bytes a partir de 0x800B89F0. A conta em 32 bits (unchecked) é a mesma do MIPS.
            W16((uint)(((int)puVar5) + -6), (short)((((int)(puVar5 + 536681860 * 4)) * 0x38E38E39) >> 2));
            uVar3 = 1u;
        }
        else
        {
            uVar3 = 0u;
            if (param_2 == 0x2BE)
            {
                W32(puVar5 - 9 * 4, 0x2BDu);
                W16(puVar5 - 5 * 4, (ushort)0x8000);
                uVar3 = 0u;
            }
        }
        return uVar3;
    }
}
