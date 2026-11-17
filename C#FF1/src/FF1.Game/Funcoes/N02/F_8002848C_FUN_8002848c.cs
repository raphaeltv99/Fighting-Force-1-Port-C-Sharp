// PS1 0x8002848C  FUN_8002848c
// Traduzido de: referencia/GAME/8002848C_FUN_8002848c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C escreve "-0x6000000 - DAT_80094004 >> 0xe" (o >> teria precedencia), mas o assembly e
// "subu v0,0xfa000000,v1" seguido de "sra v0,v0,14": a subtracao vem antes do deslocamento.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002848C)]
    public static void FUN_8002848c()
    {
        using var quadro = new Quadro(24);   // moldura original (addiu sp,sp,-24)
        W16(0x8009419C, (ushort)(unchecked((int)(0xFA000000u - U32(0x80094004))) >> 0xE));
        FUN_800476e8();
        FUN_800474b8();
        return;
    }
}
