namespace FreteLiquido.Desktop.Api;

/// <summary>Resposta de GET /api/saude.</summary>
public sealed class SaudeResposta
{
    public bool Ok { get; init; }
    public MotorSaude? Motor { get; init; }
    public MotorSaude? MotorSimples { get; init; }
}

public sealed class MotorSaude
{
    public bool Online { get; init; }
    public string? Url { get; init; }
    public string? Versao { get; init; }
    public string? BaseDados { get; init; }
    public string? Erro { get; init; }
}

/// <summary>Resposta de POST /api/simular.</summary>
public sealed class SimulacaoResposta
{
    public EntradaApi? Entrada { get; init; }
    public MotorApi? Motor { get; init; }
    public ResultadoApi? Resultado { get; init; }
    public List<MemoriaApi> Memoria { get; init; } = new();
    public List<string> Premissas { get; init; } = new();
    public List<AvisoApi> Avisos { get; init; } = new();
}

public sealed class EntradaApi
{
    public decimal ValorFrete { get; init; }
    public int Ano { get; init; }
    public PerfilApi? Perfil { get; init; }
    public string? TipoOperacao { get; init; }
    public string? UfOrigem { get; init; }
    public string? UfDestino { get; init; }
    public string? Rota { get; init; }
}

public sealed class PerfilApi
{
    public string? Id { get; init; }
    public string? Rotulo { get; init; }
    public string? Curto { get; init; }
    public bool Estimativa { get; init; }
    public string? FonteCredito { get; init; }
}

public sealed class MotorApi
{
    public string? Fonte { get; init; }
    public string? Nome { get; init; }
    public string? Url { get; init; }
    public int Status { get; init; }
    public string? Versao { get; init; }
    public string? BaseDados { get; init; }
    public string? TextoBruto { get; init; }
    public decimal Destaque { get; init; }
    public decimal PercentualDestaque { get; init; }
    public string? AvisoSimulado { get; init; }
    public bool CalculoSimulado { get; init; }
}

public sealed class ResultadoApi
{
    public decimal Credito { get; init; }
    public decimal CreditoCbsIbs { get; init; }
    public CreditoAntigosApi? CreditoAntigos { get; init; }
    public decimal CreditoTotal { get; init; }
    public decimal PercentualCreditoTotal { get; init; }
    public decimal PercentualCreditoCbsIbs { get; init; }
    public decimal CustoTotal { get; init; }
    public decimal PercentualCustoTotal { get; init; }
    public decimal PercentualCredito { get; init; }
    public decimal CustoLiquido { get; init; }
    public decimal CustoLiquidoCbsIbs { get; init; }
    public decimal CreditoPerdido { get; init; }
}

public sealed class CreditoAntigosApi
{
    public decimal Icms { get; init; }
    public decimal PisCofins { get; init; }
    public decimal Total { get; init; }
    public string? Fonte { get; init; }
}

public sealed class MemoriaApi
{
    public string? Rotulo { get; init; }
    public string? Valor { get; init; }
    public string? Nota { get; init; }
    public bool Destaque { get; init; }
}

public sealed class AvisoApi
{
    public string? Nivel { get; init; }
    public string? Titulo { get; init; }
    public string? Texto { get; init; }
}

/// <summary>Resposta de POST /api/reforma.</summary>
public sealed class ReformaResposta
{
    public EntradaApi? Entrada { get; init; }
    public List<AnoApi> Anos { get; init; } = new();
    public List<string> Premissas { get; init; } = new();
}

public sealed class AnoApi
{
    public int Ano { get; init; }
    public string? Fase { get; init; }
    public string? Rotulo { get; init; }
    public decimal ValorFrete { get; init; }
    public AntigosApi? Antigos { get; init; }
    public decimal CbsIbs { get; init; }
    public decimal Carga { get; init; }
    public decimal PercentualCarga { get; init; }
    public decimal Credito { get; init; }
    public decimal CreditoCbsIbs { get; init; }
    public CreditoAntigosApi? CreditoAntigos { get; init; }
    public decimal PercentualCredito { get; init; }
    public decimal CustoLiquido { get; init; }
    public bool Disponivel { get; init; }
    public string? Fonte { get; init; }
    public string? Observacao { get; init; }
}

public sealed class AntigosApi
{
    public decimal Icms { get; init; }
    public decimal Pis { get; init; }
    public decimal Cofins { get; init; }
    public decimal Iss { get; init; }
    public decimal Total { get; init; }
}

/// <summary>Resposta de POST /api/comparar.</summary>
public sealed class ComparacaoResposta
{
    public List<RankingApi> Ranking { get; init; } = new();
    public string? Vencedor { get; init; }
    public decimal Economia { get; init; }
    public string? Resumo { get; init; }
}

public sealed class RankingApi
{
    public int Posicao { get; init; }
    public string? Nome { get; init; }
    public PerfilApi? Perfil { get; init; }
    public decimal ValorFrete { get; init; }
    public decimal Credito { get; init; }
    public decimal PercentualCredito { get; init; }
    public decimal CreditoTotal { get; init; }
    public decimal PercentualCreditoTotal { get; init; }
    public decimal CustoTotal { get; init; }
    public decimal CustoLiquido { get; init; }
    public decimal DiferencaParaMelhor { get; init; }
}

/// <summary>Resposta de POST /api/norte.</summary>
public sealed class NorteResposta
{
    public BaselineApi? Baseline { get; init; }
    public List<NorteAnoApi> Anos { get; init; } = new();
    public List<NorteMesApi> Meses { get; init; } = new();
    public int AnoMensal { get; init; }
    public int AnoAlvo { get; init; }
    public BreakEvenApi? BreakEven { get; init; }
    public List<RecomendacaoApi> Recomendacoes { get; init; } = new();
    public List<string> Avisos { get; init; } = new();
    public List<string> Premissas { get; init; } = new();
}

public sealed class BaselineApi
{
    public int Ano { get; init; }
    public int Mes { get; init; }
    public int Dias { get; init; }
    public decimal Diaria { get; init; }
    public decimal Bruto { get; init; }
    public decimal CustoLiq { get; init; }
    public decimal Desembolso { get; init; }
    public decimal CreditoAproveitavel { get; init; }
    public decimal CreditoPct { get; init; }
    public DetalheCreditoApi? DetalheCredito { get; init; }
}

public sealed class DetalheCreditoApi
{
    public CreditoParteApi? Icms { get; init; }
    public CreditoParteApi? PisCofins { get; init; }
    public CreditoParteApi? CbsIbs { get; init; }
    public string? Fonte { get; init; }
}

public sealed class CreditoParteApi
{
    public decimal Potencial { get; init; }
    public decimal Destaque { get; init; }
    public decimal Aproveitavel { get; init; }
    public bool Limitado { get; init; }
}

public sealed class NorteAnoApi
{
    public int Ano { get; init; }
    public decimal Bruto { get; init; }
    public decimal CustoLiq { get; init; }
    public decimal Desembolso { get; init; }
    public decimal CreditoAproveitavel { get; init; }
    public decimal CreditoPct { get; init; }
    public int Dias { get; init; }
    public int DiasCalendario { get; init; }
    public string? Certeza { get; init; }
    public bool EhBaseline { get; init; }
    public DeltaApi? Delta { get; init; }
    public DeltaApi? DeltaAnual { get; init; }
    public BreakEvenApi? BreakEven { get; init; }
    public DetalheCreditoApi? DetalheCredito { get; init; }
}

public sealed class DeltaApi
{
    public decimal Custo { get; init; }
    public decimal Caixa { get; init; }
    public decimal Credito { get; init; }
    public decimal? CustoPct { get; init; }
    public decimal? CreditoPct { get; init; }
    public decimal? CaixaPct { get; init; }
}

public sealed class NorteMesApi
{
    public int Mes { get; init; }
    public string? Nome { get; init; }
    public string? Curto { get; init; }
    public decimal Bruto { get; init; }
    public decimal CustoLiq { get; init; }
    public decimal CreditoAproveitavel { get; init; }
    public decimal CreditoPct { get; init; }
    public bool EhBaseline { get; init; }
    public DeltaApi? Delta { get; init; }
}

public sealed class BreakEvenApi
{
    public int Ano { get; init; }
    public decimal Bruto { get; init; }
    public decimal CustoBase { get; init; }
    public decimal? PrecoTeto { get; init; }
    public decimal? DiariaTeto { get; init; }
    public decimal? VariacaoPct { get; init; }
    public decimal? PrecoPiso { get; init; }
    public decimal? Gap { get; init; }
    public string? FontePiso { get; init; }
    public string? Data { get; init; }
    public TransportadorApi? Transportador { get; init; }
}

public sealed class TransportadorApi
{
    public decimal Hoje { get; init; }
    public decimal Ano { get; init; }
    public decimal Variacao { get; init; }
}

public sealed class RecomendacaoApi
{
    public string? Id { get; init; }
    public string? Acao { get; init; }
    public string? Texto { get; init; }
    public decimal? Valor { get; init; }
    public decimal? Diaria { get; init; }
    public string? Data { get; init; }
    public decimal ImpactoAnual { get; init; }
    public string? Condicao { get; init; }
    public string? Certeza { get; init; }
}
