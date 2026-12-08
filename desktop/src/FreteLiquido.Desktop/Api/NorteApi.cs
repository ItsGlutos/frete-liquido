namespace FreteLiquido.Desktop.Api;

/// <summary>Cenário que a tela Norte envia para POST /api/norte.</summary>
public sealed record ConsultaNorte(
    decimal ValorFrete,
    string Perfil,
    string TipoOperacao,
    string UfOrigem,
    string UfDestino,
    int AnoAlvo,
    string RegimePagadora,
    int Mes,
    int Dias = 22);

/// <summary>
/// Chamada do norte (diferença vs. hoje). O baseline é sempre 2026 e o valor
/// informado é o frete do período; o cenário é preço travado com crédito cheio,
/// que é o retrato do contrato atual.
/// </summary>
public sealed class NorteApi
{
    private readonly ClienteApi _api;

    public NorteApi(ClienteApi api)
    {
        _api = api;
    }

    public Task<NorteResposta> ConsultarAsync(ConsultaNorte consulta, CancellationToken token) =>
        _api.PostarAsync<NorteResposta>(
            "api/norte",
            new
            {
                baseline = new
                {
                    modo = "INFORMADO",
                    ano = 2026,
                    mes = consulta.Mes,
                    dias = consulta.Dias,
                    valorFrete = consulta.ValorFrete,
                    ufOrigem = consulta.UfOrigem,
                    ufDestino = consulta.UfDestino,
                    perfil = consulta.Perfil,
                    regimePagadora = consulta.RegimePagadora,
                    tipoOperacao = consulta.TipoOperacao,
                },
                anoAlvo = consulta.AnoAlvo,
                anoMensal = consulta.AnoAlvo,
                cenario = new
                {
                    politicaPreco = "TRAVADO",
                    proporcaoTributada = 100,
                },
            },
            token);
}
