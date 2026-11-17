// PS1 0x80061C68  FUN_80061c68
// Traduzido de: referencia/GAME/80061C68_FUN_80061c68.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_8009acc8 e DAT_800af4b4.
// Quadro(40) cobre o frame inteiro (addiu sp,sp,-40): local_18 em sp+0x10, local_14 em
// sp+0x14 e local_10 em sp+0x18 (sw a0/a1 e 0x10(sp)/0x14/0x18); &local_18 é o primeiro
// argumento de FUN_80012390 (addiu a0,sp,16).
// FUN_80012390 no C# declarada com 2 parâmetros: o terceiro argumento (a2 = 0 no assembly,
// addu a2,zero em 80061CA4) não é usado pela função portada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061C68)]
    public static void FUN_80061c68(uint param_1, uint param_2)
    {
        using var quadro = new Quadro(40);   // local_18 +0x10, local_14 +0x14, local_10 +0x18

W32(quadro.Endereco + 0x18, 0x10u);
        W32(quadro.Endereco + 0x10, param_1);
        W32(quadro.Endereco + 0x14, param_2);
        FUN_80012390(quadro.Endereco + 0x10, (int)((short)(U16(0x8009ACC8 + (uint)(S16(0x800AF4B4) * 2)))));
        return;
    }
}
