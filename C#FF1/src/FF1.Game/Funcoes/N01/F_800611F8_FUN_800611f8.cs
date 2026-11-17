// PS1 0x800611F8  FUN_800611f8
// Traduzido de: referencia/GAME/800611F8_FUN_800611f8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008d4c4 (índice alternado 0/1 dos draw envs), loading_max_files
// (0x80093566), DAT_80093e0c (loading_cur_files), DAT_80094038 (ponteiro para a tabela:
// word 0 = contagem, entradas de 5 words a partir de +4, contador em [3] e offset do nome
// em [4]), DAT_80094570 e DAT_80094818 (base dos nomes).
// DAT_800b8938 não está no cabeçalho do .c: o C já escreve o passo 0x5c e o assembly
// confirma (s0 = 0x800c - 30408 = 0x800B8938, índice (DAT_8008d4c4 & 1) * 0x5c), então
// o elemento é de 1 byte e a escala usada é a do C.
// Quadro(52): auStack_58[16] em sp+0x10 (base) e auStack_48/DRAW_PACKET em sp+0x20
// (addiu a0,sp,32 em 8006123C); local_30 é variável curta sem endereço tomado e fica
// como local; o loop sem fim final é o caminho de erro do original.
// Divisão: divisor loading_max_files já validado com trap 0x1c00 (zero) e trap 0x1800
// (int.MinValue / -1), como no C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800611F8)]
    public static int FUN_800611f8(uint param_1)
    {
        using var quadro = new Quadro(52);   // locais com endereço: auStack_58 +0x0, auStack_48 +0x10, local_44 +0x14, local_43 +0x15, local_42 +0x16, local_40 +0x18, local_3e +0x1A, local_3c +0x1C, local_3b +0x1D, local_3a +0x1E, local_38 +0x20, local_36 +0x22, local_34 +0x24, local_33 +0x25, local_32 +0x26, local_2e +0x2A, local_2c +0x2C, local_2b +0x2D, local_2a +0x2E, local_28 +0x30, local_26 +0x32
        int iVar1;
        int iVar2;
        uint puVar3;   // uint*
        int iVar4;
        short local_30;

        W32(Enderecos.loading_cur_files, S32(Enderecos.loading_cur_files) + 1);
        if (0 < S16(Enderecos.loading_max_files))
        {
            SetPolyG4(quadro.Endereco + 0x10);
            iVar4 = S32(Enderecos.loading_cur_files);
            if (S16(Enderecos.loading_max_files) < S32(Enderecos.loading_cur_files))
            {
                iVar4 = (int)S16(Enderecos.loading_max_files);
            }
            iVar2 = (int)S16(Enderecos.loading_max_files);
            if (iVar2 == 0)
            {
                trap(0x1C00u);
            }
            if ((iVar2 == -1) && ((uint)(iVar4 * 0xAA) == 0x80000000u))
            {
                trap(0x1800u);
            }
            W8(quadro.Endereco + 0x14, (byte)0xFF);
            W8(quadro.Endereco + 0x15, (byte)0);
            W8(quadro.Endereco + 0x16, (byte)0);
            W8(quadro.Endereco + 0x1C, (byte)0xFF);
            W8(quadro.Endereco + 0x1D, (byte)0);
            W8(quadro.Endereco + 0x1E, (byte)0);
            W8(quadro.Endereco + 0x24, (byte)0xD8);
            W8(quadro.Endereco + 0x25, (byte)0);
            W8(quadro.Endereco + 0x26, (byte)0xB2);
            W8(quadro.Endereco + 0x2C, (byte)0xD8);
            W8(quadro.Endereco + 0x2D, (byte)0);
            W8(quadro.Endereco + 0x2E, (byte)0xB2);
            W16(quadro.Endereco + 0x18, (ushort)0x4D);
            W16(quadro.Endereco + 0x1A, (ushort)0xCB);
            W16(quadro.Endereco + 0x20, (ushort)0x4D);
            W16(quadro.Endereco + 0x22, (ushort)0xD6);
            local_30 = (short)(((short)((iVar4 * 0xAA) / iVar2)) + 0x4D);
            W16(quadro.Endereco + 0x2A, (ushort)0xCB);
            W16(quadro.Endereco + 0x32, (ushort)0xD6);
            iVar4 = 0;
            W16(quadro.Endereco + 0x30, local_30);
            do
            {
                PutDrawEnv(0x800B8938 + (uint)((S32(0x8008D4C4) & 1) * 0x5C));
                DrawPrim(quadro.Endereco + 0x10);
                DrawSync(0);
                W32(0x8008D4C4, S32(0x8008D4C4) + 1);
                iVar4 = iVar4 + 1;
            } while (iVar4 < 2);
        }
        puVar3 = U32(0x80094038) + 1 * 4;
        iVar4 = (int)(FUN_80011f20(U32(U32(0x80094038))));
        memset(quadro.Endereco, 0, 0x10);
        strcpy(quadro.Endereco, param_1);
        iVar2 = 0;
        if (0 < iVar4)
        {
            do
            {
                iVar1 = memcmp(quadro.Endereco, puVar3, 0xC);
                iVar2 = iVar2 + 1;
                if (iVar1 == 0)
                {
                    W32(0x80094570, FUN_80011f20(U32(puVar3 + 3 * 4)));
                    iVar4 = (int)(FUN_80011f20(U32(puVar3 + 4 * 4)));
                    return iVar4 + S32(0x80094818);
                }
                puVar3 = puVar3 + 5 * 4;
            } while (iVar2 < iVar4);
        }
        do
        {
            FUN_80061120();
        } while (true);
    }
}
