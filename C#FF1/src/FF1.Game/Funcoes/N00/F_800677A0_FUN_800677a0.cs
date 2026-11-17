// PS1 0x800677A0  FUN_800677a0
// Traduzido de: referencia/GAME/800677A0_FUN_800677a0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800677A0)]
    public static void FUN_800677a0()
    {
        using var quadro = new Quadro(24);   // locais com endereço: auStack_20 [8] +0x0, local_18 [16] (0x10 bytes) +0x8
        bool ok;

        if (S32(0x80093BB4) != 0)
        {
            CdSync(0, quadro.Endereco + 0x8);
            CdControl((byte)3, 0u, 0u);
            // CdControlB devolve bool no porte; o C testa "== 0" para repetir.
            do
            {
                do
                {
                    ok = CdControlB((byte)1, quadro.Endereco, quadro.Endereco + 0x8);
                } while (!ok);
            } while ((((uint)((int)S8(quadro.Endereco + 0x8)) & 0x80u) == 0u) || (((uint)((int)S8(quadro.Endereco + 0x8)) & 0x40u) != 0u));
            W32(0x80093BB4, 0u);
        }
        return;
    }
}
