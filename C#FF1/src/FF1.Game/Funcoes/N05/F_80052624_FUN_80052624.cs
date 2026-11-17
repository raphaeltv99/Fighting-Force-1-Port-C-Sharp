// PS1 0x80052624  FUN_80052624
// Traduzido de: referencia/GAME/80052624_FUN_80052624.c
// Terceira tela de titulo: desenha por FUN_8006a968 e, para cada pad (< 0x800940B0), le
// FUN_8005f5ac(pad_ids[i] em 0x80094288), guarda a borda (atual ^ anterior) & atual em 0x80092798 e o
// atual em 0x80092790/0x800927A0; se a borda tiver 0x1000, troca PTR_FUN_800927ec por FUN_80050d98
// (0x80050D98), chama FUN_8004f490 e sai.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052624)]
    public static void FUN_80052624()
    {
        FUN_8006a968();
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
                i++;
                if ((pressionado & 0x1000u) != 0)
                {
                    W32(0x800927ECu, 0x80050D98u); // C: PTR_FUN_800927ec = FUN_80050d98
                    FUN_8004f490();
                    return;
                }
            } while (i < S32(0x800940B0u));
        }
    }
}
