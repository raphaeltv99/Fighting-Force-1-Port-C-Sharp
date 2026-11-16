using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    private static int _graphDebug;

    [Ps1(0x8006F478)]
    public static uint LoadImage(uint rect, uint dados)
    {
        LerRect(rect, out int x, out int y, out int largura, out int altura);
        Gpu.ValidarDimensoesTransferencia(largura, altura);

        for (int dy = 0; dy < altura; dy++)
        {
            for (int dx = 0; dx < largura; dx++)
            {
                uint endereco = unchecked(dados + (uint)((dy * largura + dx) * 2));
                Gpu.Vram[Gpu.IndiceVram(x + dx, y + dy)] = Mem.U16(endereco);
            }
        }
        Gpu.SincronizarRetanguloAlta(x, y, largura, altura);

        return 0;
    }

    [Ps1(0x8006F4DC)]
    public static uint StoreImage(uint rect, uint dados)
    {
        LerRect(rect, out int x, out int y, out int largura, out int altura);
        Gpu.ValidarDimensoesTransferencia(largura, altura);

        for (int dy = 0; dy < altura; dy++)
        {
            for (int dx = 0; dx < largura; dx++)
            {
                uint endereco = unchecked(dados + (uint)((dy * largura + dx) * 2));
                Mem.W16(endereco, Gpu.Vram[Gpu.IndiceVram(x + dx, y + dy)]);
            }
        }

        return 0;
    }

    [Ps1(0x8006F540)]
    public static uint MoveImage(uint rect, int x, int y)
    {
        LerRect(rect, out int xOrigem, out int yOrigem, out int largura, out int altura);
        if (largura == 0 || altura == 0)
            return uint.MaxValue;
        Gpu.ValidarDimensoesTransferencia(largura, altura);

        var pixels = new ushort[largura * altura];
        for (int dy = 0; dy < altura; dy++)
        {
            for (int dx = 0; dx < largura; dx++)
                pixels[dy * largura + dx] = Gpu.Vram[Gpu.IndiceVram(xOrigem + dx, yOrigem + dy)];
        }

        for (int dy = 0; dy < altura; dy++)
        {
            for (int dx = 0; dx < largura; dx++)
                Gpu.Vram[Gpu.IndiceVram(x + dx, y + dy)] = pixels[dy * largura + dx];
        }
        Gpu.SincronizarRetanguloAlta(x, y, largura, altura);

        return 0;
    }

    [Ps1(0x8006F348)]
    public static uint ClearImage(uint rect, uint r, uint g, uint b)
    {
        LerRect(rect, out int x, out int y, out int largura, out int altura);
        Gpu.ValidarDimensoesTransferencia(largura, altura);
        ushort cor = (ushort)((((int)(b & 0xFF) >> 3) << 10)
            | (((int)(g & 0xFF) >> 3) << 5)
            | ((int)(r & 0xFF) >> 3));

        for (int dy = 0; dy < altura; dy++)
        {
            for (int dx = 0; dx < largura; dx++)
                Gpu.Vram[Gpu.IndiceVram(x + dx, y + dy)] = cor;
        }
        Gpu.SincronizarRetanguloAlta(x, y, largura, altura);

        return 0;
    }

    [Ps1(0x8006F828)]
    public static uint PutDrawEnv(uint env)
    {
        LerRect(env, out int x, out int y, out int largura, out int altura);
        Gpu.AreaX1 = x;
        Gpu.AreaY1 = y;
        Gpu.AreaX2 = x + largura - 1;
        Gpu.AreaY2 = y + altura - 1;
        Gpu.OffsetX = Mem.S16(env + 8);
        Gpu.OffsetY = Mem.S16(env + 10);
        Gpu.AtualizarTexpage(Mem.U16(env + 0x14));
        Gpu.Dither = Mem.U8(env + 0x16) != 0;
        Gpu.DesenharNaAreaExibida = Mem.U8(env + 0x17) != 0;

        int twX = Mem.S16(env + 0x0C);
        int twY = Mem.S16(env + 0x0E);
        int twLargura = Mem.S16(env + 0x10);
        int twAltura = Mem.S16(env + 0x12);
        Gpu.JanelaMascaraX = ((byte)twX >> 3) & 0x1F;
        Gpu.JanelaMascaraY = ((byte)twY >> 3) & 0x1F;
        Gpu.JanelaDesvioX = ((-twLargura) & 0xFF) >> 3;
        Gpu.JanelaDesvioY = ((-twAltura) & 0xFF) >> 3;

        if (Mem.U8(env + 0x18) != 0)
            ClearImage(env, Mem.U8(env + 0x19), Mem.U8(env + 0x1A), Mem.U8(env + 0x1B));

        return env;
    }

    [Ps1(0x8006FA00)]
    public static uint PutDispEnv(uint env)
    {
        LerRect(env, out int x, out int y, out int largura, out int altura);
        Gpu.ExibicaoX = x;
        Gpu.ExibicaoY = y;
        Gpu.ExibicaoLargura = largura;
        Gpu.ExibicaoAltura = altura;
        Gpu.ExibicaoEntrelaçada = Mem.U8(env + 0x10) != 0;
        Gpu.Exibicao24Bits = Mem.U8(env + 0x11) != 0;
        return env;
    }

    [Ps1(0x8006F7B4)]
    public static void DrawOTag(uint ot)
    {
        Gpu.ExecutarLista(ot);
        if (CallbackDrawSync != 0)
            Despacho.Chamar(CallbackDrawSync, 0);
    }

    [Ps1(0x8006F8EC)]
    public static void DrawOTagEnv(uint ot, uint env)
    {
        PutDrawEnv(env);
        DrawOTag(ot);
    }

    [Ps1(0x8006F754)]
    public static void DrawPrim(uint p)
    {
        int quantidade = Mem.U8(p + 3);
        var palavras = new uint[quantidade];
        for (int i = 0; i < quantidade; i++)
            palavras[i] = Mem.U32(unchecked(p + 4u + (uint)(i * 4)));
        Gpu.ExecutarGp0(palavras);
    }

    [Ps1(0x8006F1B4)]
    public static int DrawSync(int modo) => 0;

    [Ps1(0x8006F0BC)]
    public static uint DrawSyncCallback(uint funcao)
    {
        uint anterior = CallbackDrawSync;
        CallbackDrawSync = funcao;
        return anterior;
    }

    [Ps1(0x8006ED14)]
    public static uint ResetGraph(int modo)
    {
        if (modo is 0 or 1 or 3)
            Gpu.ResetarEstado(modo == 0);
        if (modo is 0 or 3)
        {
            ResetCallback();
            _graphDebug = 0;
        }
        return 0;
    }

    [Ps1(0x8006EF84)]
    public static int SetGraphDebug(int nivel)
    {
        int anterior = _graphDebug;
        _graphDebug = nivel;
        return anterior;
    }

    [Ps1(0x8006F118)]
    public static void SetDispMask(int ligado) => Gpu.ExibicaoLigada = ligado != 0;

    private static void LerRect(uint rect, out int x, out int y, out int largura, out int altura)
    {
        x = Mem.S16(rect);
        y = Mem.S16(rect + 2);
        largura = Mem.S16(rect + 4);
        altura = Mem.S16(rect + 6);
    }
}
