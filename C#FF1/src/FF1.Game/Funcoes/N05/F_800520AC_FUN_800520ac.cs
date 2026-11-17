// PS1 0x800520AC  FUN_800520ac
// Traduzido de: referencia/GAME/800520AC_FUN_800520ac.c
// Segunda tela de titulo: mesmo gradiente de 0x80051E50, mas na faixa 0x8007F834..0x8007F83F com fase
// 0x80092908. Desenha 0x80094848 (y 0x4E) e os dois textos 0x800924DC (x 0x78, cor 0x8007F834 se
// 0x800927FC == 0, senao 0x8009290C) e 0x800924D8 (x 200, cor 0x8007F834 se 0x800927FC == 1, senao
// 0x8009290C). No laco por pad: 0x4000 troca PTR_FUN_800927ec por PTR_FUN_800927f8 (se 0x800927FC == 0)
// ou PTR_FUN_800927f4; 0x80 zera 0x800927FC; 0x20 liga 0x800927FC.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800520AC)]
    public static void FUN_800520ac()
    {
        uint fase = U32(0x80092908u); // C: DAT_80092908
        int c0 = S16(0x800802D0u + fase * 2u) >> 0xB;
        int c1 = S16(0x800802D0u + ((fase + 0x200u) & 0x7FFu) * 2u) >> 0xB;
        int c2 = S16(0x800802D0u + ((fase + 0x400u) & 0x7FFu) * 2u) >> 0xB;
        uint uVar1 = fase + 0x600u;
        W32(0x80092908u, (fase + 0x20u) & 0x7FFu);
        int c3 = S16(0x800802D0u + (uVar1 & 0x7FFu) * 2u) >> 0xB;
        W8(0x8007F834u, unchecked((byte)c0)); // C: DAT_8007f834 = (char)c0
        W8(0x8007F837u, unchecked((byte)c1));
        W8(0x8007F83Du, unchecked((byte)c2));
        W8(0x8007F83Au, unchecked((byte)c3));
        W8(0x8007F835u, unchecked((byte)c0));
        W8(0x8007F836u, unchecked((byte)c0));
        W8(0x8007F838u, unchecked((byte)c1));
        W8(0x8007F839u, unchecked((byte)c1));
        W8(0x8007F83Bu, unchecked((byte)c3));
        W8(0x8007F83Cu, unchecked((byte)c3));
        W8(0x8007F83Eu, unchecked((byte)c2));
        W8(0x8007F83Fu, unchecked((byte)c2));

        int iVar2 = FUN_8005efb8(0x80094848u);
        FUN_80061b7c(0x80094848u, 0xA0 - (iVar2 >> 1), 0x4E);
        iVar2 = FUN_8005efb8(U32(0x800924DCu));
        uint cor = S8(0x800927FCu) != 0 ? 0x8009290Cu : 0x8007F834u; // C: puVar4
        FUN_80062c0c(U32(0x800924DCu), 0x78 - (iVar2 >> 1), 0x6C, cor);
        iVar2 = FUN_8005efb8(U32(0x800924D8u));
        cor = S8(0x800927FCu) == 1 ? 0x8007F834u : 0x8009290Cu;
        FUN_80062c0c(U32(0x800924D8u), 200 - (iVar2 >> 1), 0x6C, cor);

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
                    // C: PTR_FUN_800927ec = PTR_FUN_800927f8 (FC == 0) ou PTR_FUN_800927f4
                    W32(0x800927ECu, S8(0x800927FCu) == 0 ? U32(0x800927F8u) : U32(0x800927F4u));
                }
                if ((pressionado & 0x80u) != 0 && S8(0x800927FCu) != 0)
                {
                    W8(0x800927FCu, 0);
                }
                if ((pressionado & 0x20u) != 0 && S8(0x800927FCu) != 1)
                {
                    W8(0x800927FCu, 1);
                }
                i++;
            } while (i < S32(0x800940B0u));
        }
    }
}
