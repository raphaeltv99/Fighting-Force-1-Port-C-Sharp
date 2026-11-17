// PS1 0x80061B7C  FUN_80061b7c
// Traduzido de: referencia/GAME/80061B7C_FUN_80061b7c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_800800d0 (largura por caractere), DAT_8009acc8 e DAT_800af4a8.
// Quadro(56) cobre o frame inteiro (addiu sp,sp,-56): local_28 em sp+0x10 (sw a1,0x10(sp)),
// local_24 em sp+0x14 e local_20 em sp+0x18; &local_28 (sp+0x10) é o primeiro argumento de
// FUN_80012390.
// FUN_80012390 no C# declarada com 2 parâmetros: o terceiro argumento (a2 = 0 no
// assembly) não é usado pela função portada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061B7C)]
    public static int FUN_80061b7c(uint param_1, int param_2, uint param_3)   // param_1: char*
    {
        using var quadro = new Quadro(56);   // local_28 +0x10, local_24 +0x14, local_20 +0x18
        sbyte cVar1;
        sbyte cVar2;
        int iVar3;

W32(quadro.Endereco + 0x18, 0u);
        cVar2 = S8(param_1);
        W32(quadro.Endereco + 0x10, param_2);
        W32(quadro.Endereco + 0x14, param_3);
        cVar1 = cVar2;
        while (cVar1 != 0)
        {
            param_1 = param_1 + 1;
            if (cVar2 == 0x20)
            {
                W32(quadro.Endereco + 0x10, S32(quadro.Endereco + 0x10) + 6);
            }
            else
            {
                iVar3 = FUN_80018670((int)cVar2);
                FUN_80012390(quadro.Endereco + 0x10, iVar3 + ((short)(U16(0x8009ACC8 + (uint)(S16(0x800AF4A8) * 2)))));
                W32(quadro.Endereco + 0x10, ((sbyte)(U8(0x800800D0 + (uint)iVar3))) + S32(quadro.Endereco + 0x10));
            }
            cVar2 = S8(param_1);
            cVar1 = S8(param_1);
        }
        return S32(quadro.Endereco + 0x10) + 0xA;
    }
}
