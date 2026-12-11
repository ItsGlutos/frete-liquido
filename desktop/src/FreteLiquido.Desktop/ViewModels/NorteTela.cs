using System.Globalization;
using Avalonia.Media;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>
/// A tela Norte formatada: herói da diferença vs. hoje, composição do crédito,
/// três deltas, recomendação, faixa de negociação e a série mensal. A ViewModel
/// só troca este objeto a cada resposta; a View não calcula nada.
/// </summary>
public sealed class NorteTela
{
    private const double AlturaPlot = 210d;

    public string RotuloHero { get; init; } = string.Empty;
    public string Selo { get; init; } = "LEI";
    public string DeltaSinal { get; init; } = string.Empty;
    public string DeltaInteiro { get; init; } = "0";
    public string DeltaCentavos { get; init; } = ",00";
    public IBrush DeltaCor { get; init; } = Paleta.Tinta;
    public string DeltaAnual { get; init; } = string.Empty;
    public string DeltaPercentual { get; init; } = string.Empty;

    public string HojeTexto { get; init; } = string.Empty;
    public string CenarioTexto { get; init; } = string.Empty;
    public string DiasTexto { get; init; } = string.Empty;
    public string MesAnoTexto { get; init; } = string.Empty;

    public string BrutoTexto { get; init; } = string.Empty;
    public string CreditoTexto { get; init; } = string.Empty;
    public string CreditoPercentual { get; init; } = string.Empty;
    public double BarraLiquido { get; init; }
    public double BarraCredito { get; init; }
    public double LarguraLiquido { get; init; }
    public double LarguraCredito { get; init; }

    public string IcmsTexto { get; init; } = "R$ 0,00";
    public string IcmsPercentual { get; init; } = string.Empty;
    public string PisCofinsTexto { get; init; } = "R$ 0,00";
    public string PisCofinsPercentual { get; init; } = string.Empty;
    public string CbsIbsTexto { get; init; } = "R$ 0,00";
    public string CbsIbsPercentual { get; init; } = string.Empty;
    public string CreditoTotalTexto { get; init; } = string.Empty;
    public string RotuloCbsIbs { get; init; } = "CBS/IBS";

    public string KpiCusto { get; init; } = string.Empty;
    public string KpiCaixa { get; init; } = string.Empty;
    public string KpiCredito { get; init; } = string.Empty;
    public IBrush CorKpiCusto { get; init; } = Paleta.Tinta;
    public IBrush CorKpiCaixa { get; init; } = Paleta.Tinta;
    public IBrush CorKpiCredito { get; init; } = Paleta.Tinta;
    public string KpiCustoNota { get; init; } = "por mês";
    public string KpiCaixaNota { get; init; } = "por mês";
    public string KpiCreditoNota { get; init; } = "por mês";

    public bool TemRecomendacao { get; init; }
    public string RecomendacaoAcao { get; init; } = string.Empty;
    public string RecomendacaoTexto { get; init; } = string.Empty;
    public string RecomendacaoCondicao { get; init; } = string.Empty;
    public string RecomendacaoSelo { get; init; } = "PREMISSA";

    public string TetoTexto { get; init; } = "—";
    public string DiariaTetoTexto { get; init; } = "—";
    public string VariacaoTetoTexto { get; init; } = "—";
    public string PisoTexto { get; init; } = "—";
    public string GapTexto { get; init; } = "—";
    public bool TemFaixa { get; init; } = true;
    public string FaixaTexto { get; init; } = string.Empty;

    public IReadOnlyList<BarraMes> Barras { get; init; } = Array.Empty<BarraMes>();
    public IReadOnlyList<string> Eixo { get; init; } = Array.Empty<string>();
    public string EixoMax { get; init; } = string.Empty;
    public string Eixo75 { get; init; } = string.Empty;
    public string Eixo50 { get; init; } = string.Empty;
    public string Eixo25 { get; init; } = string.Empty;
    public string Eixo0 { get; init; } = string.Empty;
    public string EixoNota { get; init; } = string.Empty;
    public string Insight { get; init; } = string.Empty;

    public IReadOnlyList<string> Avisos { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Premissas { get; init; } = Array.Empty<string>();
    public string AvisosTexto { get; init; } = string.Empty;
    public string PremissasTexto { get; init; } = string.Empty;
    public bool TemAvisos => !string.IsNullOrWhiteSpace(AvisosTexto);
    public bool TemPremissas => !string.IsNullOrWhiteSpace(PremissasTexto);
    public string Fonte { get; init; } = string.Empty;
    public string AtualizadoEm { get; init; } = string.Empty;
    public string Resumo { get; init; } = string.Empty;

    public static NorteTela Criar(NorteResposta resposta, ConsultaNorte consulta, string fonte)
    {
        var cultura = Formatador.Brasil;
        var baseline = resposta.Baseline;
        var linha = resposta.Anos.FirstOrDefault(a => a.Ano == resposta.AnoAlvo)
            ?? resposta.Anos.FirstOrDefault()
            ?? new NorteAnoApi();

        var bruto = linha.Bruto > 0m ? linha.Bruto : baseline?.Bruto ?? consulta.ValorFrete;
        var credito = linha.CreditoAproveitavel;
        var custo = linha.CustoLiq;
        var creditoPct = linha.CreditoPct;

        var delta = linha.Delta ?? new DeltaApi
        {
            Custo = custo - (baseline?.CustoLiq ?? custo),
            Caixa = linha.Desembolso - (baseline?.Desembolso ?? linha.Desembolso),
            Credito = credito - (baseline?.CreditoAproveitavel ?? credito),
        };
        var deltaAnual = linha.DeltaAnual;

        var mesNome = resposta.Meses.FirstOrDefault(m => m.Mes == baseline?.Mes)?.Nome
            ?? CulturaMes(consulta.Mes);
        var numeroDelta = Math.Abs(delta.Custo);
        var partesDelta = Formatador.Numero(numeroDelta).Split(',');

        var detalhe = linha.DetalheCredito ?? baseline?.DetalheCredito;
        var icms = detalhe?.Icms?.Aproveitavel ?? 0m;
        var pisCofins = detalhe?.PisCofins?.Aproveitavel ?? 0m;
        var cbsIbs = detalhe?.CbsIbs?.Aproveitavel ?? 0m;

        var liquidoPct = bruto > 0m ? Math.Clamp((double)(custo / bruto * 100m), 0d, 100d) : 0d;
        var creditoBarraPct = bruto > 0m ? Math.Clamp((double)(credito / bruto * 100m), 0d, 100d) : 0d;

        var (recomendacao, acao, seloRecomendacao) = MapearRecomendacao(resposta);
        var be = linha.BreakEven ?? resposta.BreakEven;        var temFaixa = be?.Gap is null or <= 0.005m;
        var faixaTexto = be?.PrecoTeto is not null && be.PrecoPiso is not null
            ? temFaixa
                ? $"Faixa de acordo: piso {Formatador.Moeda(be.PrecoPiso.Value)} · teto {Formatador.Moeda(be.PrecoTeto.Value)}"
                : $"Sem faixa: o piso {Formatador.Moeda(be.PrecoPiso.Value)} fica {Formatador.Moeda(be.Gap ?? 0m)} acima do teto"
            : "O cenário não produz preço-teto com o crédito atual.";

        var maxBruto = resposta.Meses.Count > 0 ? resposta.Meses.Max(m => m.Bruto) : bruto;
        if (maxBruto <= 0m) { maxBruto = bruto; }

        var barras = resposta.Meses
            .Select(m =>
            {
                var alturaTrilho = Math.Max(3d, (double)(m.Bruto / maxBruto) * AlturaPlot);
                var alturaLiquido = m.Bruto > 0m
                    ? Math.Max(1d, (double)(m.CustoLiq / m.Bruto) * alturaTrilho)
                    : 1d;
                return new BarraMes(
                    m.Nome ?? CulturaMes(m.Mes),
                    m.Curto ?? CulturaMes(m.Mes).Substring(0, 3),
                    alturaTrilho,
                    alturaLiquido,
                    m.Mes == baseline?.Mes,
                    $"{m.Nome}: bruto {Formatador.Moeda(m.Bruto)} · crédito {Formatador.Moeda(m.CreditoAproveitavel)} · líquido {Formatador.Moeda(m.CustoLiq)}");
            })
            .ToArray();

        var eixo = new[] { maxBruto, maxBruto * 0.75m, maxBruto * 0.5m, maxBruto * 0.25m, 0m }
            .Select(v => RotuloEixo(v))
            .ToArray();

        return new NorteTela
        {
            RotuloHero = $"DIFERENÇA VS. HOJE · {mesNome.ToUpperInvariant()} DE {linha.Ano}",
            Selo = RotuloCerteza(linha.Certeza),
            DeltaSinal = delta.Custo > 0.005m ? "+R$" : delta.Custo < -0.005m ? "−R$" : "R$",
            DeltaInteiro = partesDelta[0],
            DeltaCentavos = partesDelta.Length > 1 ? "," + partesDelta[1] : ",00",
            DeltaCor = delta.Custo > 0.005m
                ? Paleta.Magma
                : delta.Custo < -0.005m
                    ? Paleta.Positivo
                    : Paleta.Tinta,
            DeltaAnual = deltaAnual is null
                ? string.Empty
                : $"{Formatador.VariacaoMoeda(deltaAnual.Custo)}/ano",
            DeltaPercentual = delta.CustoPct is null
                ? "sem base de comparação"
                : $"{Formatador.Variacao(delta.CustoPct.Value)} vs. hoje",

            HojeTexto = Formatador.Moeda(baseline?.CustoLiq ?? 0m),
            CenarioTexto = Formatador.Moeda(custo),
            DiasTexto = $"{linha.Dias} dias úteis",
            MesAnoTexto = $"{mesNome} de {linha.Ano}",

            BrutoTexto = Formatador.Moeda(bruto),
            CreditoTexto = Formatador.Moeda(credito),
            CreditoPercentual = Formatador.Percentual(creditoPct),
            BarraLiquido = liquidoPct,
            BarraCredito = creditoBarraPct,
            LarguraLiquido = Math.Round(320d * liquidoPct / 100d, 1),
            LarguraCredito = Math.Round(320d - (320d * liquidoPct / 100d), 1),

            IcmsTexto = Formatador.Moeda(icms),
            IcmsPercentual = PercentualSobre(icms, bruto),
            PisCofinsTexto = Formatador.Moeda(pisCofins),
            PisCofinsPercentual = PercentualSobre(pisCofins, bruto),
            CbsIbsTexto = Formatador.Moeda(cbsIbs),
            CbsIbsPercentual = PercentualSobre(cbsIbs, bruto),
            CreditoTotalTexto = Formatador.Moeda(credito),
            RotuloCbsIbs = linha.Ano <= 2026 ? "CBS/IBS · teste" : "CBS/IBS",

            KpiCusto = Formatador.VariacaoMoeda(delta.Custo),
            KpiCaixa = Formatador.VariacaoMoeda(delta.Caixa),
            KpiCredito = Formatador.VariacaoMoeda(delta.Credito),
            CorKpiCusto = Paleta.Tinta,
            CorKpiCaixa = Paleta.Tinta,
            CorKpiCredito = Paleta.Tinta,

            TemRecomendacao = recomendacao is not null,
            RecomendacaoAcao = acao,
            RecomendacaoTexto = SemPrefixoAcao(recomendacao?.Texto),
            RecomendacaoCondicao = recomendacao?.Condicao ?? string.Empty,
            RecomendacaoSelo = seloRecomendacao,

            TetoTexto = be?.PrecoTeto is null ? "—" : Formatador.Moeda(be.PrecoTeto.Value),
            DiariaTetoTexto = be?.DiariaTeto is null ? "—" : $"{Formatador.Moeda(be.DiariaTeto.Value)}/dia",
            VariacaoTetoTexto = be?.VariacaoPct is null ? "—" : Formatador.Variacao(be.VariacaoPct.Value),
            PisoTexto = be?.PrecoPiso is null ? "—" : Formatador.Moeda(be.PrecoPiso.Value),
            GapTexto = be?.Gap is null ? "—" : Formatador.Moeda(be.Gap.Value),
            TemFaixa = temFaixa,
            FaixaTexto = faixaTexto,

            Barras = barras,
            Eixo = eixo,
            EixoMax = eixo[0],
            Eixo75 = eixo[1],
            Eixo50 = eixo[2],
            Eixo25 = eixo[3],
            Eixo0 = eixo[4],
            EixoNota = $"{linha.Ano} · a diferença entre as barras é o crédito",
            Insight = creditoPct > 0m
                ? $"A cada R$ 100 de frete, R$ {Formatador.Numero(creditoPct)} voltam como crédito. O líquido fica em R$ {Formatador.Numero(100m - creditoPct)}."
                : "Neste cenário não há crédito: o líquido é o frete bruto.",

            Avisos = resposta.Avisos,
            Premissas = resposta.Premissas,
            AvisosTexto = Lista(resposta.Avisos),
            PremissasTexto = Lista(resposta.Premissas),
            Fonte = string.IsNullOrWhiteSpace(fonte) ? "Motores publicados pela Receita" : fonte,
            AtualizadoEm = DateTime.Now.ToString("HH:mm", cultura),
            Resumo = $"{consulta.UfOrigem} → {consulta.UfDestino} · {mesNome.ToLowerInvariant()} {linha.Ano} · {linha.Dias} dias",
        };
    }

    private static (RecomendacaoApi? Recomendacao, string Acao, string Selo) MapearRecomendacao(NorteResposta resposta)
    {
        var recomendacao = resposta.Recomendacoes.FirstOrDefault();
        if (recomendacao is null)
        {
            return (null, "MANTER", "PREMISSA");
        }

        var acao = recomendacao.Acao?.ToUpperInvariant() switch
        {
            "RENEGOCIAR" => "RENEGOCIE",
            "PAGAR_ATE" => "PAGUE ATÉ",
            "PROVISIONAR_CAIXA" => "PROVISIONE CAIXA",
            "TROCAR_REGIME" => "REVEJA O REGIME",
            "CONFERIR_DOCUMENTO" => "CONFIRA O DOCUMENTO",
            _ => "MANTENHA",
        };

        return (recomendacao, acao, RotuloCerteza(recomendacao.Certeza));
    }

    private static string RotuloCerteza(string? certeza) => certeza?.ToUpperInvariant() switch
    {
        "REFERENCIA" => "REFERÊNCIA",
        "PREMISSA" => "PREMISSA",
        "LEI" => "LEI",
        null or "" => "LEI",
        var outro => outro,
    };

    private static string SemPrefixoAcao(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        const string prefixo = "Ação: ";
        var limpo = texto.StartsWith(prefixo, StringComparison.Ordinal) ? texto[prefixo.Length..] : texto;
        return char.ToUpperInvariant(limpo[0]) + limpo[1..];
    }

    private static string PercentualSobre(decimal valor, decimal bruto) =>
        bruto <= 0m ? "0,00%" : Formatador.Percentual(Math.Round(valor / bruto * 100m, 2));

    private static string Lista(IReadOnlyList<string> itens) =>
        string.Join(Environment.NewLine + Environment.NewLine, itens.Select(item => "• " + item));

    private static string RotuloEixo(decimal valor)
    {
        if (valor >= 1000m)
        {
            return (valor / 1000m).ToString("0", Formatador.Brasil) + "k";
        }

        return valor.ToString("0", Formatador.Brasil);
    }

    private static string CulturaMes(int mes) => mes switch
    {
        1 => "Janeiro",
        2 => "Fevereiro",
        3 => "Março",
        4 => "Abril",
        5 => "Maio",
        6 => "Junho",
        7 => "Julho",
        8 => "Agosto",
        9 => "Setembro",
        10 => "Outubro",
        11 => "Novembro",
        _ => "Dezembro",
    };

    /// <summary>Retrato neutro do previewer do XAML, sem chamar os motores.</summary>
    public static NorteTela Vazia { get; } = new()
    {
        RotuloHero = "DIFERENÇA VS. HOJE",
        Selo = "PRÉVIA",
        DeltaSinal = "R$",
        DeltaInteiro = "0",
        DeltaCentavos = ",00",
        DeltaPercentual = "sem conexão com os motores",
        HojeTexto = "R$ 0,00",
        CenarioTexto = "R$ 0,00",
        DiasTexto = "22 dias úteis",
        MesAnoTexto = "—",
        BrutoTexto = "R$ 0,00",
        CreditoTexto = "R$ 0,00",
        CreditoPercentual = "0,00%",
        CreditoTotalTexto = "R$ 0,00",
        KpiCusto = "R$ 0,00",
        KpiCaixa = "R$ 0,00",
        KpiCredito = "R$ 0,00",
        FaixaTexto = "Sem conexão com os motores.",
        Insight = "A prévia do designer não chama os motores.",
        Fonte = "Prévia sem motores",
        AtualizadoEm = "--:--",
        Resumo = "SP → BA · 22 dias",
    };
}
