using System.Collections.ObjectModel;
using System.Text.Json;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;
using FreteLiquido.Desktop.Servicos;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>
/// A memória deixou de ser o recibo do /api/simular: agora ela é montada com a
/// própria resposta do Norte, que é a fonte do número na tela. O recibo mostra a
/// consulta enviada, a composição do crédito, a diferença vs. 2026, o preço-teto
/// e a proveniência de cada bloco.
/// </summary>
public sealed class MemoriaViewModel : ObservableObject
{
    private static readonly Premissa[] PremissasFixas =
    {
        new("Cronograma da LC 214/2025: CBS 8,50% e IBS 18,50% no regime pleno de 2033."),
        new("ICMS interestadual de 7,00% na rota até 2028, com redução de 1/9 ao ano a partir de 2029."),
        new("PIS/COFINS de 9,25% apenas até 2026 e somente para a pagadora não cumulativa."),
        new("Simples/DAS: alíquotas efetivas do PGDAS (CBS 2,3591% + IBS 0,0260%) a partir de 2027."),
        new("Cálculo de CBS/IBS apurado pelos motores publicados pela Receita (regime regular ou Simples Nacional)."),
    };

    private string _json = string.Empty;
    private string _fonte = "Norte · motor publicado pela Receita";
    private string _resumo = "Nenhum cenário calculado.";
    private string _ano = "—";
    private string _certeza = "—";
    private string _proveniencia = string.Empty;
    private string _atualizadoEm = string.Empty;
    private string _jsonNota = "Consulta e resposta do Norte, indentadas para auditoria.";
    private IReadOnlyList<Premissa> _premissas = PremissasFixas;
    private bool _temDados;

    public ObservableCollection<GrupoMemoria> Grupos { get; } = new();

    public ObservableCollection<AvisoTela> Avisos { get; } = new();

    public string Json
    {
        get => _json;
        private set => Definir(ref _json, value);
    }

    public string Fonte
    {
        get => _fonte;
        private set => Definir(ref _fonte, value);
    }

    public string Resumo
    {
        get => _resumo;
        private set => Definir(ref _resumo, value);
    }

    public string Ano
    {
        get => _ano;
        private set => Definir(ref _ano, value);
    }

    public string Certeza
    {
        get => _certeza;
        private set => Definir(ref _certeza, value);
    }

    public string Proveniencia
    {
        get => _proveniencia;
        private set => Definir(ref _proveniencia, value);
    }

    public string AtualizadoEm
    {
        get => _atualizadoEm;
        private set => Definir(ref _atualizadoEm, value);
    }

    public string JsonNota
    {
        get => _jsonNota;
        private set => Definir(ref _jsonNota, value);
    }

    public IReadOnlyList<Premissa> Premissas
    {
        get => _premissas;
        private set => Definir(ref _premissas, value);
    }

    public bool TemDados
    {
        get => _temDados;
        private set => Definir(ref _temDados, value);
    }

    public void Atualizar(ConsultaNorte consulta, NorteResposta resposta, string fonte = "Motores publicados pela Receita")
    {
        var linha = resposta.Anos.FirstOrDefault(a => a.Ano == resposta.AnoAlvo)
            ?? resposta.Anos.FirstOrDefault();

        if (linha is null)
        {
            return;
        }

        var baseline = resposta.Baseline;
        var detalhe = linha.DetalheCredito ?? baseline?.DetalheCredito;
        var delta = linha.Delta ?? new DeltaApi();
        var deltaAnual = linha.DeltaAnual;
        var breakEven = linha.BreakEven ?? resposta.BreakEven;
        var mes = resposta.Meses.FirstOrDefault(m => m.Mes == baseline?.Mes)?.Nome
            ?? NomeMes(consulta.Mes);
        var modalidade = Catalogo.Modalidade(consulta.Perfil);
        var pagadora = Catalogo.RegimeDaPagadora(consulta.RegimePagadora);

        Grupos.Clear();

        Grupos.Add(new GrupoMemoria("Cenário consultado", new[]
        {
            new LinhaMemoria("Cenário", "Valor do frete", "Preço nominal do período", Formatador.Moeda(consulta.ValorFrete), true),
            new LinhaMemoria("Cenário", "Rota", "Origem → destino", $"{consulta.UfOrigem} → {consulta.UfDestino}"),
            new LinhaMemoria("Cenário", "Competência", "Mês de referência do frete", $"{mes} de {linha.Ano}"),
            new LinhaMemoria("Cenário", "Transportador", modalidade.Fonte, modalidade.Rotulo),
            new LinhaMemoria("Cenário", "Operação", Catalogo.TiposOperacao.First(t => t.Id == consulta.TipoOperacao).Descricao, consulta.TipoOperacao),
            new LinhaMemoria("Cenário", "Crédito da empresa", pagadora.Descricao, pagadora.Rotulo),
            new LinhaMemoria("Cenário", "Dias faturáveis", "Base do preço mensal", $"{consulta.Dias} dias"),
        }));

        if (baseline is not null)
        {
            Grupos.Add(new GrupoMemoria("Base de comparação · 2026", new[]
            {
                new LinhaMemoria("Base", "Frete bruto", "Preço de hoje", Formatador.Moeda(baseline.Bruto)),
                new LinhaMemoria("Base", "Crédito aproveitável", "Crédito do frete hoje", Formatador.Moeda(baseline.CreditoAproveitavel)),
                new LinhaMemoria("Base", "Custo líquido", "O que sobra para o pagador", Formatador.Moeda(baseline.CustoLiq), true),
                new LinhaMemoria("Base", "Desembolso", "Caixa efetivamente pago", Formatador.Moeda(baseline.Desembolso)),
            }));
        }

        Grupos.Add(new GrupoMemoria($"Cenário {linha.Ano}", new[]
        {
            new LinhaMemoria("Alvo", "Frete bruto", "Preço do cenário", Formatador.Moeda(linha.Bruto)),
            new LinhaMemoria("Alvo", "Crédito aproveitável", $"{Formatador.Percentual(linha.CreditoPct)} do bruto", Formatador.Moeda(linha.CreditoAproveitavel), true),
            new LinhaMemoria("Alvo", "Custo líquido", "Bruto menos crédito", Formatador.Moeda(linha.CustoLiq), true),
            new LinhaMemoria("Alvo", "Desembolso", "Caixa efetivamente pago", Formatador.Moeda(linha.Desembolso)),
        }));

        Grupos.Add(new GrupoMemoria("Composição do crédito", new[]
        {
            new LinhaMemoria("Crédito", "ICMS", NotaParte(detalhe?.Icms), Formatador.Moeda(detalhe?.Icms?.Aproveitavel ?? 0m)),
            new LinhaMemoria("Crédito", "PIS/COFINS", NotaParte(detalhe?.PisCofins), Formatador.Moeda(detalhe?.PisCofins?.Aproveitavel ?? 0m)),
            new LinhaMemoria("Crédito", "CBS/IBS", NotaParte(detalhe?.CbsIbs), Formatador.Moeda(detalhe?.CbsIbs?.Aproveitavel ?? 0m)),
            new LinhaMemoria("Crédito", "Crédito total", detalhe?.Fonte ?? "Soma do crédito do cenário", Formatador.Moeda(linha.CreditoAproveitavel), true),
        }));

        Grupos.Add(new GrupoMemoria("Diferença vs. hoje", new[]
        {
            new LinhaMemoria("Diferença", "Δ Custo", "Custo líquido contra 2026", Formatador.VariacaoMoeda(delta.Custo), true),
            new LinhaMemoria("Diferença", "Δ Caixa", "Desembolso contra 2026", Formatador.VariacaoMoeda(delta.Caixa)),
            new LinhaMemoria("Diferença", "Δ Crédito", "Crédito contra 2026", Formatador.VariacaoMoeda(delta.Credito)),
            new LinhaMemoria("Diferença", "Δ Custo anual", "Impacto em doze meses", deltaAnual is null ? "—" : Formatador.VariacaoMoeda(deltaAnual.Custo)),
        }));

        var faixa = breakEven is null
            ? new[]
            {
                new LinhaMemoria("Preço-teto", "Preço-teto", "O motor não devolveu faixa para este cenário", "—"),
            }
            : new[]
            {
                new LinhaMemoria("Preço-teto", "Preço-teto", "Acima deste valor o cenário perde para hoje", breakEven.PrecoTeto is null ? "—" : Formatador.Moeda(breakEven.PrecoTeto.Value), true),
                new LinhaMemoria("Preço-teto", "Diária-teto", "Preço-teto dividido pelos dias", breakEven.DiariaTeto is null ? "—" : $"{Formatador.Moeda(breakEven.DiariaTeto.Value)}/dia"),
                new LinhaMemoria("Preço-teto", "Piso do transportador", breakEven.FontePiso ?? "Receita mínima do transportador", breakEven.PrecoPiso is null ? "—" : Formatador.Moeda(breakEven.PrecoPiso.Value)),
                new LinhaMemoria("Preço-teto", "Gap", "Piso acima do teto", breakEven.Gap is null ? "—" : Formatador.Moeda(breakEven.Gap.Value)),
            };
        Grupos.Add(new GrupoMemoria("Preço-teto e faixa", faixa));

        if (resposta.Anos.Count > 1)
        {
            Grupos.Add(new GrupoMemoria("Série anual do Norte", resposta.Anos.Select(ano =>
                new LinhaMemoria(
                    "Série",
                    ano.Ano.ToString(Formatador.Brasil),
                    $"crédito {Formatador.Moeda(ano.CreditoAproveitavel)} · Δ custo {Formatador.VariacaoMoeda(ano.Delta?.Custo ?? 0m)}",
                    Formatador.Moeda(ano.CustoLiq),
                    ano.Ano == linha.Ano)).ToArray()));
        }

        Avisos.Clear();
        foreach (var aviso in resposta.Avisos)
        {
            Avisos.Add(new AvisoTela(
                "!",
                "Aviso do motor",
                aviso,
                Paleta.MagmaSuave,
                Paleta.MagmaLinha,
                Paleta.Magma));
        }

        var premissas = PremissasFixas
            .Select(p => p.Texto)
            .Concat(resposta.Premissas)
            .Where(texto => !string.IsNullOrWhiteSpace(texto))
            .Distinct(StringComparer.Ordinal)
            .Select(texto => new Premissa(texto))
            .ToArray();
        Premissas = premissas.Length == 0 ? PremissasFixas : premissas;

        Resumo =
            $"{consulta.UfOrigem} → {consulta.UfDestino} · {mes.ToLowerInvariant()} de {linha.Ano} · " +
            $"{modalidade.Curto} · {linha.Dias} dias";
        Fonte = string.IsNullOrWhiteSpace(fonte) ? "Norte · motor publicado pela Receita" : fonte;
        Ano = linha.Ano.ToString(Formatador.Brasil);
        Certeza = RotuloCerteza(linha.Certeza);
        Proveniencia =
            $"POST /api/norte · baseline 2026 · " +
            $"piso: {(string.IsNullOrWhiteSpace(breakEven?.FontePiso) ? "motor" : breakEven.FontePiso)} · " +
            $"crédito: {(string.IsNullOrWhiteSpace(detalhe?.Fonte) ? "motor" : detalhe.Fonte)}";
        AtualizadoEm = DateTime.Now.ToString("HH:mm", Formatador.Brasil);
        JsonNota = "Consulta enviada e resposta do Norte conhecida pelo app, indentadas para auditoria.";
        Json = JsonSerializer.Serialize(
            new
            {
                fonte = "POST /api/norte",
                recebidoEm = DateTimeOffset.Now,
                consulta = new
                {
                    valorFrete = consulta.ValorFrete,
                    perfil = consulta.Perfil,
                    tipoOperacao = consulta.TipoOperacao,
                    ufOrigem = consulta.UfOrigem,
                    ufDestino = consulta.UfDestino,
                    anoAlvo = consulta.AnoAlvo,
                    regimePagadora = consulta.RegimePagadora,
                    mes = consulta.Mes,
                    dias = consulta.Dias,
                },
                resposta,
            },
            JsonDocumento.Opcoes);

        TemDados = true;
    }

    private static string NotaParte(CreditoParteApi? parte)
    {
        if (parte is null)
        {
            return "sem destaque no ano";
        }

        var nota = $"potencial {Formatador.Moeda(parte.Potencial)} · destaque {Formatador.Moeda(parte.Destaque)}";
        return parte.Limitado ? nota + " · limitado" : nota;
    }

    private static string RotuloCerteza(string? certeza) => certeza?.ToUpperInvariant() switch
    {
        "REFERENCIA" => "REFERÊNCIA",
        "PREMISSA" => "PREMISSA",
        "LEI" => "LEI",
        null or "" => "LEI",
        var outro => outro,
    };

    private static string NomeMes(int mes) => mes switch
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
}
