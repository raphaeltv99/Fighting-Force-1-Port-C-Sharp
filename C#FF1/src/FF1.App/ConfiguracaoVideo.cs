#nullable enable
using Raylib_cs;

namespace FF1.App;

public enum ModoTela { Janela, TelaCheia, SemBorda }
public enum ProporcaoVideo { Original4Por3, Esticar }
public enum FiltroVideo { Nearest, Bilinear, Bicubico, Fxaa }
public enum PerfilGrafico { Fiel, Moderno, Personalizado }

public sealed class ConfiguracaoVideo
{
    public ModoTela Modo { get; set; } = ModoTela.Janela;
    public int Monitor { get; set; }
    public int Largura { get; set; } = 1280;
    public int Altura { get; set; } = 720;
    public int LimiteFps { get; set; } = 60;
    public bool VSync { get; set; } = true;
    public bool EscalaInteira { get; set; }
    public ProporcaoVideo Proporcao { get; set; } = ProporcaoVideo.Original4Por3;
    public FiltroVideo Filtro { get; set; } = FiltroVideo.Nearest;
    public int EscalaInterna { get; set; } = 1;
    /// <summary>T12.6: true = desenho ampliado na placa de vídeo (padrão); false = pela CPU.</summary>
    public bool RenderizadorModerno { get; set; } = true;
    public bool TexturasHd { get; set; }
    /// <summary>T12.1: vértices com fração do GTE no rasterizador ampliado (exige escala interna ≥ 2).</summary>
    public bool GeometriaPrecisa { get; set; }
    /// <summary>T12.2: UV e cor com correção de perspectiva no rasterizador ampliado (exige geometria precisa).</summary>
    public bool TexturasPerspectiva { get; set; }
    /// <summary>T12.7: widescreen 16:9 (Hor+): mais cena nas laterais, HUD em 4:3. Exige o renderizador GPU e liga
    /// a geometria precisa (usada para separar o 3D do HUD).</summary>
    public bool Widescreen { get; set; }
    /// <summary>T12.8: 60 quadros por segundo por interpolação (a lógica continua a 30/s). Exige o renderizador GPU e
    /// liga a geometria precisa (usada para reconhecer os triângulos 3D).</summary>
    public bool Interpolar60 { get; set; }
    public string PastaTexturasHd { get; set; } = string.Empty;
    /// <summary>Só para medição (--sem-limite-fps): não é salvo.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool SemLimiteParaMedicao { get; set; }

    public const int EscalaMaximaCpu = 4;
    public static int EscalaMaxima(bool placaDeVideo) => placaDeVideo ? FF1.Psx.Gpu.EscalaInternaMaxima : EscalaMaximaCpu;

    /// <summary>T15.2: aplica um conjunto de opções existentes. Não é um estado persistente separado:
    /// mudar qualquer opção depois pode tornar o conjunto personalizado.</summary>
    public void AplicarPerfil(PerfilGrafico perfil)
    {
        if (perfil == PerfilGrafico.Personalizado)
            throw new ArgumentException("PERSONALIZADO é o resultado de ajustes individuais, não um perfil aplicável.", nameof(perfil));

        Proporcao = ProporcaoVideo.Original4Por3;
        RenderizadorModerno = true;
        Interpolar60 = false; // T15.1: o quadro intermediário ainda pode gerar triângulos pretos.
        if (perfil == PerfilGrafico.Fiel)
        {
            Filtro = FiltroVideo.Nearest;
            EscalaInterna = 1;
            TexturasHd = false;
            GeometriaPrecisa = false;
            TexturasPerspectiva = false;
            Widescreen = false;
        }
        else
        {
            Filtro = FiltroVideo.Fxaa;
            EscalaInterna = 4;
            GeometriaPrecisa = true;
            TexturasPerspectiva = true;
            // Widescreen altera a projeção do GTE e, por consequência, os pacotes gravados na RAM.
            // Continua disponível como controle individual, mas não pertence ao perfil que deve ser
            // comparável ao FIEL quadro a quadro (regra 7 da Fase 15).
            Widescreen = false;
            // Texturas HD dependem de recursos externos; continuam sendo um controle independente.
        }
        Normalizar();
    }

    public PerfilGrafico PerfilAtual
    {
        get
        {
            if (Proporcao == ProporcaoVideo.Original4Por3 && Filtro == FiltroVideo.Nearest
                && EscalaInterna == 1 && RenderizadorModerno && !TexturasHd && !GeometriaPrecisa
                && !TexturasPerspectiva && !Widescreen && !Interpolar60)
                return PerfilGrafico.Fiel;
            if (Proporcao == ProporcaoVideo.Original4Por3 && Filtro == FiltroVideo.Fxaa
                && EscalaInterna == 4 && RenderizadorModerno && GeometriaPrecisa
                && TexturasPerspectiva && !Widescreen && !Interpolar60)
                return PerfilGrafico.Moderno;
            return PerfilGrafico.Personalizado;
        }
    }

    public void Normalizar()
    {
        if (!Enum.IsDefined(Modo)) Modo = ModoTela.Janela;
        if (!Enum.IsDefined(Proporcao)) Proporcao = ProporcaoVideo.Original4Por3;
        if (!Enum.IsDefined(Filtro)) Filtro = FiltroVideo.Nearest;
        Monitor = Math.Max(0, Monitor);
        Largura = Math.Clamp(Largura, 640, 7680);
        Altura = Math.Clamp(Altura, 480, 4320);
        LimiteFps = LimiteFps is 30 or 60 or 120 or 144 or 240 ? LimiteFps : 60;
        // T12.9: até 8x com a placa de vídeo; na CPU, 4x já fica abaixo de 60 quadros/s.
        EscalaInterna = Math.Clamp(EscalaInterna, 1, EscalaMaxima(RenderizadorModerno));
        if (TexturasPerspectiva || Widescreen || Interpolar60) GeometriaPrecisa = true;
        if (Widescreen || Interpolar60) RenderizadorModerno = true;
        if (GeometriaPrecisa && EscalaInterna == 1) EscalaInterna = 2;
        if (string.IsNullOrWhiteSpace(PastaTexturasHd))
        {
            string raiz = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(raiz)) raiz = AppContext.BaseDirectory;
            PastaTexturasHd = Path.Combine(raiz, "FightingForce1", "texturas-hd");
        }
        PastaTexturasHd = Path.GetFullPath(PastaTexturasHd);
    }
}

public static class ApresentacaoVideo
{
    /// <param name="largo">T12.7: imagem do widescreen (16:9) em vez de 4:3.</param>
    public static Rectangle CalcularDestino(int largura, int altura, ConfiguracaoVideo video, bool largo = false)
    {
        if (largura <= 0 || altura <= 0) return new Rectangle(0, 0, 0, 0);
        if (video.Proporcao == ProporcaoVideo.Esticar)
            return new Rectangle(0, 0, largura, altura);

        float pw = largo ? 16f : 4f, ph = largo ? 9f : 3f;
        float escala = Math.Min(largura / pw, altura / ph);
        if (video.EscalaInteira && !largo)
        {
            int inteira = Math.Max(1, Math.Min(largura / 320, altura / 240));
            escala = inteira * 80f;
        }
        float w = pw * escala;
        float h = ph * escala;
        return new Rectangle((largura - w) / 2f, (altura - h) / 2f, w, h);
    }
}
