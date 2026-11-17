// PS1 0x80051C98  FUN_80051c98
// Traduzido de: referencia/GAME/80051C98_FUN_80051c98.c
// Atualiza os pads (find_player_pads -> njpad em 0x800940B0; sem pad, FUN_8004f4f8(0x62) e sai).
// Combina o pad 0 (e o pad 1 quando ha 2 jogadores) e ajusta os shorts 0x80093D38/0x80093D3A:
// esquerda 0x80 (-1, minimo -0xA), direita 0x20 (+1, maximo 0xF), cima 0x10 (-1, minimo 0),
// baixo 0x40 (+1, maximo 0xF). Desenha por FUN_800575f8 e com 0x1000 troca PTR_FUN_800927ec.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80051C98)]
    public static void FUN_80051c98()
    {
        find_player_pads();
        W32(0x800940B0u, U32(Enderecos.njpad)); // C: DAT_800940b0 = njpad
        if (S32(0x800940B0u) == 0)
        {
            FUN_8004f4f8(0x62);
            return; // C: j 0x80051e00
        }
        FUN_80061adc(U32(0x8009250Cu), 0x14);
        uint uVar1 = FUN_80068114(0);
        if (S32(0x800940B0u) == 2)
        {
            uint uVar2 = FUN_80068114(1);
            uVar1 = uVar1 | uVar2;
        }
        if ((uVar1 & 0x80) != 0 && S16(0x80093D38u) >= -10) // C: -0xb < DAT_80093d38 (slti -10)
        {
            W16(0x80093D38u, S16(0x80093D38u) - 1);
        }
        if ((uVar1 & 0x20) != 0 && S16(0x80093D38u) < 0x10)
        {
            W16(0x80093D38u, S16(0x80093D38u) + 1);
        }
        if ((uVar1 & 0x10) != 0 && 0 < S16(0x80093D3Au))
        {
            W16(0x80093D3Au, S16(0x80093D3Au) - 1);
        }
        if ((uVar1 & 0x40) != 0 && S16(0x80093D3Au) < 0x10)
        {
            W16(0x80093D3Au, S16(0x80093D3Au) + 1);
        }
        FUN_800575f8();
        if ((uVar1 & 0x1000) != 0)
        {
            FUN_8004f490();
            W32(0x800927ECu, 0x80050D98u); // C: PTR_FUN_800927ec = FUN_80050d98
        }
        FUN_80061adc(U32(0x800946ACu), 0xD6);
    }
}
