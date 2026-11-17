// PS1 0x80018E50  FUN_80018e50
// Traduzido de: referencia/GAME/80018E50_FUN_80018e50.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x80093D70, 0x80093CFC e as tabelas de ponteiros 0x80092424..0x8009253C,
// 0x80094458..0x8009446C, 0x80094600..0x80094620 e 0x80094678/0x800947E0.
// O C mostra "*(undefined **)" em cada destino, mas o MIPS e sempre um unico lw de
// PTR_DAT_80093CFC seguido de sw (alguns casos com dois ou tres sw do mesmo valor).
// Os dois primeiros lacos usam o indice em palavras (sll 2) sobre 0x80094678 (15 entradas)
// e 0x800947E0 (3 entradas). No fim PTR_DAT_80093CFC e alinhado para 4 bytes.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80018E50)]
    public static void FUN_80018e50()
    {
        FUN_80061448((int)(U32(0x80093D70) + 0xD0), U32(0x80093CFC));

        int iVar2 = 0;
        int iVar1 = 0;
        do
        {
            W32(0x80094678u + (uint)iVar1, U32(0x80093CFC));
            FUN_80018dcc();
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 4;
        } while (iVar2 < 0xF);

        W32(0x8009243C, U32(0x80093CFC));
        iVar2 = 0;
        FUN_80018dcc();
        W32(0x80092440, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092424, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092428, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009242C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092430, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092434, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092438, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092444, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092448, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009244C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092464, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092468, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009246C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092470, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092450, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092454, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092458, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009245C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092460, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092474, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092478, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009247C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092480, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092484, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092488, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009248C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092490, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092494, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092498, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009249C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924A0, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924A4, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924A8, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924AC, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924B0, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924B4, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924B8, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924BC, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924C0, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924C4, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924C8, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924CC, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924D0, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924D4, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924D8, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924DC, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924E0, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924E4, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924E8, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924EC, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924F0, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924F4, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924F8, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x800924FC, U32(0x80093CFC));
        FUN_80018dcc();

        iVar1 = 0;
        do
        {
            W32(0x800947E0u + (uint)iVar1, U32(0x80093CFC));
            FUN_80018dcc();
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 4;
        } while (iVar2 < 3);

        W32(0x80092500, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092504, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092508, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009250C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092510, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092514, U32(0x80093CFC));
        FUN_80018dcc();

        W32(0x80094600, U32(0x80093CFC));
        W32(0x80094610, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80094614, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80094618, U32(0x80093CFC));
        FUN_80018dcc();

        W32(0x80094604, U32(0x80093CFC));
        W32(0x80094618, U32(0x80093CFC));
        FUN_80018dcc();

        W32(0x80094608, U32(0x80093CFC));
        W32(0x80094620, U32(0x80093CFC));
        W32(0x80092528, U32(0x80093CFC));
        FUN_80018dcc();

        W32(0x80092518, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009251C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092520, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092524, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009252C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092530, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092534, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80092538, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009253C, U32(0x80093CFC));
        FUN_80018dcc();

        W32(0x80094458, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009445C, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80094460, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80094464, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x80094468, U32(0x80093CFC));
        FUN_80018dcc();
        W32(0x8009446C, U32(0x80093CFC));
        FUN_80018dcc();

        W32(0x80093CFC, (U32(0x80093CFC) + 3) & 0xFFFFFFFC);
        return;
    }
}
