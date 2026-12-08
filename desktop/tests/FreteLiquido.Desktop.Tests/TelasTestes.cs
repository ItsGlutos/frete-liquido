using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.ViewModels;
using Xunit;

namespace FreteLiquido.Desktop.Testes;

public sealed class TelasTestes
{
    private static ConsultaNorte Consulta() => new(
        ValorFrete: 1_000m,
        Perfil: "REGIME_REGULAR",
        TipoOperacao: "B2B",
        UfOrigem: "SP",
        UfDestino: "BA",
        AnoAlvo: 2027,
        RegimePagadora: "NAO_CUMULATIVO",
        Mes: 12,
        Dias: 22);

    private static ReformaResposta Reforma() => new()
    {
        Anos = new List<AnoApi>
        {
            new() { Ano = 2026, Credito = 16_250m, PercentualCredito = 16.25m, CustoLiquido = 83_750m },
            new() { Ano = 2027, Credito = 15_500m, PercentualCredito = 15.50m, CustoLiquido = 84_500m },
            new() { Ano = 2029, Credito = 16_650m, PercentualCredito = 16.65m, CustoLiquido = 83_350m },
            new() { Ano = 2033, Credito = 27_000m, PercentualCredito = 27.00m, CustoLiquido = 73_000m },
        },
    };

    [Fact]
    public void HorizonteMontaMarcosECaixaPorCemMil()
    {
        var tela = HorizonteTela.Criar(Reforma(), null, Consulta());

        Assert.Equal("27,00", tela.CreditoGrande);
        Assert.Equal(4, tela.Marcos.Count);
        Assert.Contains("+10,75 p.p.", tela.DeltaPontos);
        Assert.Equal("R$ 83.750,00", tela.TabelaMarcos[0].Liquido);
        Assert.Equal("+R$ 750,00", tela.TabelaMarcos[1].Variacao);
        Assert.Equal("−R$ 10.750,00", tela.TabelaMarcos[3].Variacao);
        Assert.Contains("10.750,00", tela.Insight);
        Assert.True(tela.TemDeltas);
    }

    [Fact]
    public void HorizonteUsaPrecoTetoECertezaDoNorte()
    {
        var norte = new NorteResposta
        {
            Anos = new List<NorteAnoApi>
            {
                new()
                {
                    Ano = 2026,
                    Certeza = "LEI",
                    EhBaseline = true,
                    Delta = new DeltaApi { Custo = 0m, Caixa = 0m, Credito = 0m },
                    BreakEven = new BreakEvenApi { PrecoTeto = 1_000m },
                },
                new()
                {
                    Ano = 2027,
                    Certeza = "REFERENCIA",
                    Delta = new DeltaApi { Custo = 7.50m, Caixa = 0m, Credito = -7.50m },
                    BreakEven = new BreakEvenApi { PrecoTeto = 991.12m },
                },
            },
        };

        var tela = HorizonteTela.Criar(Reforma(), norte, Consulta());

        Assert.Equal("R$ 991,12", tela.TabelaDeltas[1].PrecoTeto);
        Assert.Equal("LEI", tela.TabelaDeltas[0].Certeza);
        Assert.Equal("REFERÊNCIA", tela.TabelaDeltas[1].Certeza);
        Assert.Equal("+R$ 7,50", tela.TabelaDeltas[1].DeltaCusto);
    }

    [Fact]
    public void ComparadorOrdenaPeloLiquidoECalculaADiaria()
    {
        var transportadoras = new List<TransportadoraConsulta>
        {
            new("Carreta dedicada", 885_500m, "REGIME_REGULAR"),
            new("Carreta hibrida", 829_840m, "SIMPLES_HIBRIDO"),
            new("Carreta parceira", 834_900m, "SIMPLES_DAS", 2.3591m, 0.0260m, "05"),
        };
        var resposta = new ComparacaoResposta
        {
            Ranking = new List<RankingApi>
            {
                new()
                {
                    Posicao = 1,
                    Nome = "Carreta dedicada",
                    Perfil = new PerfilApi { Curto = "Regime regular" },
                    ValorFrete = 885_500m,
                    PercentualCreditoTotal = 16.25m,
                    CustoTotal = 741_606.25m,
                },
                new()
                {
                    Posicao = 2,
                    Nome = "Carreta hibrida",
                    Perfil = new PerfilApi { Curto = "Simples híbrido" },
                    ValorFrete = 829_840m,
                    CustoTotal = 829_840m,
                    DiferencaParaMelhor = 88_233.75m,
                },
                new()
                {
                    Posicao = 3,
                    Nome = "Carreta parceira",
                    Perfil = new PerfilApi { Curto = "Simples/DAS" },
                    ValorFrete = 834_900m,
                    CustoTotal = 834_900m,
                    DiferencaParaMelhor = 93_293.75m,
                },
            },
            Vencedor = "Carreta dedicada",
        };

        var tela = ComparadorTela.Criar(resposta, transportadoras, "253 dias faturáveis em 2026 · SP → BA · B2B");

        Assert.Equal(3, tela.Linhas.Count);
        Assert.True(tela.Linhas[0].Melhor);
        Assert.Contains("R$ 3.500,00/dia", tela.Linhas[0].Detalhe);
        Assert.Contains("sem crédito no ano", tela.Linhas[1].Detalhe);
        Assert.Contains("+R$ 88.233,75", tela.Linhas[1].Diferenca);
        Assert.Contains("55.660,00", tela.Insight);
        Assert.Equal(885_500m, tela.Linhas[0].Maximo);
    }

    [Fact]
    public void ComparadorSemCreditoMantemOCustoNominal()
    {
        var transportadoras = new List<TransportadoraConsulta>
        {
            new("Carreta hibrida", 829_840m, "SIMPLES_HIBRIDO"),
            new("Carreta parceira", 834_900m, "SIMPLES_DAS", 2.3591m, 0.0260m, "05"),
        };
        var resposta = new ComparacaoResposta
        {
            Ranking = new List<RankingApi>
            {
                new() { Posicao = 1, Nome = "Carreta hibrida", ValorFrete = 829_840m, CustoTotal = 829_840m, Perfil = new PerfilApi { Curto = "Simples híbrido" } },
                new() { Posicao = 2, Nome = "Carreta parceira", ValorFrete = 834_900m, CustoTotal = 834_900m, DiferencaParaMelhor = 5_060m, Perfil = new PerfilApi { Curto = "Simples/DAS" } },
            },
        };

        var tela = ComparadorTela.Criar(resposta, transportadoras, "contexto");

        Assert.Equal("referência", tela.Linhas[0].Diferenca);
        Assert.Contains("menor bruto e o menor líquido", tela.Insight);
    }
}
