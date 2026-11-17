// PS1 0x80047600  FUN_80047600
// Traduzido de: referencia/GAME/80047600_FUN_80047600.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Acesso parcial do Ghidra (._2_2_) virou S16 nos endereços reais: 0x800B4342 (lh 8004768C),
// 0x800B434A (8004769C), 0x800B4436 (80047694) e 0x800B443E (800476A4).
// O C mostra FUN_800163f4() sem argumentos; o assembly deixa a0..a3 carregados com esses quatro
// S16 antes do "jal 0x800163f4" (800476C8), então eles são os argumentos.
// DAT_800b4434/DAT_800b443c só aparecem como base de ponteiro ((&DAT_800b4434)[idx] é o endereço
// 0x800B4436 + 2*idx, e o mesmo para 0x800B443E); no C# o acesso já está no endereço efetivo.
// conferir-ignora: 0x800B4434 0x800B443C
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80047600)]
    public static void FUN_80047600()
    {
        uint uVar1;
        uint uVar2;
        int a0;
        int a1;
        int a2;
        int a3;

        W32(0x80094840, 0u);
        uVar2 = (uint)(0 < S16(0x800B435A) ? 1 : 0);
        if (0 < S16(0x800B444E))
        {
            uVar2 = uVar2 + 2u;
        }
        uVar1 = uVar2 - 1u;
        if (uVar1 < 2u)
        {
            W32(0x80094004, U32(0x800B4340 + (uVar1 * 0x3Du) * 4));
            W32(0x80094008, U32(0x800B4348 + (uVar1 * 0x3Du) * 4));
        }
        else if (uVar2 == 3u)
        {
            // As quatro leituras ficam nas mesmas atribuições do C; os valores vão como a0..a3 para
            // FUN_800163f4, que o C mostra sem argumentos (asm 8004768C-800476A4 carrega a0..a3).
            W32(0x80094004, ((int)(a0 = S16(0x800B4342)) + (int)(a2 = S16(0x800B4436))) * 0x8000);
            W32(0x80094008, ((int)(a1 = S16(0x800B434A)) + (int)(a3 = S16(0x800B443E))) * 0x8000);
            W32(0x80094840, FUN_800163f4(a0, a1, a2, a3));
        }
        return;
    }
}
