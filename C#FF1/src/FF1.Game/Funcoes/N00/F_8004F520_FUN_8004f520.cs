// PS1 0x8004F520  FUN_8004f520
// Traduzido de: referencia/GAME/8004F520_FUN_8004f520.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004F520)]
    public static void FUN_8004f520()
    {
        int iVar1;
        int iVar2;

        // 0x800802D0 fora do cabeçalho: o assembly usa `andi 0x7ff; sll 1; lhu 0x2d0(at)` —
        // elemento de 2 bytes (mesma tabela de FUN_80049b78), leitura U16 com escala 2.
        if (S16(0x800927E8) < 0x200)
        {
            iVar2 = ((int)(((uint)((ushort)(U16(0x800802D0 + (uint)(((int)S16(0x800927E8)) & 0x7FF) * 2)))) << 0x10)) >> 0x10;
            iVar1 = ((int)(((uint)((ushort)(U16(0x800802D0 + (uint)(((int)S16(0x800927E8)) & 0x7FF) * 2)))) << 0x10)) >> 0x13;
            W16(0x800927E8, S16(0x800927E8) + 0x20);
            W32(0x800927D0, S32(0x800927B8) + (iVar1 * (S32(0x800927C4) >> 0xC)));
            W16(0x800927E4, U16(0x800927DC) + ((short)((iVar2 * S16(0x800927E0)) >> 0xF)));
            W16(0x800927E6, U16(0x800927DE) + ((short)((iVar2 * S16(0x800927E2)) >> 0xF)));
            W32(0x800927D4, S32(0x800927BC) + (iVar1 * (S32(0x800927C8) >> 0xC)));
            W32(0x800927D8, S32(0x800927C0) + (iVar1 * (S32(0x800927CC) >> 0xC)));
        }
        W16(0x8008D490, S16(0x8008D490) + ((short)((((int)S16(0x800927E4)) - ((int)S16(0x8008D490))) >> 4)));
        W16(0x8008D492, S16(0x8008D492) + ((short)((((int)S16(0x800927E6)) - ((int)S16(0x8008D492))) >> 4)));
        W32(0x8008D4A4, S32(0x8008D4A4) + ((S32(0x800927D0) - S32(0x8008D4A4)) >> 4));
        W32(0x8008D4A8, S32(0x8008D4A8) + ((S32(0x800927D4) - S32(0x8008D4A8)) >> 4));
        W32(0x8008D4AC, S32(0x8008D4AC) + ((S32(0x800927D8) - S32(0x8008D4AC)) >> 4));
        return;
    }
}
