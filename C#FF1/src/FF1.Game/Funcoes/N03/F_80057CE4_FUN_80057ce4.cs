// PS1 0x80057CE4  FUN_80057ce4
// Traduzido de: referencia/GAME/80057CE4_FUN_80057ce4.c
// Monta o rastro/posicao de um personagem em tres eixos. O modo 1 usa FUN_8001b9f4 e desloca o
// ponto pela tabela de angulo 0x800802D0/0x800806D0 (escala >>9, cauda *3>>10); os modos 3 e
// outros usam FUN_8001b9f4/FUN_8001cf08 e ajustam por 0x800990DA (offset por tipo de personagem).
// Escreve 6 shorts por amostra na tabela 0x800824AC[param_1 & 1] (modo 1 preenche 9 amostras;
// os outros deslocam 16 e escrevem a ultima) e copia 0x10 bytes para 0x800B5158 + param_1*0x10.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80057CE4)]
    public static void FUN_80057ce4(uint param_1, uint param_2)
    {
        short sVar1 = 0;
        short local_48;
        short local_46;
        short local_44;
        short local_42;
        short local_40;
        int iVar2;
        int iVar3;
        int iVar4;
        uint uVar5;
        uint psVar6;
        uint psVar7;

        using var quadro = new Quadro(88);   // local_38/34/30 em +0x20..+0x28; shorts em +0x10..+0x1a
        if (S16(0x800B437Cu + (uint)(param_1 * 0x7A * 2)) == 1)
        {
            FUN_8001b9f4((int)param_1, (int)param_2, quadro.Endereco + 0x20);
            iVar2 = S32(0x800B4340u + (uint)(param_1 * 0x3D * 4));
            iVar3 = S32(0x800B4344u + (uint)(param_1 * 0x3D * 4));
            iVar4 = S32(0x800B4348u + (uint)(param_1 * 0x3D * 4));
            uVar5 = (uint)FUN_8001614c(0, 0,
                                       (S32(quadro.Endereco + 0x20) - iVar2) >> 0x10,
                                       (S32(quadro.Endereco + 0x28) - iVar4) >> 0x10);
            uVar5 = uVar5 >> 4 & 0xFFE;
            psVar7 = 0x800802D0u + uVar5;
            local_48 = (short)((short)((uint)(S32(quadro.Endereco + 0x20) - iVar2) >> 0x10)
                               + (S16(psVar7) >> 9));
            psVar6 = 0x800806D0u + uVar5;
            local_44 = (short)((short)((uint)(S32(quadro.Endereco + 0x28) - iVar4) >> 0x10)
                               - (S16(psVar6) >> 9));
            local_46 = (short)((uint)(S32(quadro.Endereco + 0x24) - iVar3) >> 0x10);
            local_42 = (short)(local_48 - (short)(S16(psVar7) * 3 >> 10));
            sVar1 = (short)(local_44 + (short)(S16(psVar6) * 3 >> 10));
            local_40 = local_46;
        }
        else
        {
            if (S16(0x800B437Cu + (uint)(param_1 * 0x7A * 2)) == 3)
            {
                FUN_8001b9f4((int)param_1, (int)param_2, quadro.Endereco + 0x20);
            }
            else
            {
                FUN_8001cf08((int)param_1, 0, quadro.Endereco + 0x20);
            }
            local_48 = (short)((uint)(S32(quadro.Endereco + 0x20) -
                                      S32(0x800B4340u + (uint)(param_1 * 0x3D * 4))) >> 0x10);
            local_46 = (short)((uint)(S32(quadro.Endereco + 0x24) -
                                      S32(0x800B4344u + (uint)(param_1 * 0x3D * 4))) >> 0x10);
            local_44 = (short)((uint)(S32(quadro.Endereco + 0x28) -
                                      S32(0x800B4348u + (uint)(param_1 * 0x3D * 4))) >> 0x10);
            local_42 = (short)((uint)((S32(quadro.Endereco + 0x20) -
                                       S32(0x800B4340u + (uint)(param_1 * 0x3D * 4))) >> 0x10) * 5 >> 3);
            local_40 = (short)((short)((((S32(quadro.Endereco + 0x24) -
                                          S32(0x800B4344u + (uint)(param_1 * 0x3D * 4))) >> 0x10) -
                                        (int)S16(0x800990DAu +
                                                 (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)))
                                       * 5 >> 3)
                              + S16(0x800990DAu +
                                    (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)));
            sVar1 = (short)((uint)((S32(quadro.Endereco + 0x28) -
                                    S32(0x800B4348u + (uint)(param_1 * 0x3D * 4))) >> 0x10) * 5 >> 3);
        }
        // MIPS 0x80057F0C: lw v0,0x24ac(at); 0x80057F14: lw a0,0(v0) — duas cargas (tabela -> buffer),
        // o C do Ghidra mostra so uma; sem a segunda o porte escreve em cima dos ponteiros da tabela.
        psVar6 = U32(U32(0x800824ACu + (uint)((param_1 & 1u) * 4)));
        iVar2 = 0;
        if (S16(0x800B437Au + (uint)(param_1 * 0x7A * 2)) == 1)
        {
            do
            {
                W16(psVar6, (ushort)local_48);
                W16(psVar6 + 2, (ushort)local_46);
                W16(psVar6 + 4, (ushort)local_44);
                W16(psVar6 + 8, (ushort)local_42);
                W16(psVar6 + 10, (ushort)local_40);
                W16(psVar6 + 12, (ushort)sVar1);
                iVar2 = iVar2 + 2;
                psVar6 = psVar6 + 16;
            } while (iVar2 < 0x12);
        }
        else
        {
            do
            {
                W16(psVar6, U16(psVar6 + 0x10));
                W16(psVar6 + 2, U16(psVar6 + 0x12));
                W16(psVar6 + 4, U16(psVar6 + 0x14));
                iVar2 = iVar2 + 1;
                psVar6 = psVar6 + 8;
            } while (iVar2 < 0x10);
            W16(psVar6, (ushort)local_48);
            W16(psVar6 + 2, (ushort)local_46);
            W16(psVar6 + 4, (ushort)local_44);
            W16(psVar6 + 8, (ushort)local_42);
            W16(psVar6 + 10, (ushort)local_40);
            W16(psVar6 + 12, (ushort)sVar1);
        }
        iVar2 = (int)((uint)(ushort)S16(0x800B437Au + (uint)(param_1 * 0x7A * 2)) << 0x10) >> 0x12;
        if (7 < iVar2)
        {
            W16(0x800B437Cu + (uint)(param_1 * 0x7A * 2), 0);
            W16(0x800B437Au + (uint)(param_1 * 0x7A * 2), 0);
        }
        FUN_80011f50(0x800B5158u + param_1 * 0x10,
                     0x800A1870u + (uint)((U16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) & 1) * 0x10)
                                 + (uint)(iVar2 * 0x20),
                     0x10);
        return;
    }
}
