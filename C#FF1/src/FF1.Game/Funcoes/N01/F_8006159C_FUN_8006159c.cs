// PS1 0x8006159C  FUN_8006159c
// Traduzido de: referencia/GAME/8006159C_FUN_8006159c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8008008f (tabela de larguras de caractere), DAT_800802d0, DAT_800806d0 na
// mesma base de tabelas de 0x400 bytes, DAT_8009acc8 e DAT_800af4a8.
// Quadro(64) cobre o frame inteiro (addiu sp,sp,-64): local_30 em sp+0x10, local_2c em
// sp+0x14, local_28 em sp+0x18 e local_24 em sp+0x1c (sw 0x10/0x14/0x18/0x1c(sp)); o
// retângulo passado à FUN_80012594 é sp+0x10 (addiu a0,sp,16).
// FUN_80012594 no C# declarada com 2 parâmetros: o terceiro argumento (a2 = 0 no
// assembly, addiu a2,zero... em 80061680) não é usado pela função portada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006159C)]
    public static void FUN_8006159c(uint param_1, int param_2, uint param_3, int param_4)   // param_1: char*
    {
        using var quadro = new Quadro(64);   // local_30 +0x10, local_2c +0x14, local_28 +0x18, local_24 +0x1c
        sbyte cVar1;
        sbyte cVar2;
        int iVar3;
        int iVar4;

        W32(quadro.Endereco + 0x18, 0x80u);
        cVar2 = S8(param_1);
        W32(quadro.Endereco + 0x14, param_3);
        cVar1 = cVar2;
        while (cVar1 != 0)
        {
            iVar4 = (int)cVar2;
            param_1 = param_1 + 1;
            if (iVar4 == 0x20)
            {
                param_2 = param_2 + 6;
            }
            else
            {
                if (param_4 < 0)
                {
                    iVar3 = 0x190;
                }
                else
                {
                    iVar3 = param_4;
                    if (0x10 < param_4)
                    {
                        iVar3 = 0x10;
                    }
                    iVar3 = (0x7FFF - ((short)(U16(0x800802D0 + (uint)((iVar3 * 0x20) * 2))))) >> 5;
                }
                W32(quadro.Endereco + 0x10, param_2 + iVar3);
                W32(quadro.Endereco + 0x1C, (iVar3 * 3) + 0x40);
                if (iVar3 != 0x190)
                {
                    FUN_80012594(quadro.Endereco + 0x10, (iVar4 + -0x41) + ((int)((short)(U16(0x8009ACC8 + (uint)(S16(0x800AF4A8) * 2))))));
                }
                param_2 = (param_2 + (((int)(((uint)(U8(0x8008008F + (uint)iVar4))) << 0x18)) >> 0x18)) + (((int)(((uint)(U8(0x8008008F + (uint)iVar4))) << 0x18)) >> 0x1B);
            }
            cVar2 = S8(param_1);
            param_4 = param_4 + -3;
            cVar1 = S8(param_1);
        }
        return;
    }
}
