namespace FreteLiquido.Desktop.Api;

/// <summary>Uma transportadora do comparador, com preço anual fechado.</summary>
public sealed record TransportadoraConsulta(
    string Nome,
    decimal Preco,
    string Perfil,
    decimal? AliquotaCbs = null,
    decimal? AliquotaIbs = null,
    string? Atividade = null);

/// <summary>Cenário enviado para POST /api/comparar.</summary>
public sealed record ConsultaComparador(
    int Ano,
    string TipoOperacao,
    string RegimePagadora,
    string UfOrigem,
    string UfDestino,
    IReadOnlyList<TransportadoraConsulta> Transportadoras);

/// <summary>
/// Compara até três transportadoras pelo custo líquido. O preço é o valor anual
/// fechado; o perfil define o regime e, no Simples/DAS, as alíquotas do PGDAS.
/// </summary>
public sealed class ComparadorApi
{
    private readonly ClienteApi _api;

    public ComparadorApi(ClienteApi api)
    {
        _api = api;
    }

    public Task<ComparacaoResposta> ConsultarAsync(ConsultaComparador consulta, CancellationToken token) =>
        _api.PostarAsync<ComparacaoResposta>(
            "api/comparar",
            new
            {
                transportadoras = consulta.Transportadoras.Select(t => new
                {
                    nome = t.Nome,
                    preco = t.Preco,
                    perfil = t.Perfil,
                    aliquotaCbs = t.AliquotaCbs,
                    aliquotaIbs = t.AliquotaIbs,
                    atividade = t.Atividade,
                }),
                ano = consulta.Ano,
                tipoOperacao = consulta.TipoOperacao,
                regimePagadora = consulta.RegimePagadora,
                ufOrigem = consulta.UfOrigem,
                ufDestino = consulta.UfDestino,
            },
            token);
}
