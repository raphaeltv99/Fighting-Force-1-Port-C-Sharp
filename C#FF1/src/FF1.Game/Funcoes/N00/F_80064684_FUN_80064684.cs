// PS1 0x80064684  FUN_80064684
// Traduzido de: referencia/GAME/80064684_FUN_80064684.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80064684)]
    public static void FUN_80064684()
    {
        W32(0x8008D4B8, 0xE7140u);
        if ((S32(0x8008D4C4) & 1) != 0)
        {
            W32(0x8008D4B8, 0xE5140u);
        }
        W32(0x8008D4B4, 0xE5140u);
        if ((S32(0x8008D4C4) & 1) != 0)
        {
            W32(0x8008D4B4, 0xE7140u);
        }
        // Camada de PC (T12.7): com o widescreen, os buffers de pacotes vão para a RAM extra (CamadaPc), para
        // que os polígonos a mais nunca transbordem sobre os dados da fase. Desligado, é o original.
        W32(0x8008D4B0, CamadaPc.BuffersPacotesNaRamExtra ? CamadaPc.BufferPacotesA : 0xE9140u);
        if ((S32(0x8008D4C4) & 1) != 0)
        {
            W32(0x8008D4B0, CamadaPc.BuffersPacotesNaRamExtra ? CamadaPc.BufferPacotesB : 0xFF8A0u);
        }
        return;
    }
}
