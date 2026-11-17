// PS1 0x800213F8  FUN_800213f8
// Traduzido de: referencia/GAME/800213F8_FUN_800213f8.c
// Bomba do carro: guarda o objeto em 0x800941CC e usa 0x80093D60 para o modo. No modo 1 o
// contador de param_1+0x10 escolhe o estado 0x4A..0x4C/0x46; ao estourar dispara 0x37C/0x25B e
// cria os itens 0x48/0x49 com angulo aleatorio 0x1C0..0x1FF/0x200..0x23F; com DAT != 1 apenas
// recarrega o contador para 4 e mantem o rastro 0x362.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800213F8)]
    public static uint FUN_800213f8(uint param_1, uint param_2, uint param_3, uint param_4)
    {
        W32(0x800941CCu, param_1);
        W16(param_2 + 0x16, 8);
        FUN_80056670(0x75, 0xFF, 0x1800);
        if (S32(0x80093D60u) == 1)
        {
            if (S16(param_1 + 0x10) < 0)
            {
                W16(param_1 + 0xC, 0);
                uint uVar4 = U32(param_2 + 4);
                uint uVar5 = U32(param_2 + 3 * 4);
                W32(param_2, 0x47);
                FUN_80056670(0x13, 0xFF, 0x1800);
                FUN_80031c50(0x37C, uVar4, U32(param_3 + 4), uVar5);
                FUN_80031c50(0x25B, U32(param_2 + 4), 0, U32(param_2 + 3 * 4));
                W32(0x800941A8u, 0x10);
                W32(0x80094190u, 8);
                int iVar3 = FUN_80016654(0x48, unchecked((int)uVar4), 0, unchecked((int)uVar5));
                ushort uVar2 = (ushort)rand();
                W16(0x8009A3E0u + (uint)(iVar3 * 0x12 * 2), unchecked((ushort)((uVar2 & 0x3F) + 0x1C0)));
                W16(0x8009A3D8u + (uint)(iVar3 * 0x12 * 2), 0xC00);
                iVar3 = FUN_80016654(0x49, unchecked((int)uVar4), 0, unchecked((int)uVar5));
                uVar2 = (ushort)rand();
                W16(0x8009A3E0u + (uint)(iVar3 * 0x12 * 2), unchecked((ushort)((uVar2 & 0x3F) + 0x200)));
                W16(0x8009A3D8u + (uint)(iVar3 * 0x12 * 2), 0xF400);
                W8(0x80093DD9u, 0);
            }
            else
            {
                FUN_8001697c(0x361, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
                short sVar1 = S16(param_1 + 0x10);
                uint uVar4 = 0x4A;
                if (sVar1 < 3)
                {
                    uVar4 = 0x4A;
                    if (sVar1 < 2)
                    {
                        uVar4 = 0x4B;
                        if (sVar1 < 1)
                        {
                            uVar4 = 0x4C;
                        }
                    }
                }
                else
                {
                    uVar4 = 0x46;
                }
                W32(param_2, uVar4);
                ushort uVar2 = unchecked((ushort)(S16(param_1 + 0x10) - 1));
                W16(param_1 + 0x10, uVar2);
                if ((int)((uint)uVar2 << 0x10) < 0)
                {
                    W16(param_1 + 0x10, 0);
                    W16(param_1 + 0xC, 0);
                    W8(0x80093DD9u, 0);
                    W16(param_4 + 0x8A, S16(param_4 + 0x8A) + 1);
                    W32(param_2, 0x4D);
                    W16(param_2 + 0x16, 0);
                    W16(param_2 + 0x1A, 0);
                }
            }
        }
        else
        {
            W16(param_1 + 0x10, 4);
            FUN_8001697c(0x362, S32(param_3), S32(param_3 + 4), S32(param_3 + 8));
        }
        return 1;
    }
}
