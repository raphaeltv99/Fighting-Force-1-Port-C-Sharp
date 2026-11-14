using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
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

        return 0;
    }

    private static void LerRect(uint rect, out int x, out int y, out int largura, out int altura)
    {
        x = Mem.S16(rect);
        y = Mem.S16(rect + 2);
        largura = Mem.S16(rect + 4);
        altura = Mem.S16(rect + 6);
    }
}
