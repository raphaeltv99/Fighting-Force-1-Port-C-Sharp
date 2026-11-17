using System.Buffers.Binary;
using FF1.App;

namespace FF1.Tests;

public sealed class TexturasHdTests
{
    [Test]
    public void Decodificador_4_bits_gera_rgba_e_hash_dependente_da_paleta()
    {
        var vram = new ushort[1024 * 512];
        vram[0] = 0x1111;
        vram[300 * 1024 + 1] = 0x001F;

        TexturaPs1Decodificada primeira = DecodificadorTexturaPs1.Decodificar(vram, 0, 0, 0, 300);
        Assert.Multiple(() =>
        {
            Assert.That(primeira.Rgba[..4], Is.EqualTo(new byte[] { 248, 0, 0, 255 }));
            Assert.That(primeira.Hash, Has.Length.EqualTo(64));
        });

        vram[300 * 1024 + 1] = 0x03E0;
        TexturaPs1Decodificada segunda = DecodificadorTexturaPs1.Decodificar(vram, 0, 0, 0, 300);
        Assert.That(segunda.Hash, Is.Not.EqualTo(primeira.Hash));
    }

    [Test]
    public void Gravador_png_rgba_produz_assinatura_e_dimensoes_validas()
    {
        string caminho = Path.Combine(TestContext.CurrentContext.WorkDirectory,
            $"textura-{Guid.NewGuid():N}.png");
        try
        {
            PngRgba.Salvar(caminho, 2, 1, new byte[] { 255, 0, 0, 255, 0, 255, 0, 0 });
            byte[] bytes = File.ReadAllBytes(caminho);
            Assert.Multiple(() =>
            {
                Assert.That(bytes[..8], Is.EqualTo(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }));
                Assert.That(BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4)), Is.EqualTo(2));
                Assert.That(BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4)), Is.EqualTo(1));
            });
        }
        finally
        {
            if (File.Exists(caminho)) File.Delete(caminho);
        }
    }
}
