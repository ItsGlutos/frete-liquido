using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>
/// Horizonte: a trajetória do crédito na reforma e a diferença de custo ano a
/// ano no preço travado. A tela combina /api/reforma (marcos e caixa) com
/// /api/norte (ΔCusto, ΔCaixa, ΔCrédito, preço-teto e certeza) em paralelo.
/// Cada novo cenário cancela a consulta anterior; só a última resposta entra.
/// </summary>
public sealed class HorizonteViewModel : ObservableObject
{
    private readonly ReformaApi? _reforma;
    private readonly NorteApi? _norte;
    private readonly ISimuladorFrete _simulador;

    private CancellationTokenSource? _cancelamento;
    private int _versao;
    private ConsultaNorte? _consulta;
    private ConsultaNorte? _ultimaConsulta;
    private ReformaResposta? _ultimaReforma;
    private HorizonteTela _tela = HorizonteTela.Vazia;
    private bool _carregando;
    private bool _temErro;
    private bool _desatualizado;
    private string _mensagemErro = string.Empty;
    private string _detalheErro = string.Empty;

    public HorizonteViewModel(ReformaApi? reforma, NorteApi? norte, ISimuladorFrete simulador)
    {
        _reforma = reforma;
        _norte = norte;
        _simulador = simulador;
        TentarNovamenteCommand = new AsyncRelayCommand(TentarNovamenteAsync);
    }

    public AsyncRelayCommand TentarNovamenteCommand { get; }

    public HorizonteTela Tela
    {
        get => _tela;
        private set
        {
            if (Definir(ref _tela, value))
            {
                Notificar(nameof(TemDados), nameof(TemDeltas), nameof(StatusTexto));
            }
        }
    }

    public bool TemDados => _tela.TemDados;

    public bool TemDeltas => _tela.TemDeltas;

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
                return "calculando…";
            }

            if (_temErro)
            {
                return _tela.TemDados ? "falha ao atualizar · último resultado mantido" : "sem resultado";
            }

            if (!_tela.TemDados)
            {
                return "aguardando o cenário";
            }

            return _desatualizado ? "resultado anterior" : "resultado atualizado";
        }
    }

    /// <summary>Novo cenário veio da Norte; agenda uma consulta com debounce.</summary>
    public void Atualizar(ConsultaNorte consulta)
    {
        _consulta = consulta;
        _ = Agendar(imediato: false);
    }

    /// <summary>Resposta da reforma somente se ainda corresponder ao cenário atual.</summary>
    public ReformaResposta? ReformaPara(ConsultaNorte consulta) =>
        _ultimaConsulta == consulta ? _ultimaReforma : null;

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

            if (_reforma is null)
            {
                AplicarDemonstracao(consulta);
                return;
            }

            var consultaReforma = ConsultaReforma.De(consulta, 100_000m);
            var tarefaReforma = _reforma.ConsultarAsync(consultaReforma, token);
            var tarefaNorte = ConsultarNorteSeguroAsync(consulta, token);

            var reforma = await tarefaReforma;
            var norte = await tarefaNorte;
            token.ThrowIfCancellationRequested();

            if (versao != _versao)
            {
                return;
            }

            Tela = HorizonteTela.Criar(reforma, norte, consulta);
            _ultimaConsulta = consulta;
            _ultimaReforma = reforma;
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
            MensagemErro = "Não foi possível atualizar o horizonte.";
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

    private async Task<NorteResposta?> ConsultarNorteSeguroAsync(ConsultaNorte consulta, CancellationToken token)
    {
        if (_norte is null)
        {
            return null;
        }

        try
        {
            return await _norte.ConsultarAsync(consulta, token);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            // O crédito e o caixa por R$ 100 mil continuam válidos; a série de
            // diferenças é reconstruída a partir da reforma quando o norte falha.
            return null;
        }
    }

    private void AplicarDemonstracao(ConsultaNorte consulta)
    {
        var serie = _simulador.Serie(consulta.ParaEntrada());
        _ultimaConsulta = null;
        _ultimaReforma = null;
        Tela = HorizonteTela.CriarDemo(serie, consulta);
        Desatualizado = false;
    }

    private void MarcarDesatualizado()
    {
        if (_tela.TemDados)
        {
            Desatualizado = true;
        }
    }
}
