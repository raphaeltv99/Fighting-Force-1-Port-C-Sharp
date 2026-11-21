// T12.7 — Ajustes da camada de PC que tocam o jogo (só com a opção WIDESCREEN 16:9 ligada).
//
// Widescreen "Hor+": o X projetado pelo GTE (RTPT) é comprimido em 3/4 em torno do centro, então a cena 3D
// mostra 33% a mais nas laterais dentro dos mesmos 320 pixels; a imagem é apresentada em 16:9. O próprio teste
// de descarte do jogo ("algum vértice com 0 <= x < 320", FUN_8001060c e afins) passa a aceitar a faixa larga.
//
// Com mais polígonos, o buffer de pacotes do jogo (2 × 0x16760 bytes em 0x800E9140/0x800FF8A0, FUN_80064684)
// chegaria a 92% no quadro mais carregado medido (81% em 4:3), e o segundo buffer termina onde ficam os dados
// da fase (0x80116000). Para não depender de folga nenhuma, com o widescreen os dois buffers vão para uma RAM
// extra do PC (Mem.RamExtra, 0x80200000-0x8027FFFF, como os kits de desenvolvimento de 8 MB), com 256 KB cada.
namespace FF1.Runtime;

public static class CamadaPc
{
    /// <summary>Projeção horizontal comprimida em 3/4 (RTPT) e saída em 16:9.</summary>
    public static bool Widescreen { get; set; }

    /// <summary>Os buffers de pacotes ficam na RAM extra (exige <see cref="Mem.RamExtraAtiva"/>).</summary>
    public static bool BuffersPacotesNaRamExtra { get; set; }

    public const uint BufferPacotesA = 0x200000;
    public const uint BufferPacotesB = 0x240000;
    public const int TamanhoBufferPacotes = 0x40000;

    /// <summary>Fator aplicado ao X projetado (relativo ao centro OFX) com o widescreen.</summary>
    public const double FatorWidescreen = 0.75;

    /// <summary>T12.8: a placa desenha um quadro intermediário entre dois quadros de lógica (só apresentação).</summary>
    public static bool Interpolar60 { get; set; }

    public static void Desligar()
    {
        Widescreen = false;
        Interpolar60 = false;
        BuffersPacotesNaRamExtra = false;
        Mem.RamExtraAtiva = false;
    }
}
