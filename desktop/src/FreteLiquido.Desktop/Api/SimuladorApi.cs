using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;

namespace FreteLiquido.Desktop.Api;

/// <summary>
/// Implementa o contrato do simulador chamando o BFF local. Desde o M3 o app
/// nativo não usa mais este caminho: Norte, Horizonte, Comparador e Memória
/// falam com os endpoints próprios. O adaptador permanece para integrações que
/// ainda usem o contrato síncrono.
/// </summary>
public sealed class SimuladorApi : ISimuladorFrete
{
    private readonly ClienteApi _api;

    public SimuladorApi(ClienteApi api)
    {
        _api = api;
    }

    public ResultadoSimulacao Simular(EntradaSimulacao entrada)
    {
        var resposta = _api.Simular(Payload(entrada));
        var resultado = resposta.Resultado
            ?? throw new ApiException("O serviço não devolveu o resultado do cálculo.", null, null);
        var baseResposta = entrada.Ano == 2026 ? resposta : _api.Simular(Payload(entrada with { Ano = 2026 }));
        var custoBase = baseResposta.Resultado?.CustoLiquido ?? resultado.CustoLiquido;

        var carga = resultado.CreditoTotal + resultado.CreditoPerdido;
        var percentualCarga = entrada.ValorFrete > 0m
            ? Math.Round(carga / entrada.ValorFrete * 100m, 4)
            : 0m;
        var variacao = Math.Round(resultado.CustoLiquido - custoBase, 2);
        var variacaoPercentual = custoBase > 0m
            ? Math.Round(variacao / custoBase * 100m, 4)
            : 0m;

        return new ResultadoSimulacao(
            entrada,
            entrada.Ano,
            carga,
            percentualCarga,
            resultado.CreditoCbsIbs,
            resultado.CreditoAntigos?.Total ?? 0m,
            resultado.CreditoTotal,
            resultado.PercentualCreditoTotal,
            resultado.CustoLiquido,
            resultado.PercentualCustoTotal,
            custoBase,
            variacao,
            variacaoPercentual,
            MapearMemoria(resposta),
            MapearAvisos(resposta.Avisos),
            resposta.Motor?.Nome ?? "Motor publicado pela Receita",
            resposta.Motor?.TextoBruto ?? string.Empty);
    }

    public IReadOnlyList<AnoReforma> Serie(EntradaSimulacao entrada)
    {
        var resposta = _api.Reforma(Payload(entrada));
        var base2026 = resposta.Anos.FirstOrDefault(a => a.Ano == 2026);
        var custoBase = base2026?.CustoLiquido ?? 0m;
        var cargaBase = base2026?.Carga ?? 0m;

        var lista = new List<AnoReforma>(resposta.Anos.Count);
        foreach (var ano in resposta.Anos.OrderBy(a => a.Ano))
        {
            var variacao = custoBase > 0m ? Math.Round(ano.CustoLiquido - custoBase, 2) : 0m;
            var variacaoPercentual = custoBase > 0m
                ? Math.Round(variacao / custoBase * 100m, 4)
                : 0m;
            var brutoComRepasse = entrada.ValorFrete + (ano.Carga - cargaBase);
            var liquidoComRepasse = brutoComRepasse - ano.Credito;

            lista.Add(new AnoReforma(
                ano.Ano,
                ano.Fase ?? string.Empty,
                ano.Rotulo ?? string.Empty,
                ano.Carga,
                ano.PercentualCarga,
                ano.CbsIbs,
                0m,
                0m,
                ano.Antigos?.Total ?? 0m,
                ano.Credito,
                ano.PercentualCredito,
                ano.CustoLiquido,
                variacao,
                variacaoPercentual,
                brutoComRepasse,
                liquidoComRepasse));
        }

        return lista;
    }

    public IReadOnlyList<TransportadoraAvaliada> Comparar(
        EntradaSimulacao entrada,
        IReadOnlyList<TransportadoraEntrada> transportadoras)
    {
        var itens = transportadoras.Select(t => new
        {
            nome = t.Nome,
            preco = Math.Round(entrada.ValorFrete * t.FatorPreco, 2),
            perfil = t.ModalidadeId,
        }).ToArray();

        var resposta = _api.Comparar(new
        {
            transportadoras = itens,
            ano = entrada.Ano,
            tipoOperacao = entrada.TipoOperacao,
            regimePagadora = entrada.RegimePagadoraId,
            ufOrigem = entrada.UfOrigem,
            ufDestino = entrada.UfDestino,
        });

        return resposta.Ranking
            .Select(r => new TransportadoraAvaliada(
                r.Nome ?? string.Empty,
                r.Perfil?.Curto ?? string.Empty,
                r.Perfil?.Id ?? string.Empty,
                r.ValorFrete,
                r.CreditoTotal,
                r.PercentualCreditoTotal,
                r.CustoTotal)
            {
                DiferencaParaMelhor = r.DiferencaParaMelhor,
                MelhorCusto = r.Posicao == 1,
            })
            .ToList();
    }

    private static object Payload(EntradaSimulacao entrada) => new
    {
        valorFrete = entrada.ValorFrete,
        perfil = entrada.ModalidadeId,
        tipoOperacao = entrada.TipoOperacao,
        ufOrigem = entrada.UfOrigem,
        ufDestino = entrada.UfDestino,
        ano = entrada.Ano,
        regimePagadora = entrada.RegimePagadoraId,
    };

    private static IReadOnlyList<LinhaMemoria> MapearMemoria(SimulacaoResposta resposta) =>
        resposta.Memoria
            .Select(m => new LinhaMemoria(
                "Cálculo",
                m.Rotulo ?? string.Empty,
                m.Nota ?? string.Empty,
                m.Valor ?? string.Empty,
                m.Destaque))
            .ToList();

    private static IReadOnlyList<Aviso> MapearAvisos(List<AvisoApi> avisos) =>
        avisos.Select(a => new Aviso(
                a.Titulo ?? string.Empty,
                a.Texto ?? string.Empty,
                Gravidade(a.Nivel)))
            .ToList();

    private static string Gravidade(string? nivel) => nivel?.ToLowerInvariant() switch
    {
        "critico" => Aviso.Critico,
        "atencao" => Aviso.Atencao,
        _ => Aviso.Informativo,
    };
}
