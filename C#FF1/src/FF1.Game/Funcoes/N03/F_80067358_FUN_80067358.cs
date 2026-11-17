// PS1 0x80067358  FUN_80067358
// Traduzido de: referencia/GAME/80067358_FUN_80067358.c
// Desenha a lista de ordem de desenho e incrementa o contador de 0x8008D4C4; se o indice
// front_guidance_idx (0x80093C14) estiver ativo, dispara a dica 0xD8 da tabela 0x80094678.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067358)]
    public static void FUN_80067358()
    {
        if (S32(0x80093C14u) != -1)
        {
            FUN_80061adc(U32(0x80094678u + (uint)(S32(0x80093C14u) * 4)), 0xD8u);
        }
        DrawOTag(U32(0x8008D4B4u));
        W32(0x8008D4C4u, U32(0x8008D4C4u) + 1);
        return;
    }
}
