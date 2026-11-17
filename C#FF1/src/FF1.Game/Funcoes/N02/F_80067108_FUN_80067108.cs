// PS1 0x80067108  FUN_80067108
// Traduzido de: referencia/GAME/80067108_FUN_80067108.c
// Copia duas CLUTs de 0x80 linhas (rect 0x80093B9C, y=0 e y=0x80) dos dados de FUN_800611f8()
// (a0 vivo: o delay slot do primeiro jal so salva a1) e usa o byte em +0x20 e o lb em +0x801F
// (os dois com andi 0xff) como indices na segunda imagem para tirar as cores 0x8008D4C8/0x8008D4CC
// (lh + andi 0x7fff). Depois copia 0x200 bytes dela (0x80 palavras) para 0x800B4AB8.
// O C repete os dois ramos da copia (alinhado/nao alinhado); no MIPS e um laco so com lw/sw
// quando (origem | destino) & 3 == 0 e lwl/lwr/swl/swr caso contrario.
// Globais: 0x8008D4C8, 0x8008D4CC, 0x80093B9C, 0x80093B9E e 0x800B4AB8..0x800B4AD4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067108)]
    public static void FUN_80067108(uint param_1, uint param_2)
    {
        int iVar3;
        uint uVar5;
        uint uVar6;
        uint uVar7;
        uint puVar4;
        uint puVar8;
        uint puVar9;

        iVar3 = FUN_800611f8(Cpu.R[Cpu.A0]);
        byte bVar1 = U8((uint)(iVar3 + 0x20));
        byte bVar2 = U8((uint)(iVar3 + 0x801F));
        W16(0x80093B9E, (ushort)0);
        LoadImage(0x80093B9Cu, (uint)(iVar3 + 0x20));
        DrawSync(0);
        W16(0x80093B9E, (ushort)0x80);
        LoadImage(0x80093B9Cu, (uint)(iVar3 + 0x8040));
        DrawSync(0);
        puVar4 = (uint)FUN_800611f8(param_2);
        W32(0x8008D4C8, (uint)((int)S16(puVar4 + (uint)(bVar1 * 2)) & 0x7FFF));
        W32(0x8008D4CC, (uint)((int)S16(puVar4 + (uint)(bVar2 * 2)) & 0x7FFF));
        puVar8 = 0x800B4AB8u;
        puVar9 = puVar4 + 0x80 * 4;
        if ((puVar4 & 3) == 0)
        {
            do
            {
                uVar5 = U32(puVar4 + 4);
                uVar6 = U32(puVar4 + 8);
                uVar7 = U32(puVar4 + 0xC);
                W32(puVar8, U32(puVar4));
                W32(puVar8 + 4, uVar5);
                W32(puVar8 + 8, uVar6);
                W32(puVar8 + 0xC, uVar7);
                puVar4 = puVar4 + 0x10;
                puVar8 = puVar8 + 0x10;
            } while (puVar4 != puVar9);
        }
        else
        {
            do
            {
                uVar5 = U32(puVar4 + 4);
                uVar6 = U32(puVar4 + 8);
                uVar7 = U32(puVar4 + 0xC);
                W32(puVar8, U32(puVar4));
                W32(puVar8 + 4, uVar5);
                W32(puVar8 + 8, uVar6);
                W32(puVar8 + 0xC, uVar7);
                puVar4 = puVar4 + 0x10;
                puVar8 = puVar8 + 0x10;
            } while (puVar4 != puVar9);
        }
        return;
    }
}
