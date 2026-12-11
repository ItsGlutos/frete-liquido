using FreteLiquido.Desktop.Infrastructure;
using Xunit;

namespace FreteLiquido.Desktop.Testes;

public sealed class TransparenciaTestes
{
    [Fact]
    public void MotoresApontamParaOsRepositoriosOficiaisComVersaoELicencaMit()
    {
        Assert.Equal(2, Transparencia.Motores.Count);

        Assert.Equal("1.7.2", Transparencia.RegimeRegular.VersaoIncorporada);
        Assert.Equal(
            "https://github.com/ReceitaFederal/calculadora-rtc-regime-regular",
            Transparencia.RegimeRegular.Repositorio);

        Assert.Equal("1.0.2", Transparencia.SimplesNacional.VersaoIncorporada);
        Assert.Equal(
            "https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional",
            Transparencia.SimplesNacional.Repositorio);

        Assert.All(Transparencia.Motores, motor =>
        {
            Assert.StartsWith("https://github.com/ReceitaFederal/", motor.Repositorio);
            Assert.Contains("LICENSE", motor.LicencaUrl);
        });
    }

    [Fact]
    public void AvisoDeIndependenciaNaoSugereEndosso()
    {
        Assert.Contains("produto independente", Transparencia.AvisoIndependencia);
        Assert.Contains("Não é afiliado", Transparencia.AvisoIndependencia);
        Assert.Contains("Receita Federal", Transparencia.AvisoIndependencia);
        Assert.Contains("SERPRO", Transparencia.AvisoIndependencia);
    }

    [Fact]
    public void DocumentosCanonicosEstaoApontados()
    {
        Assert.EndsWith("TRANSPARENCY.md", Transparencia.TransparenciaUrl);
        Assert.EndsWith("THIRD_PARTY_NOTICES.md", Transparencia.AvisosUrl);
        Assert.EndsWith("LICENSE", Transparencia.LicencaProdutoUrl);
    }
}
