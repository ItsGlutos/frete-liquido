using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>
/// Comparador: três transportadoras no mesmo trecho, com diárias e regimes
/// diferentes. O ranking é por custo líquido total — nunca pelo preço nominal.
/// A chamada a /api/comparar é assíncrona e cancelável; o cenário é sempre o
/// ano-base de 2026, para a leitura "hoje" do design.
/// </summary>
public sealed class ComparadorViewModel : ObservableObject
{
    public const int DiasFaturaveis = ComparadorTela.DiasFaturaveis;
    public const int AnoComparador = 2026;

    private static readonly Carregador[] Carregadores =
    {
        new("Carreta dedicada", "REGIME_REGULAR", 3_500m),
        new("Carreta híbrida", "SIMPLES_HIBRIDO", 3_280m),
        new("Carreta parceira", "SIMPLES_DAS", 3_300m, 2.3591m, 0.0260m, "05"),
    };

    private readonly ComparadorApi? _comparador;
    private readonly ISimuladorFrete _simulador;
    private readonly Action<string> _navegar;

    private CancellationTokenSource? _cancelamento;
    private int _versao;
    private ConsultaNorte? _consulta;
    private ConsultaNorte? _ultimaConsulta;
    private ComparacaoResposta? _ultimaComparacao;
    private ComparadorTela _tela = ComparadorTela.Vazia;
    private bool _carregando;
    private bool _temErro;
    private bool _desatualizado;
    private string _mensagemErro = string.Empty;
    private string _detalheErro = string.Empty;

    public ComparadorViewModel(
        ComparadorApi? comparador,
        ISimuladorFrete simulador,
        Action<string> navegar)
    {
        _comparador = comparador;
        _simulador = simulador;
        _navegar = navegar;
        TentarNovamenteCommand = new AsyncRelayCommand(TentarNovamenteAsync);
        IrParaMemoriaCommand = new RelayCommand(() => _navegar(AbaNavegacao.Memoria));
    }

    public AsyncRelayCommand TentarNovamenteCommand { get; }

    public RelayCommand IrParaMemoriaCommand { get; }

    public ComparadorTela Tela
    {
        get => _tela;
        private set
        {
            if (Definir(ref _tela, value))
            {
                Notificar(nameof(TemDados), nameof(StatusTexto));
            }
        }
    }

    public bool TemDados => _tela.TemDados;

    public bool Carregando
    {
        get => _carregando;
        private set
        {
            if (Definir(ref _carregando, value))
            {
                Notificar(nameof(StatusTexto));
            }
        }
    }

    public bool TemErro
    {
        get => _temErro;
        private set
        {
            if (Definir(ref _temErro, value))
            {
                Notificar(nameof(StatusTexto));
            }
        }
    }

    public string MensagemErro
    {
        get => _mensagemErro;
        private set => Definir(ref _mensagemErro, value);
    }

    public string DetalheErro
    {
        get => _detalheErro;
        private set
        {
            if (Definir(ref _detalheErro, value))
            {
                Notificar(nameof(TemDetalheErro));
            }
        }
    }

    public bool TemDetalheErro => !string.IsNullOrWhiteSpace(_detalheErro);

    public bool Desatualizado
    {
        get => _desatualizado;
        private set
        {
            if (Definir(ref _desatualizado, value))
            {
                Notificar(nameof(StatusTexto));
            }
        }
    }

    public string StatusTexto
    {
        get
        {
            if (_carregando)
            {
                return "comparando…";
            }

            if (_temErro)
            {
                return _tela.TemDados ? "falha ao atualizar · último resultado mantido" : "sem comparação";
            }

            if (!_tela.TemDados)
            {
                return "aguardando o cenário";
            }

            return _desatualizado ? "resultado anterior" : "resultado atualizado";
        }
    }

    public void Atualizar(ConsultaNorte consulta)
    {
        _consulta = consulta;
        _ = Agendar(imediato: false);
    }

    /// <summary>Resposta do comparador somente se ainda corresponder ao cenário atual.</summary>
    public ComparacaoResposta? ComparacaoPara(ConsultaNorte consulta) =>
        _ultimaConsulta == consulta ? _ultimaComparacao : null;

    private Task TentarNovamenteAsync() => Agendar(imediato: true);

    private Task Agendar(bool imediato)
    {
        if (_consulta is null)
        {
            return Task.CompletedTask;
        }

        _cancelamento?.Cancel();
        _cancelamento = new CancellationTokenSource();
        var token = _cancelamento.Token;
        return ExecutarAsync(imediato, token);
    }

    private async Task ExecutarAsync(bool imediato, CancellationToken token)
    {
        var consulta = _consulta;
        if (consulta is null)
        {
            return;
        }

        var versao = ++_versao;
        MarcarDesatualizado();
        TemErro = false;
        MensagemErro = string.Empty;
        DetalheErro = string.Empty;
        Carregando = true;

        try
        {
            if (!imediato)
            {
                await Task.Delay(280, token);
            }

            token.ThrowIfCancellationRequested();

            if (_comparador is null)
            {
                AplicarDemonstracao(consulta);
                return;
            }

            var consultaApi = MontarConsulta(consulta);
            var resposta = await _comparador.ConsultarAsync(consultaApi, token);
            token.ThrowIfCancellationRequested();

            if (versao != _versao)
            {
                return;
            }

            if (resposta.Ranking.Count == 0)
            {
                throw new ApiException("O serviço não devolveu o ranking do comparador.", null, null);
            }

            Tela = ComparadorTela.Criar(resposta, consultaApi.Transportadoras, Contexto(consulta));
            _ultimaConsulta = consulta;
            _ultimaComparacao = resposta;
            Desatualizado = false;
        }
        catch (OperationCanceledException)
        {
            // Uma edição nova cancelou esta consulta; a próxima assume.
        }
        catch (Exception ex)
        {
            if (versao != _versao)
            {
                return;
            }

            TemErro = true;
            MensagemErro = "Não foi possível comparar as transportadoras.";
            DetalheErro = ex.Message;
            Desatualizado = true;
        }
        finally
        {
            if (versao == _versao)
            {
                Carregando = false;
            }
        }
    }

    private static ConsultaComparador MontarConsulta(ConsultaNorte consulta) => new(
        AnoComparador,
        consulta.TipoOperacao,
        consulta.RegimePagadora,
        consulta.UfOrigem,
        consulta.UfDestino,
        Carregadores
            .Select(c => new TransportadoraConsulta(
                c.Nome,
                c.Diaria * DiasFaturaveis,
                c.Perfil,
                c.AliquotaCbs,
                c.AliquotaIbs,
                c.Atividade))
            .ToArray());

    private static string Contexto(ConsultaNorte consulta) =>
        $"{DiasFaturaveis} dias faturáveis em {AnoComparador} · {consulta.UfOrigem} → {consulta.UfDestino} · {consulta.TipoOperacao}";

    private void AplicarDemonstracao(ConsultaNorte consulta)
    {
        var entrada = consulta.ParaEntrada();
        var consultaApi = MontarConsulta(consulta);
        var transportadoras = consultaApi.Transportadoras
            .Select(t => new TransportadoraEntrada(
                t.Nome,
                t.Perfil,
                entrada.ValorFrete > 0m ? t.Preco / entrada.ValorFrete : 0m))
            .ToArray();

        var avaliadas = _simulador.Comparar(entrada, transportadoras);
        var ranking = avaliadas
            .Select((t, indice) => new RankingApi
            {
                Posicao = indice + 1,
                Nome = t.Nome,
                Perfil = new PerfilApi { Id = t.ModalidadeId, Curto = t.Regime },
                ValorFrete = t.Preco,
                CreditoTotal = t.Credito,
                PercentualCreditoTotal = t.PercentualCredito,
                CustoTotal = t.CustoTotal,
                DiferencaParaMelhor = t.DiferencaParaMelhor,
            })
            .ToList();

        Tela = ComparadorTela.Criar(
            new ComparacaoResposta
            {
                Ranking = ranking,
                Vencedor = ranking.FirstOrDefault()?.Nome,
                Economia = ranking.Count > 1
                    ? ranking[^1].CustoTotal - ranking[0].CustoTotal
                    : 0m,
            },
            consultaApi.Transportadoras,
            Contexto(consulta));
        _ultimaConsulta = null;
        _ultimaComparacao = null;
        Desatualizado = false;
    }

    private void MarcarDesatualizado()
    {
        if (_tela.TemDados)
        {
            Desatualizado = true;
        }
    }

    private sealed record Carregador(
        string Nome,
        string Perfil,
        decimal Diaria,
        decimal? AliquotaCbs = null,
        decimal? AliquotaIbs = null,
        string? Atividade = null);
}
