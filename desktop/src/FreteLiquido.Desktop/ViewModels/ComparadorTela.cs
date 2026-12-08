using Avalonia.Media;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>Uma transportadora já ordenada pelo custo líquido.</summary>
public sealed record LinhaComparador(
    string Nome,
    string Detalhe,
    string Custo,
    string Diferenca,
    bool Melhor,
    decimal Bruto,
    decimal Liquido,
    decimal Maximo,
    IBrush Fundo,
    IBrush Borda,
    IBrush CorDelta);

/// <summary>Retrato do Comparador: três regimes no mesmo trecho, preço anual fechado.</summary>
public sealed class ComparadorTela
{
    public const int DiasFaturaveis = 253;

    public static ComparadorTela Vazia { get; } = new();

    public IReadOnlyList<LinhaComparador> Linhas { get; init; } = Array.Empty<LinhaComparador>();

    public bool TemDados => Linhas.Count > 0;

    public string Insight { get; init; } = string.Empty;

    public string Contexto { get; init; } = string.Empty;

    public string AtualizadoEm { get; init; } = string.Empty;

    public static ComparadorTela Criar(
        ComparacaoResposta resposta,
        IReadOnlyList<TransportadoraConsulta> transportadoras,
        string contexto)
    {
        var ranking = resposta.Ranking
            .OrderBy(r => r.Posicao)
            .ToArray();

        if (ranking.Length == 0)
        {
            return Vazia;
        }

        var maximo = ranking.Max(r => r.ValorFrete);
        var melhor = ranking[0];
        var linhas = ranking.Select(r =>
        {
            var definicao = transportadoras.FirstOrDefault(t =>
                string.Equals(t.Nome, r.Nome, StringComparison.OrdinalIgnoreCase));
            var diaria = definicao is null || r.ValorFrete <= 0m
                ? 0m
                : Math.Round(definicao.Preco / DiasFaturaveis, 2);
            var regime = r.Perfil?.Curto ?? definicao?.Perfil ?? string.Empty;
            var credito = r.PercentualCreditoTotal > 0m
                ? $"crédito {Formatador.Percentual(r.PercentualCreditoTotal)}"
                : "sem crédito no ano";
            var detalhe = diaria > 0m
                ? $"{regime} · {Formatador.Moeda(diaria)}/dia · {credito}"
                : $"{regime} · {credito}";

            var diferenca = r.Posicao == 1
                ? "referência"
                : r.DiferencaParaMelhor <= 0.004m
                    ? "= melhor"
                    : $"+{Formatador.Moeda(r.DiferencaParaMelhor)} · +{Formatador.Percentual(melhor.CustoTotal > 0m ? r.DiferencaParaMelhor / melhor.CustoTotal * 100m : 0m, 1)}";

            return new LinhaComparador(
                r.Nome ?? string.Empty,
                detalhe,
                Formatador.Moeda(r.CustoTotal),
                diferenca,
                r.Posicao == 1,
                r.ValorFrete,
                r.CustoTotal,
                maximo,
                r.Posicao == 1 ? Paleta.SuperficieSuave : Paleta.Superficie,
                r.Posicao == 1 ? Paleta.Magma : Paleta.Linha,
                Paleta.TextoFraco);
        }).ToArray();

        var menorBruto = ranking.OrderBy(r => r.ValorFrete).First();
        var melhorNome = melhor.Nome ?? "A transportadora";
        string insight;
        if (!string.Equals(menorBruto.Nome, melhor.Nome, StringComparison.Ordinal))
        {
            var bruto = melhor.ValorFrete - menorBruto.ValorFrete;
            var liquido = menorBruto.CustoTotal - melhor.CustoTotal;
            insight =
                $"A diária mais barata ({menorBruto.Nome}) economiza {Formatador.Moeda(bruto)} no bruto do ano, " +
                $"mas custa {Formatador.Moeda(liquido)} a mais no líquido.";
        }
        else
        {
            insight = $"{melhorNome} tem o menor bruto e o menor líquido neste cenário.";
        }

        return new ComparadorTela
        {
            Linhas = linhas,
            Insight = insight,
            Contexto = contexto,
            AtualizadoEm = $"Atualizado em {DateTime.Now.ToString("dd/MM/yyyy 'às' HH:mm", Formatador.Brasil)}",
        };
    }
}
