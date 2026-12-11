namespace FreteLiquido.Desktop.Infrastructure;

/// <summary>
/// Fonte única da verdade sobre a origem dos motores no desktop.
/// A versão é a incorporada ao produto, não necessariamente a última do upstream.
/// Mantenha em sincronia com TRANSPARENCY.md e THIRD_PARTY_NOTICES.md.
/// </summary>
public static class Transparencia
{
    public const string AvisoIndependencia =
        "O Frete Líquido é um produto independente. Não é afiliado, mantido, patrocinado ou " +
        "endossado pela Receita Federal do Brasil ou pelo SERPRO. A menção aos motores é " +
        "nominativa e serve para identificar a origem técnica do cálculo.";

    public const string TransparenciaUrl =
        "https://github.com/ItsGlutos/frete-liquido/blob/main/TRANSPARENCY.md";

    public const string AvisosUrl =
        "https://github.com/ItsGlutos/frete-liquido/blob/main/THIRD_PARTY_NOTICES.md";

    public const string LicencaProdutoUrl =
        "https://github.com/ItsGlutos/frete-liquido/blob/main/LICENSE";

    public static readonly MotorInfo RegimeRegular = new(
        "Calculadora RTC — Regime Regular",
        "CBS/IBS do regime regular e do Simples híbrido",
        "1.7.2",
        "https://github.com/ReceitaFederal/calculadora-rtc-regime-regular",
        "https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/blob/main/LICENSE");

    public static readonly MotorInfo SimplesNacional = new(
        "Calculadora RTC — Simples Nacional",
        "CBS/IBS do Simples em CT-e, NF-e e NFS-e",
        "1.0.2",
        "https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional",
        "https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/blob/main/LICENSE");

    public static IReadOnlyList<MotorInfo> Motores { get; } = new[] { RegimeRegular, SimplesNacional };

    public sealed record MotorInfo(
        string Nome,
        string Papel,
        string VersaoIncorporada,
        string Repositorio,
        string LicencaUrl);
}
