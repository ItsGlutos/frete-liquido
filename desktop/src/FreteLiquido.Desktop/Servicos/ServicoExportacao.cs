using System.Text.Json;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Modelos;

namespace FreteLiquido.Desktop.Servicos;

/// <summary>
/// Retrato exportável: cenário, resposta do Norte e, quando disponíveis e
/// coerentes com o cenário atual, o horizonte e o comparador. É o arquivo que o
/// usuário leva para auditoria ou para outra ferramenta.
/// </summary>
public sealed record RelatorioExportacao(
    string Formato,
    int Versao,
    DateTimeOffset GeradoEm,
    AplicativoInfo Aplicativo,
    Cenario Cenario,
    NorteResposta? Norte,
    ReformaResposta? Horizonte,
    ComparacaoResposta? Comparador);

public static class ServicoExportacao
{
    public const string Formato = "frete-liquido.relatorio";
    public const int VersaoAtual = 1;

    public static RelatorioExportacao Criar(
        Cenario cenario,
        string versaoApp,
        NorteResposta? norte,
        ReformaResposta? horizonte,
        ComparacaoResposta? comparador,
        DateTimeOffset? momento = null) =>
        new(
            Formato,
            VersaoAtual,
            momento ?? DateTimeOffset.Now,
            new AplicativoInfo("Frete Líquido", versaoApp),
            cenario,
            norte,
            horizonte,
            comparador);

    public static string Serializar(RelatorioExportacao relatorio) =>
        JsonSerializer.Serialize(relatorio, JsonDocumento.Opcoes);

    public static string NomeArquivo(Cenario cenario, DateTimeOffset momento) =>
        $"relatorio-{cenario.UfOrigem.ToLowerInvariant()}-{cenario.UfDestino.ToLowerInvariant()}-" +
        $"{cenario.Ano}-{momento:yyyyMMdd-HHmm}.json";
}
