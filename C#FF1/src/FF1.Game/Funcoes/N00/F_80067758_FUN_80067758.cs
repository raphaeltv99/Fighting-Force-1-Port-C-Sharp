// PS1 0x80067758  FUN_80067758
// Traduzido de: referencia/GAME/80067758_FUN_80067758.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067758)]
    public static void FUN_80067758()
    {
        using var quadro = new Quadro(8);   // locais com endereço: auStack_10 +0x0

        if (S32(0x80093BB4) == 0)
        {
            CdSync(0, quadro.Endereco);
            CdControl((byte)9, 0u, 0u);
            W32(0x80093BB4, 1u);
        }
        return;
    }
}
