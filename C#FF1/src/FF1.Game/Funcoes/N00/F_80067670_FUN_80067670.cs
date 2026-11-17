// PS1 0x80067670  FUN_80067670
// Traduzido de: referencia/GAME/80067670_FUN_80067670.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067670)]
    public static void FUN_80067670(int param_1, int param_2)
    {
        using var quadro = new Quadro(24);   // locais com endereço: local_28 [8] +0x0, local_20 [16] (0x10 bytes) +0x8
        bool ok;

        // Assembly: sll de param_2 por 2 (0x800676A0) e base 0x80094948 (lui 0x8009 + 18760).
        W8(quadro.Endereco, (byte)7);
        CdControlB((byte)0xE, quadro.Endereco, 0u);
        CdControlB((byte)3, 0x80094948 + (uint)(param_2 * 4), 0u);
        W32(0x80093BB4, 0u);
        W32(Enderecos.current_track, param_2);
        W32(0x80093BB0, param_1);
        if (param_1 == 0)
        {
            // CdControlB devolve bool no porte; o C testa "== 0" para repetir.
            do
            {
                do
                {
                    ok = CdControlB((byte)1, quadro.Endereco, quadro.Endereco + 0x8);
                } while (!ok);
            } while ((((uint)((int)S8(quadro.Endereco + 0x8)) & 0x80u) == 0u) || (((uint)((int)S8(quadro.Endereco + 0x8)) & 0x40u) != 0u));
        }
        return;
    }
}
