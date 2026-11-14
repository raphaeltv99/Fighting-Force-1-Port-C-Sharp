using FF1.Psx.Cd;

namespace FF1.Tests;

public class CdTests
{
    [Test]
    public void Imagem_cd_le_setores_e_calcula_inicio_das_trilhas()
    {
        using var cd = new ImagemCd(CaminhoDisc01());

        Assert.That(System.Text.Encoding.ASCII.GetString(cd.LerSetor(16), 1, 5), Is.EqualTo("CD001"));
        Assert.That(cd.Trilhas.Single(trilha => trilha.Numero == 1).Setores, Is.EqualTo(98592));
        Assert.That(cd.Trilhas.Single(trilha => trilha.Numero == 2).LbaInicio, Is.EqualTo(98742));
        Assert.That(cd.LerSetorBruto(0), Has.Length.EqualTo(2352));
    }

    [Test]
    public void Conversoes_de_MSF_e_BCD_sao_inversas()
    {
        Assert.That(ImagemCd.LbaParaMsf(0), Is.EqualTo((0, 2, 0)));
        Assert.That(ImagemCd.MsfParaLba(0, 2, 0), Is.EqualTo(0));
        Assert.That(ImagemCd.ParaBcd(23), Is.EqualTo((byte)0x23));
        Assert.That(ImagemCd.DeBcd(0x23), Is.EqualTo(23));
    }

    internal static string CaminhoDisc01()
    {
        var diretorio = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (diretorio != null && !Directory.Exists(Path.Combine(diretorio.FullName, "dados")))
            diretorio = diretorio.Parent;
        Assert.That(diretorio, Is.Not.Null, "Não achei a pasta C#FF1/dados. A fase 1 foi feita?");
        return Path.Combine(diretorio!.FullName, "dados", "DISC01.bin");
    }
}
