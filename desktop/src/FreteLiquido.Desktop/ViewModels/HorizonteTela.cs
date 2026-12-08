using Avalonia.Media;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>Barra do gráfico de crédito efetivo por marco.</summary>
public sealed record BarraMarco(
    string Ano,
    string Percentual,
    double Altura,
    IBrush Fundo,
    bool Destaque);

/// <summary>Linha da tabela "O efeito no caixa", sempre por R$ 100 mil.</summary>
public sealed record LinhaMarco(
    string Ano,
    string Percentual,
    string Liquido,
    string Variacao,
    IBrush CorVariacao,
    bool Final);

/// <summary>Coluna do gráfico de diferença vs. hoje.</summary>
public sealed record BarraDelta(
    string Ano,
    string Valor,
    double Altura,
    IBrush Fundo,
    IBrush CorValor,
    bool Destaque);

/// <summary>Linha da tabela ano a ano do norte.</summary>
public sealed record LinhaDelta(
    string Ano,
    string DeltaCusto,
    string DeltaCaixa,
    string DeltaCredito,
    string PrecoTeto,
    string Certeza,
    IBrush CorAno,
    IBrush CorCusto,
    IBrush CertezaFundo,
    IBrush CertezaBorda,
    IBrush CertezaCor,
    bool Destaque);

/// <summary>
/// Retrato do Horizonte já formatado. A tela combina duas leituras do mesmo
/// cenário: a trajetória do crédito (reforma) e a diferença de custo ano a ano
/// no preço travado (norte).
/// </summary>
public sealed class HorizonteTela
{
    private const decimal BasePor100Mil = 100_000m;

    public static HorizonteTela Vazia { get; } = new()
    {
        CreditoGrande = "—",
        Kicker = "aguardando o cenário",
        DeltaPontos = string.Empty,
        Nota = "O horizonte aparece depois do primeiro cálculo do norte.",
        EixoSuperior = "30%",
        EixoMedio = "20%",
        EixoInferior = "10%",
    };

    public string CreditoGrande { get; init; } = string.Empty;

    public string PercentualSelo { get; init; } = "%";

    public string Kicker { get; init; } = string.Empty;

    public string DeltaPontos { get; init; } = string.Empty;

    public IBrush CorDelta { get; init; } = Paleta.Magma;

    public string Nota { get; init; } = string.Empty;

    public string EixoSuperior { get; init; } = string.Empty;

    public string EixoMedio { get; init; } = string.Empty;

    public string EixoInferior { get; init; } = string.Empty;

    public string EixoZero { get; init; } = "0";

    public IReadOnlyList<BarraMarco> Marcos { get; init; } = Array.Empty<BarraMarco>();

    public IReadOnlyList<LinhaMarco> TabelaMarcos { get; init; } = Array.Empty<LinhaMarco>();

    public IReadOnlyList<BarraDelta> Deltas { get; init; } = Array.Empty<BarraDelta>();

    public IReadOnlyList<LinhaDelta> TabelaDeltas { get; init; } = Array.Empty<LinhaDelta>();

    public bool TemDados => Marcos.Count > 0;

    public bool TemDeltas => Deltas.Count > 0;

    public string ContextoDelta { get; init; } = string.Empty;

    public string AvisoDeltas { get; init; } = string.Empty;

    public bool MostrarAvisoDeltas => !string.IsNullOrWhiteSpace(AvisoDeltas);

    public string Insight { get; init; } = string.Empty;

    public string Rodape { get; init; } =
        "Projeção pelos marcos da LC 214/2025 · valores por R$ 100 mil de frete";

    public string AtualizadoEm { get; init; } = string.Empty;

    public static HorizonteTela Criar(
        ReformaResposta resposta,
        NorteResposta? norte,
        ConsultaNorte consulta,
        bool demo = false)
    {
        var anos = resposta.Anos
            .Where(a => a.Ano >= 2026)
            .OrderBy(a => a.Ano)
            .Select(a => new AnoHorizonte(a.Ano, a.Credito, a.PercentualCredito, a.CustoLiquido))
            .ToArray();

        if (anos.Length == 0)
        {
            return Vazia;
        }

        var deltas = norte?.Anos
            .Where(a => a.Ano >= 2026)
            .OrderBy(a => a.Ano)
            .Select(a => new DeltaHorizonte(
                a.Ano,
                a.Delta?.Custo ?? 0m,
                a.Delta?.Caixa ?? 0m,
                a.Delta?.Credito ?? 0m,
                a.BreakEven?.PrecoTeto,
                a.Certeza ?? "REFERENCIA",
                a.Ano == consulta.AnoAlvo))
            .ToArray() ?? Array.Empty<DeltaHorizonte>();

        var norteFalhou = norte is null || deltas.Length == 0;
        if (deltas.Length == 0)
        {
            deltas = DerivarDeltas(anos, consulta);
        }

        return Montar(anos, deltas, consulta, demo, norteFalhou);
    }

    public static HorizonteTela CriarDemo(IReadOnlyList<AnoReforma> serie, ConsultaNorte consulta)
    {
        var anos = serie
            .Where(a => a.Ano >= 2026)
            .OrderBy(a => a.Ano)
            .Select(a => new AnoHorizonte(a.Ano, a.Credito, a.PercentualCredito, a.CustoLiquido))
            .ToArray();

        if (anos.Length == 0)
        {
            return Vazia;
        }

        return Montar(anos, DerivarDeltas(anos, consulta), consulta, demo: true, norteFalhou: false);
    }

    private static DeltaHorizonte[] DerivarDeltas(IReadOnlyList<AnoHorizonte> anos, ConsultaNorte consulta)
    {
        var baseAno = anos.FirstOrDefault(a => a.Ano == 2026) ?? anos[0];
        return anos.Select(a =>
        {
            var precoTeto = a.PercentualCredito < 100m && baseAno.CustoLiquido > 0m
                ? Math.Round(baseAno.CustoLiquido / (1m - a.PercentualCredito / 100m), 2, MidpointRounding.AwayFromZero)
                : (decimal?)null;
            return new DeltaHorizonte(
                a.Ano,
                a.CustoLiquido - baseAno.CustoLiquido,
                0m,
                a.Credito - baseAno.Credito,
                precoTeto,
                a.Ano <= 2026 ? "LEI" : "REFERENCIA",
                a.Ano == consulta.AnoAlvo);
        }).ToArray();
    }

    private static HorizonteTela Montar(
        IReadOnlyList<AnoHorizonte> anos,
        IReadOnlyList<DeltaHorizonte> deltas,
        ConsultaNorte consulta,
        bool demo,
        bool norteFalhou)
    {
        var inicio = anos.FirstOrDefault(a => a.Ano == 2026) ?? anos[0];
        var pleno = anos.FirstOrDefault(a => a.Ano == 2033) ?? anos[^1];
        var deltaPontos = pleno.PercentualCredito - inicio.PercentualCredito;
        var maxPercentual = Math.Max(5m, Math.Ceiling(anos.Max(a => a.PercentualCredito) / 5m) * 5m);
        if (maxPercentual <= 0m)
        {
            maxPercentual = 5m;
        }

        var marcosAnos = new[] { 2026, 2027, 2029, 2033 };
        var marcos = marcosAnos
            .Select(ano => anos.FirstOrDefault(a => a.Ano == ano))
            .Where(a => a is not null)
            .Select(a => a!)
            .Select(a => new BarraMarco(
                a.Ano.ToString(Formatador.Brasil),
                Formatador.Percentual(a.PercentualCredito),
                Math.Max(2d, (double)(a.PercentualCredito / maxPercentual) * 200d),
                a.Ano == 2026
                    ? Paleta.Branco
                    : a.Ano == 2033
                        ? Paleta.Magma
                        : Paleta.CinzaBarra,
                a.Ano == 2033))
            .ToArray();

        var liquidoBase = Por100Mil(inicio.PercentualCredito);
        var liquidoPleno = Por100Mil(pleno.PercentualCredito);

        var tabelaMarcos = new[] { 2026, 2027, 2029, 2033 }
            .Select(ano => anos.FirstOrDefault(a => a.Ano == ano))
            .Where(a => a is not null)
            .Select(a => a!)
            .Select(a =>
            {
                var liquido = Por100Mil(a.PercentualCredito);
                var variacao = liquido - liquidoBase;
                return new LinhaMarco(
                    a.Ano.ToString(Formatador.Brasil),
                    Formatador.Percentual(a.PercentualCredito),
                    Formatador.Moeda(liquido),
                    a.Ano == 2026 || Math.Abs(variacao) < 0.005m
                        ? "—"
                        : Formatador.VariacaoMoeda(variacao),
                    variacao > 0.004m
                        ? Paleta.Magma
                        : variacao < -0.004m
                            ? Paleta.Positivo
                            : Paleta.TextoFraco,
                    a.Ano == 2033);
            })
            .ToArray();

        var maxAbs = deltas.Count == 0 ? 0m : deltas.Max(d => Math.Abs(d.Custo));
        var barrasDelta = deltas.Select(d =>
        {
            var altura = d.Custo == 0m || maxAbs == 0m
                ? 0d
                : Math.Max(2d, (double)(Math.Abs(d.Custo) / maxAbs) * 110d);
            return new BarraDelta(
                d.Ano.ToString(Formatador.Brasil),
                d.Custo == 0m ? "R$ 0,00" : Formatador.VariacaoMoeda(d.Custo),
                altura,
                d.Custo < 0m ? Paleta.Positivo : d.Custo > 0m ? Paleta.Magma : Paleta.Linha,
                d.Custo < 0m ? Paleta.Positivo : d.Custo > 0m ? Paleta.Magma : Paleta.TextoFraco,
                d.Destaque);
        }).ToArray();

        var tabelaDeltas = deltas.Select(d =>
        {
            var (rotulo, fundo, borda, cor) = Certeza(d.Certeza);
            return new LinhaDelta(
                d.Ano.ToString(Formatador.Brasil),
                d.Custo == 0m ? "R$ 0,00" : Formatador.VariacaoMoeda(d.Custo),
                d.Caixa == 0m ? "R$ 0,00" : Formatador.VariacaoMoeda(d.Caixa),
                d.Credito == 0m ? "R$ 0,00" : Formatador.VariacaoMoeda(d.Credito),
                d.PrecoTeto is null ? "—" : Formatador.Moeda(d.PrecoTeto.Value),
                rotulo,
                d.Destaque ? Paleta.Magma : Paleta.Tinta,
                d.Custo < 0m ? Paleta.Positivo : d.Custo > 0m ? Paleta.Magma : Paleta.TextoFraco,
                fundo,
                borda,
                cor,
                d.Destaque);
        }).ToArray();

        var variacaoCusto = liquidoBase - liquidoPleno;
        var sentido = variacaoCusto > 0.004m
            ? "cai"
            : variacaoCusto < -0.004m
                ? "sobe"
                : "fica estável";
        var valor = variacaoCusto > 0.004m
            ? Formatador.Moeda(variacaoCusto)
            : variacaoCusto < -0.004m
                ? Formatador.Moeda(Math.Abs(variacaoCusto))
                : string.Empty;

        var insight = Math.Abs(variacaoCusto) < 0.005m
            ? $"O custo líquido fica estável a cada R$ 100 mil de frete entre {inicio.Ano} e {pleno.Ano}."
            : $"O custo líquido {sentido} {valor} a cada R$ 100 mil de frete entre {inicio.Ano} e {pleno.Ano} — " +
              "mas o custo absoluto só melhora se o valor do frete não subir na mesma proporção.";

        var deltaPontosTexto = Math.Abs(deltaPontos) < 0.005m
            ? "sem variação até o regime pleno"
            : $"{(deltaPontos > 0m ? "+" : "−")}{Math.Abs(deltaPontos).ToString("N2", Formatador.Brasil)} p.p. até o regime pleno";

        var aviso = demo
            ? "Prévia com dados de demonstração: a série vem do cronograma local, não dos motores."
            : norteFalhou
                ? "O norte não respondeu; a série anual foi reconstruída a partir da reforma."
                : string.Empty;

        return new HorizonteTela
        {
            CreditoGrande = pleno.PercentualCredito.ToString("N2", Formatador.Brasil),
            PercentualSelo = "%",
            Kicker = $"De {Formatador.Percentual(inicio.PercentualCredito)} para {Formatador.Percentual(pleno.PercentualCredito)}",
            DeltaPontos = deltaPontosTexto,
            CorDelta = deltaPontos >= 0m ? Paleta.Magma : Paleta.Positivo,
            Nota = Math.Abs(deltaPontos) < 0.005m
                ? "O crédito efetivo não muda neste cenário. O custo líquido acompanha o preço do frete."
                : deltaPontos > 0m
                    ? "O crédito efetivo cresce a cada marco. O custo líquido depende de como o frete acompanha essa transição."
                    : "O crédito efetivo cai neste regime. O custo líquido depende de como o frete acompanha essa transição.",
            EixoSuperior = $"{maxPercentual:0}%",
            EixoMedio = $"{Math.Round(maxPercentual * 2m / 3m):0}%",
            EixoInferior = $"{Math.Round(maxPercentual / 3m):0}%",
            EixoZero = "0",
            Marcos = marcos,
            TabelaMarcos = tabelaMarcos,
            Deltas = barrasDelta,
            TabelaDeltas = tabelaDeltas,
            ContextoDelta = $"preço travado · {consulta.UfOrigem} → {consulta.UfDestino}",
            AvisoDeltas = aviso,
            Insight = insight,
            AtualizadoEm = $"Atualizado em {DateTime.Now.ToString("dd/MM/yyyy 'às' HH:mm", Formatador.Brasil)}",
        };
    }

    private static decimal Por100Mil(decimal percentualCredito) =>
        BasePor100Mil - percentualCredito * 1_000m;

    private static (string Rotulo, IBrush Fundo, IBrush Borda, IBrush Cor) Certeza(string? certeza) =>
        certeza?.ToUpperInvariant() switch
        {
            "LEI" => ("LEI", Paleta.PositivoSuave, Paleta.Positivo, Paleta.Positivo),
            "PREMISSA" => ("PREMISSA", Paleta.Superficie, Paleta.Linha, Paleta.Texto),
            _ => ("REFERÊNCIA", Paleta.MagmaSuave, Paleta.MagmaLinha, Paleta.Magma),
        };

    private sealed record AnoHorizonte(
        int Ano,
        decimal Credito,
        decimal PercentualCredito,
        decimal CustoLiquido);

    private sealed record DeltaHorizonte(
        int Ano,
        decimal Custo,
        decimal Caixa,
        decimal Credito,
        decimal? PrecoTeto,
        string Certeza,
        bool Destaque);
}
