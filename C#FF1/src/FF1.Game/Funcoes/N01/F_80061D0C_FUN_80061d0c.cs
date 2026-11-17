// PS1 0x80061D0C  FUN_80061d0c
// Traduzido de: referencia/GAME/80061D0C_FUN_80061d0c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80080140 (tabela de largura de dígitos), DAT_8009ad14 e DAT_800af4a8.
// Quadro(64) cobre o frame inteiro (addiu sp,sp,-64): local_30 em sp+0x10 (sw a1,0x10(sp)),
// local_2c em sp+0x14 e local_28 em sp+0x18; &local_30 é o primeiro argumento de FUN_80012390.
// FUN_80012390 no C# declarada com 2 parâmetros: o terceiro argumento (a2 = 0 no assembly)
// não é usado pela função portada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061D0C)]
    public static void FUN_80061d0c(uint param_1, int param_2, uint param_3)   // param_1: byte*
    {
        using var quadro = new Quadro(64);   // local_30 +0x10, local_2c +0x14, local_28 +0x18
        byte bVar1;
        byte bVar2;
        int iVar3;

W32(quadro.Endereco + 0x18, 0u);
        bVar2 = U8(param_1);
        W32(quadro.Endereco + 0x10, param_2);
        W32(quadro.Endereco + 0x14, param_3);
        bVar1 = bVar2;
        while (bVar1 != 0)
        {
            param_1 = param_1 + 1;
            if (((sbyte)bVar2) == 0x20)
            {
                W32(quadro.Endereco + 0x10, S32(quadro.Endereco + 0x10) + 6);
            }
            else
            {
                iVar3 = ((sbyte)bVar2) + -0x30;
                FUN_80012390(quadro.Endereco + 0x10, iVar3 + (S16(0x8009AD14 + (uint)(S16(0x800AF4A8) * 2))));
                W32(quadro.Endereco + 0x10, ((sbyte)(U8(0x80080140 + (uint)((iVar3 * 0xA) + (U8(param_1) & 0xF))))) + S32(quadro.Endereco + 0x10));
            }
            bVar2 = U8(param_1);
            bVar1 = U8(param_1);
        }
        return;
    }
}
