// PS1 0x80051E50  FUN_80051e50
// Traduzido de: referencia/GAME/80051E50_FUN_80051e50.c
// Tela de titulo (paleta animada): monta 4 colunas de gradiente em 0x8007F828..0x8007F833 a partir da
// tabela de seno 0x800802D0 (fase 0x80092900 + 0/0x200/0x400/0x600, mascara 0x7FF, >> 0xB) e avanca a
// fase em 0x20. Desenha 0x80094848 com FUN_80061b7c (y 0x4E) e 0x80092904 com FUN_80062c0c (y 0x6C).
// Depois, para cada pad (< 0x800940B0), le FUN_8005f5ac(pad_ids[i] em 0x80094288), calcula a borda
// (atual ^ anterior) & atual em 0x80092798, guarda o atual em 0x80092790/0x800927A0 e, com 0x4000,
// FUN_8004f490 e troca PTR_FUN_800927ec por PTR_FUN_800927f0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80051E50)]
    public static void FUN_80051e50()
    {
        uint fase = U32(0x80092900u); // C: DAT_80092900
        int c0 = S16(0x800802D0u + fase * 2u) >> 0xB;
        int c1 = S16(0x800802D0u + ((fase + 0x200u) & 0x7FFu) * 2u) >> 0xB;
        int c2 = S16(0x800802D0u + ((fase + 0x400u) & 0x7FFu) * 2u) >> 0xB;
        uint uVar1 = fase + 0x600u;
        W32(0x80092900u, (fase + 0x20u) & 0x7FFu);
        int c3 = S16(0x800802D0u + (uVar1 & 0x7FFu) * 2u) >> 0xB;
        W8(0x8007F82Au, unchecked((byte)c0)); // C: DAT_8007f82a = (char)c0
        W8(0x8007F829u, unchecked((byte)c0));
        W8(0x8007F828u, unchecked((byte)c0)); // C: s2 = 0x8007F828
        W8(0x8007F82Du, unchecked((byte)c1));
        W8(0x8007F82Cu, unchecked((byte)c1));
        W8(0x8007F82Bu, unchecked((byte)c1));
        W8(0x8007F833u, unchecked((byte)c2));
        W8(0x8007F832u, unchecked((byte)c2));
        W8(0x8007F831u, unchecked((byte)c2));
        W8(0x8007F830u, unchecked((byte)c3));
        W8(0x8007F82Fu, unchecked((byte)c3));
        W8(0x8007F82Eu, unchecked((byte)c3));

        int iVar2 = FUN_8005efb8(0x80094848u);
        FUN_80061b7c(0x80094848u, 0xA0 - (iVar2 >> 1), 0x4E);
        iVar2 = FUN_8005efb8(0x80092904u);
        FUN_80062c0c(0x80092904u, 0xA0 - (iVar2 >> 1), 0x6C, 0x8007F828u);

        int i = 0;
        if (0 < S32(0x800940B0u))
        {
            do
            {
                uint uVar4 = unchecked((uint)FUN_8005f5ac(S32(0x80094288u + unchecked((uint)i) * 4u)));
                uint anterior = U32(0x80092790u + unchecked((uint)i) * 4u);
                uint pressionado = unchecked((anterior ^ uVar4) & uVar4);
                W32(0x80092798u + unchecked((uint)i) * 4u, pressionado);
                W32(0x80092790u + unchecked((uint)i) * 4u, uVar4);
                W32(0x800927A0u, uVar4);
                if ((pressionado & 0x4000u) != 0)
                {
                    FUN_8004f490();
                    W32(0x800927ECu, U32(0x800927F0u)); // C: PTR_FUN_800927ec = PTR_FUN_800927f0
                }
                i++;
            } while (i < S32(0x800940B0u));
        }
    }
}
