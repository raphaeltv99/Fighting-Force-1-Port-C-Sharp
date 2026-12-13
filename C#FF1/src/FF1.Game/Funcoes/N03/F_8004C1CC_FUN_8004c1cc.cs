// PS1 0x8004C1CC  FUN_8004c1cc
// Traduzido de: referencia/GAME/8004C1CC_FUN_8004c1cc.c
// Carrega o arquivo cujo nome esta em g_level (0x80093D58) + 0x78 para 0x116000 (memcpy =
// Copiar), interpreta o bloco em 0x800BCDE0 e depois faz o mesmo com g_level + 0x91 para
// 0x800A7E58. Cada entrada do bloco comeca com [0] = deslocamento em words para a proxima
// entrada e [1] = quantidade de slots de offsets; em 0x80084F84 + i*0x10 ficam a contagem,
// o ponteiro para os offsets, o inicio dos registros de 0xC bytes e o acumulador de flags.
// Os registros sao percorridos duas vezes: a 1a marca 0x80000000 | (tabela 0x8007F60C << 16)
// nos offsets e a 2a acumula 0x8007F60C e troca o id pelo valor de 0x8007F608.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C1CC)]
    public static void FUN_8004c1cc()
    {
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar9;
        uint puVar2;
        uint piVar1;
        uint piVar3;
        uint piVar7;
        uint piVar8;

        FUN_80061448((int)(U32(0x80093D58u) + 0x78), 0x116000u);
        Copiar(0x800BCDE0u, 0x116000u, (int)U32(0x800947D0u));
        iVar9 = 0;
        // sltiu em 0x8004C218: comparação sem sinal.
        if (0x1800u < U32(0x800947D0u))
        {
            while (true)
            {
            }
        }
        piVar8 = 0x800BCDE0u + (U32(0x800947D0u) & 0xFFFFFFFCu);
        if (0x800BCDE0u < piVar8)
        {
            iVar4 = 0;
            piVar3 = 0x800BCDE0u;
            do
            {
                piVar7 = piVar3 + U32(piVar3) * 4;
                W32(0x80084F84u + (uint)iVar4, U32(piVar3 + 4));
                W32(0x80084F88u + (uint)iVar4, piVar3 + 2 * 4);
                W32(0x80084F90u + (uint)iVar4, 0);
                W32(0x80084F8Cu + (uint)iVar4, piVar3 + 2 * 4 + U32(0x80084F84u + (uint)iVar4) * 4);
                iVar6 = 0;
                if (0 < S32(0x80084F84u + (uint)iVar4))
                {
                    iVar5 = 0;
                    do
                    {
                        uint p84f88 = U32(0x80084F88u + (uint)iVar4);
                        uint pRegs = U32(0x80084F8Cu + (uint)iVar4) + U32(p84f88 + (uint)iVar5) * 4;
                        do
                        {
                            uint uVar0 = U32(0x8007F60Cu + (uint)(U32(pRegs) * 8));
                            if (uVar0 != 0)
                            {
                                puVar2 = p84f88 + (uint)iVar5;
                                W32(puVar2, uVar0 << 0x10 | U32(puVar2) | 0x80000000u);
                            }
                            piVar1 = pRegs + 2 * 4;
                            pRegs = pRegs + 3 * 4;
                        } while (U32(piVar1) != 0);
                        iVar6 = iVar6 + 1;
                        iVar5 = iVar5 + 4;
                    } while (iVar6 < S32(0x80084F84u + (uint)iVar4));
                }
                piVar3 = U32(0x80084F8Cu + (uint)iVar4) + 4;
                while (piVar3 < piVar7)
                {
                    W32(0x80084F90u + (uint)iVar4,
                        U32(0x80084F90u + (uint)iVar4) | U32(0x8007F60Cu + (uint)(U32(piVar3) * 8)));
                    W32(piVar3, U32(0x8007F608u + (uint)(U32(piVar3) * 8)));
                    piVar3 = piVar3 + 12;
                }
                iVar4 = iVar4 + 0x10;
                iVar9 = iVar9 + 1;
                piVar3 = piVar7;
            } while (piVar7 < piVar8);
        }
        FUN_80061448((int)(U32(0x80093D58u) + 0x91), 0x116000u);
        Copiar(0x800A7E58u, 0x116000u, (int)U32(0x800947D0u));
        return;
    }
}
