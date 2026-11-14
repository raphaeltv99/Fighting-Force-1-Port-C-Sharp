using FF1.Psx.Cd;
using HardwareSpu = FF1.Psx.Hardware.Spu;

namespace FF1.Psx;

public static class Audio
{
    private const int QuadrosPorVBlank = 735;

    public static void ProduzirQuadro()
    {
        var cd = new short[QuadrosPorVBlank * 2];
        var saida = new short[QuadrosPorVBlank * 2];
        MusicaCd.LerAmostras(cd, QuadrosPorVBlank);

        for (int quadro = 0; quadro < QuadrosPorVBlank; quadro++)
        {
            int esquerdo = 0;
            int direito = 0;
            for (int numero = 0; numero < HardwareSpu.Vozes.Length; numero++)
            {
                FF1.Psx.Spu.Voz voz = HardwareSpu.Vozes[numero];
                int amostra = voz.ProximaAmostra() * voz.NivelAdsr >> 15;
                esquerdo += amostra * HardwareSpu.VolumeVozEsquerdo(numero) >> 15;
                direito += amostra * HardwareSpu.VolumeVozDireito(numero) >> 15;
            }

            esquerdo += (int)cd[quadro * 2] * HardwareSpu.VolumeCdEsquerdo >> 15;
            direito += (int)cd[quadro * 2 + 1] * HardwareSpu.VolumeCdDireito >> 15;
            esquerdo = esquerdo * HardwareSpu.VolumePrincipalEsquerdo >> 15;
            direito = direito * HardwareSpu.VolumePrincipalDireito >> 15;
            saida[quadro * 2] = (short)Math.Clamp(esquerdo, short.MinValue, short.MaxValue);
            saida[quadro * 2 + 1] = (short)Math.Clamp(direito, short.MinValue, short.MaxValue);
        }

        Plataforma.Janela.EnviarAudio(saida, QuadrosPorVBlank);
    }
}
