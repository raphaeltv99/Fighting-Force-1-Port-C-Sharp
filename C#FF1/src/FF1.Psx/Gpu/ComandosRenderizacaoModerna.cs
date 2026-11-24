namespace FF1.Psx;

/// <summary>Vértice já transformado pela GPU do PS1, preservado para o compositor moderno.</summary>
public readonly record struct VerticeRenderizacaoModerna(
    int X, int Y, byte R, byte G, byte B, int U, int V);

/// <summary>
/// Triângulo GP0 e o estado de textura vigente no instante em que ele foi enviado.
/// A VRAM original continua sendo a fonte canônica; este registro apenas permite uma segunda
/// apresentação na GPU do PC.
/// </summary>
public readonly record struct TrianguloRenderizacaoModerna(
    VerticeRenderizacaoModerna V0,
    VerticeRenderizacaoModerna V1,
    VerticeRenderizacaoModerna V2,
    bool Texturizado,
    bool TexturaCrua,
    bool Semitransparente,
    int Texpage,
    int ProfundidadeTextura,
    int ModoSemitransparencia,
    int ClutX,
    int ClutY,
    int MascaraX,
    int MascaraY,
    int DesvioX,
    int DesvioY,
    int AreaX1,
    int AreaY1,
    int AreaX2,
    int AreaY2,
    bool ForcarBitMascara,
    bool VerificarBitMascara,
    bool TresD = false);

