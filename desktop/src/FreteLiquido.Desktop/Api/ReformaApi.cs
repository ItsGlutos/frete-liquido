using FreteLiquido.Core.Modelos;

namespace FreteLiquido.Desktop.Api;

/// <summary>Cenário enviado para POST /api/reforma.</summary>
public sealed record ConsultaReforma(
    decimal ValorFrete,
    string Perfil,
    string TipoOperacao,
    string UfOrigem,
    string UfDestino,
    int Ano,
    string RegimePagadora)
{
    public static ConsultaReforma De(ConsultaNorte consulta, decimal valorFrete) => new(
        valorFrete,
        consulta.Perfil,
        consulta.TipoOperacao,
        consulta.UfOrigem,
        consulta.UfDestino,
        consulta.AnoAlvo,
        consulta.RegimePagadora);
}

/// <summary>Série anual da reforma: carga, crédito e custo líquido de 2026 a 2033.</summary>
public sealed class ReformaApi
{
    private readonly ClienteApi _api;

    public ReformaApi(ClienteApi api)
    {
        _api = api;
    }

    public Task<ReformaResposta> ConsultarAsync(ConsultaReforma consulta, CancellationToken token) =>
        _api.PostarAsync<ReformaResposta>(
            "api/reforma",
            new
            {
                valorFrete = consulta.ValorFrete,
                perfil = consulta.Perfil,
                tipoOperacao = consulta.TipoOperacao,
                ufOrigem = consulta.UfOrigem,
                ufDestino = consulta.UfDestino,
                ano = consulta.Ano,
                regimePagadora = consulta.RegimePagadora,
            },
            token);
}

/// <summary>Ajuda a montar a entrada local a partir do cenário do norte.</summary>
public static class CenarioSimulacao
{
    public static EntradaSimulacao ParaEntrada(this ConsultaNorte consulta, decimal? valorFrete = null) => new(
        valorFrete ?? consulta.ValorFrete,
        consulta.Perfil,
        consulta.TipoOperacao,
        consulta.UfOrigem,
        consulta.UfDestino,
        consulta.AnoAlvo,
        consulta.RegimePagadora);
}
