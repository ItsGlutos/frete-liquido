using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Modelos;
using FreteLiquido.Desktop.Servicos;
using FreteLiquido.Desktop.ViewModels;
using Xunit;

namespace FreteLiquido.Desktop.Testes;

public sealed class ArquivosTestes
{
    private static Cenario Cenario() => new(
        "SP → BA · 2027",
        1_000m,
        "REGIME_REGULAR",
        "B2B",
        "SP",
        "BA",
        2027,
        "NAO_CUMULATIVO",
        12,
        22);

    private static ConsultaNorte Consulta() => Cenario().ParaConsulta();

    private static NorteResposta Norte() => new()
    {
        Baseline = new BaselineApi
        {
            Ano = 2026,
            Mes = 12,
            Dias = 22,
            Bruto = 1_000m,
            CustoLiq = 837.50m,
            Desembolso = 1_000m,
            CreditoAproveitavel = 162.50m,
            CreditoPct = 16.25m,
            DetalheCredito = new DetalheCreditoApi
            {
                Icms = new CreditoParteApi { Potencial = 70m, Destaque = 70m, Aproveitavel = 70m },
                PisCofins = new CreditoParteApi { Potencial = 92.50m, Destaque = 92.50m, Aproveitavel = 92.50m },
                CbsIbs = new CreditoParteApi { Potencial = 0m, Destaque = 0m, Aproveitavel = 0m },
                Fonte = "Destaque do CT-e",
            },
        },
        AnoAlvo = 2027,
        Anos = new List<NorteAnoApi>
        {
            new()
            {
                Ano = 2026,
                Bruto = 1_000m,
                CustoLiq = 837.50m,
                Desembolso = 1_000m,
                CreditoAproveitavel = 162.50m,
                CreditoPct = 16.25m,
                Dias = 22,
                Certeza = "LEI",
                EhBaseline = true,
                Delta = new DeltaApi(),
            },
            new()
            {
                Ano = 2027,
                Bruto = 1_000m,
                CustoLiq = 845m,
                Desembolso = 1_000m,
                CreditoAproveitavel = 155m,
                CreditoPct = 15.50m,
                Dias = 22,
                Certeza = "REFERENCIA",
                Delta = new DeltaApi { Custo = 7.50m, Caixa = 0m, Credito = -7.50m },
                DeltaAnual = new DeltaApi { Custo = 90m },
                BreakEven = new BreakEvenApi
                {
                    PrecoTeto = 991.12m,
                    DiariaTeto = 45.05m,
                    PrecoPiso = 850m,
                    Gap = 141.12m,
                    FontePiso = "Planilha do transportador",
                },
                DetalheCredito = new DetalheCreditoApi
                {
                    Icms = new CreditoParteApi { Potencial = 70m, Destaque = 70m, Aproveitavel = 70m },
                    PisCofins = new CreditoParteApi { Potencial = 0m, Destaque = 0m, Aproveitavel = 0m },
                    CbsIbs = new CreditoParteApi { Potencial = 85m, Destaque = 85m, Aproveitavel = 85m },
                    Fonte = "Motor oficial",
                },
            },
        },
        Meses = new List<NorteMesApi>
        {
            new() { Mes = 12, Nome = "Dezembro", Curto = "Dez", Bruto = 1_000m, CustoLiq = 845m },
        },
        BreakEven = new BreakEvenApi { PrecoTeto = 991.12m, FontePiso = "Planilha do transportador" },
        Avisos = new List<string> { "O crédito de PIS/COFINS termina em 2026." },
        Premissas = new List<string> { "Cenário de preço travado." },
    };

    [Fact]
    public void CenarioFazIdaEVoltaSemPerderCampos()
    {
        var original = Cenario();
        var json = ServicoCenarios.Serializar(original, "0.5.0", DateTimeOffset.Parse("2026-12-08T15:00:00-03:00"));
        var lido = ServicoCenarios.Ler(json);

        Assert.Equal(original, lido);
        Assert.Contains("\"formato\": \"frete-liquido.cenario\"", json);
        Assert.Contains("\"valorFrete\": 1000", json);
        Assert.DoesNotContain("\"resumo\"", json);
    }

    [Fact]
    public void CenarioRejeitaJsonQueNaoEdoiFreteLiquido()
    {
        var ok = ServicoCenarios.TentarLer(
            "{\"formato\":\"outro\",\"versao\":1}",
            out var cenario,
            out var erro);

        Assert.False(ok);
        Assert.Null(cenario);
        Assert.Contains("não é um cenário", erro);
    }

    [Fact]
    public void CenarioRejeitaValorInvalido()
    {
        var invalido = Cenario() with { ValorFrete = 0m };

        var ex = Assert.Throws<CenarioInvalidoException>(() => ServicoCenarios.Validar(invalido));

        Assert.Contains("maior que zero", ex.Message);
    }

    [Fact]
    public void ExportacaoPreservaCenarioENorte()
    {
        var relatorio = ServicoExportacao.Criar(
            Cenario(),
            "0.5.0",
            Norte(),
            null,
            null,
            DateTimeOffset.Parse("2026-12-08T15:00:00-03:00"));

        var json = ServicoExportacao.Serializar(relatorio);

        Assert.Contains("\"formato\": \"frete-liquido.relatorio\"", json);
        Assert.Contains("\"norte\"", json);
        Assert.Contains("\"baseline\"", json);
        Assert.Contains("\"nome\": \"SP → BA · 2027\"", json);
        Assert.Contains("\"versao\": \"0.5.0\"", json);
    }

    [Fact]
    public void MemoriaMontaReciboComComposicaoEProveniencia()
    {
        var memoria = new MemoriaViewModel();
        memoria.Atualizar(Consulta(), Norte());

        Assert.True(memoria.TemDados);
        Assert.Equal("REFERÊNCIA", memoria.Certeza);
        Assert.Contains("SP → BA", memoria.Resumo);
        Assert.Contains("POST /api/norte", memoria.Proveniencia);
        Assert.Contains("dezembro de 2027", memoria.Resumo);
        Assert.Contains(memoria.Grupos, g => g.Titulo == "Composição do crédito");
        Assert.Contains(memoria.Grupos, g => g.Titulo == "Preço-teto e faixa");
        Assert.Contains(memoria.Grupos, g => g.Titulo == "Série anual do Norte");
        Assert.Contains(memoria.Avisos, a => a.Texto.Contains("PIS/COFINS"));
        Assert.Contains(memoria.Premissas, p => p.Texto.Contains("preço travado"));
        Assert.Contains("\"consulta\"", memoria.Json);
        Assert.Contains("\"fonte\": \"POST /api/norte\"", memoria.Json);
    }

    [Fact]
    public void CalculadoraLeEaplicaCenario()
    {
        var calculadora = new CalculadoraViewModel(null, _ => { });

        Assert.True(calculadora.TentarObterCenario(out var atual, out _));
        Assert.Equal("SP → BA · 2027", atual!.Nome);

        var novo = atual with
        {
            ValorFrete = 2_500m,
            Perfil = "SIMPLES_DAS",
            Ano = 2033,
            UfDestino = "PE",
        };

        calculadora.AplicarCenario(novo);

        Assert.Equal("2.500,00", calculadora.ValorFreteTexto);
        Assert.True(calculadora.EhSimples);
        Assert.Equal("SIMPLES_DAS", calculadora.ModalidadeSelecionada?.Id);
        Assert.Equal("PE", calculadora.UfDestino?.Sigla);
        Assert.Equal(2033, calculadora.AnoSelecionado?.Ano);
    }

    [Fact]
    public void InstanciaUnicaSinalizaAInstanciaPrincipal()
    {
        var identificador = Guid.NewGuid().ToString("N");
        using var principal = new InstanciaUnica(identificador);
        using var segunda = new InstanciaUnica(identificador);

        Assert.True(principal.EhPrincipal);
        Assert.False(segunda.EhPrincipal);

        using var sinal = new ManualResetEventSlim();
        principal.IniciarEscuta(() => sinal.Set());
        Assert.True(segunda.SinalizarExistente());
        Assert.True(sinal.Wait(TimeSpan.FromSeconds(5)));
    }
}
