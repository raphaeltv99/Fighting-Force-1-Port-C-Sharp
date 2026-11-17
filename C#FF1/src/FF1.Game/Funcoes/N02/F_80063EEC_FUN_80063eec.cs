// PS1 0x80063EEC  FUN_80063eec
// Traduzido de: referencia/GAME/80063EEC_FUN_80063eec.c
// Fundo rotacionado do nivel: duas imagens (0x8008D4A4 / 0x8008D4AC) desenhadas como 4 quadrantes
// com deslocamento de camera (0x7FF0000 - posicao). Com S16(0x8008D492) < 0x2000 os dois valores
// recebem o deslocamento das tabelas 0x80093A90/0x80093AD0 indexadas por
// ((S16(0x8008D490) + 0x800) >> 12) & 0xF (lh + addiu + sra + andi, por isso S16).
// O deslocamento entra como * 0x800000 (sll 23) e o brilho como >> 1 (sra, os dois com sinal).
// Mascara dos valores: 0xFFFFFF (lui 0xff; ori 0xffff); o canal alto vem de ~valor >> 24.
// Segunda etapa: g_level != -1 desenha o texto da fase via FUN_800128f4, com a caixa local em
// sp+0x10 (Quadro 0x48): {short x, short pad, int 0x7fff, int 0x15} e x somado de 0x100 entre as
// duas chamadas; 0x800AF4B2 e lh (com sinal).
// Globais: 0x8008D490, 0x8008D492, 0x8008D4A4, 0x8008D4A8, 0x8008D4AC, 0x8008D4D0, 0x80093A90,
// 0x80093AD0, 0x80093D58 (g_level) e 0x800AF4B2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80063EEC)]
    public static void FUN_80063eec()
    {
        int iVar1;
        uint uVar2;
        int iVar3;
        int iVar4;
        uint uVar5;

        using var quadro = new Quadro(0x48);
        uint p = quadro.Endereco + 0x10;

        uVar2 = U32(0x8008D4A4) & 0xFFFFFFu;
        uVar5 = U32(0x8008D4AC) & 0xFFFFFFu;
        iVar4 = (int)(~U32(0x8008D4A4)) >> 0x18;
        iVar3 = (int)(~U32(0x8008D4AC)) >> 0x18;
        if (S16(0x8008D492) < 0x2000)
        {
            iVar1 = (int)(((uint)(S16(0x8008D490) + 0x800) >> 0xC) & 0xFu) * 4;
            uVar2 = uVar2 + (uint)(S32(0x80093A90u + (uint)iVar1) * 0x800000);
            uVar5 = uVar5 + (uint)(S32(0x80093AD0u + (uint)iVar1) * 0x800000);
            iVar4 = iVar4 + (S32(0x80093A90u + (uint)iVar1) >> 1);
            iVar3 = iVar3 + (S32(0x80093AD0u + (uint)iVar1) >> 1);
        }
        FUN_80011c60();
        FUN_80010040();
        FUN_800100c4((int)(0x7FF0000u - uVar2), -S32(0x8008D4A8), (int)(0x7FF0000u - uVar5));
        FUN_8001100c(0u, iVar4, iVar3);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4((-0x7FF0000 - (int)uVar2), -S32(0x8008D4A8), (int)(0x7FF0000u - uVar5));
        FUN_8001100c(0u, iVar4 + 0x10, iVar3);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4((int)(0x7FF0000u - uVar2), -S32(0x8008D4A8), (-0x7FF0000 - (int)uVar5));
        FUN_8001100c(0u, iVar4, iVar3 + 0x10);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4((-0x7FF0000 - (int)uVar2), -S32(0x8008D4A8), (-0x7FF0000 - (int)uVar5));
        FUN_8001100c(0u, iVar4 + 0x10, iVar3 + 0x10);
        FUN_80010028();
        if (S32(Enderecos.g_level) != -1)
        {
            FUN_80064150();
            W32(p, 0u);
            W32(p + 4, U32(0x8008D4D0));
            W32(p + 8, 0x7FFFu);
            W32(p + 0xC, 0x15u);
            FUN_800128f4(p, S16(0x800AF4B2) + 0x100);
            W32(p, U32(p) + 0x100u);
            FUN_800128f4(p, S16(0x800AF4B2) + 0x101);
        }
        return;
    }
}
