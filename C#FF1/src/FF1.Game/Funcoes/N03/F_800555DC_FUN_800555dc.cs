// PS1 0x800555DC  FUN_800555dc
// Traduzido de: referencia/GAME/800555DC_FUN_800555dc.c
// Toca 0xA0 e libera as armas presas nos bytes 0x4396/0x4395 (indice em g_weapons, 0x24 bytes por
// item): marca a entrada como ativa, zera a posicao, orienta pela tabela de angulo 0x800B4350 e
// grava a posicao devolvida por FUN_8001b9f4 (3 = mao direita em sp+0x10, 2 = esquerda em sp+0x20).
// As tabelas 0x8009A3E0/0x8009A3D8 sao indexadas em shorts (iVar2 * 0x12 * 2 = iVar2 * 0x24 bytes).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800555DC)]
    public static void FUN_800555dc(int param_1)
    {
        using var quadro = new Quadro(72);   // locais com endereco: buffer A em +0x10, buffer B em +0x20
        uint iVar1 = (uint)(param_1 * 0xF4);
        int iVar2;
        uint iVar3;
        if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                         (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)),
                         0xA0);
            iVar2 = S8(0x800B4394u + iVar1 + 2);
            if (iVar2 != -1)
            {
                iVar3 = (uint)(iVar2 * 0x24);
                W8(0x800B4394u + iVar1 + 2, 0xFF);
                W16(0x8009A3E0u + (uint)(iVar2 * 0x12 * 2), 0x80);
                W16(0x8009A3E8u + iVar3, 0x40);
                W16(0x8009A3E2u + iVar3, 0x1980);
                W16(0x8009A3D8u + (uint)(iVar2 * 0x12 * 2),
                    (ushort)(U16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) << 5));
                FUN_8001b9f4(param_1, 3, quadro.Endereco + 0x10);
                W32(0x8009A3CCu + (uint)(iVar2 * 9 * 4), U32(quadro.Endereco + 0x10));
                W32(0x8009A3D0u + (uint)(iVar2 * 9 * 4), U32(quadro.Endereco + 0x14));
                W16(0x8009A3E4u + iVar3, (ushort)param_1);
                W32(0x8009A3D4u + (uint)(iVar2 * 9 * 4), U32(quadro.Endereco + 0x18));
            }
            if (S8(0x800B4394u + iVar1 + 1) != -1)
            {
                iVar2 = S8(0x800B4394u + iVar1 + 2);
                W8(0x800B4394u + iVar1 + 1, 0xFF);
                iVar3 = (uint)(iVar2 * 0x24);
                W16(0x8009A3E0u + (uint)(iVar2 * 0x12 * 2), 0x80);
                W16(0x8009A3E8u + iVar3, 0x40);
                W16(0x8009A3E2u + iVar3, 0x1980);
                W16(0x8009A3D8u + (uint)(iVar2 * 0x12 * 2),
                    (ushort)(U16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) << 5));
                FUN_8001b9f4(param_1, 2, quadro.Endereco + 0x20);
                W32(0x8009A3CCu + (uint)(iVar2 * 9 * 4), U32(quadro.Endereco + 0x20));
                W32(0x8009A3D0u + (uint)(iVar2 * 9 * 4), U32(quadro.Endereco + 0x24));
                W16(0x8009A3E4u + iVar3, (ushort)param_1);
                W32(0x8009A3D4u + (uint)(iVar2 * 9 * 4), U32(quadro.Endereco + 0x28));
            }
        }
        return;
    }
}
