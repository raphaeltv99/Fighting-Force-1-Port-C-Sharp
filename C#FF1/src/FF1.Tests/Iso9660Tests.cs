using FF1.Psx.Cd;

namespace FF1.Tests;

public class Iso9660Tests
{
    [Test]
    public void Indice_ISO9660_contem_217_arquivos_e_GAME_EXE()
    {
        using var cd = new ImagemCd(CdTests.CaminhoDisc01());
        var iso = new Iso9660(cd);

        Assert.That(iso.Arquivos, Has.Count.EqualTo(217));
        Assert.That(iso.Arquivos["\\GAME.EXE;1"], Is.EqualTo((1085, 727040)));
    }

    [Test]
    public void Indice_ISO9660_confere_com_as_primeiras_cinco_entradas_do_manifesto()
    {
        string caminhoDisc = CdTests.CaminhoDisc01();
        using var cd = new ImagemCd(caminhoDisc);
        var iso = new Iso9660(cd);
        string caminhoManifesto = Path.Combine(Path.GetDirectoryName(caminhoDisc)!, "MANIFESTO.tsv");

        foreach (string linha in File.ReadLines(caminhoManifesto).Skip(1).Take(5))
        {
            string[] colunas = linha.Split('\t');
            string caminho = "\\" + colunas[0].Replace('/', '\\').ToUpperInvariant() + ";1";
            Assert.That(iso.Arquivos[caminho].Lba, Is.EqualTo(int.Parse(colunas[1])));
            Assert.That(iso.Arquivos[caminho].Tamanho, Is.EqualTo(int.Parse(colunas[2])));
        }
    }
}
