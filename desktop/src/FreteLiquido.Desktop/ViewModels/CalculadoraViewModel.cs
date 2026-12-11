using System.Collections.ObjectModel;
using System.Windows.Input;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;
using FreteLiquido.Desktop.Modelos;
using FreteLiquido.Desktop.Servicos;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>
/// Tela Norte: o formulário e a diferença vs. hoje. Cada alteração agenda uma
/// chamada com debounce; a resposta anterior é cancelada e só a última entra na
/// tela. Enquanto a nova conta não chega, o resultado antigo continua visível
/// com o aviso de que está desatualizado.
/// </summary>
public sealed class CalculadoraViewModel : ObservableObject
{
    private readonly NorteApi? _norte;
    private readonly Action<string> _navegar;
    private readonly Action<ConsultaNorte, NorteResposta?>? _aoCalcular;
    private readonly string _fonte;

    private CancellationTokenSource? _cancelamento;
    private NorteTela? _tela;
    private bool _carregando;
    private bool _temErro;
    private string _mensagemErro = string.Empty;
    private string _detalheErro = string.Empty;
    private bool _desatualizado;

    private string _valorFreteTexto = "1.000,00";
    private string? _erroValor;
    private bool _ehSimples;
    private ModalidadeOpcao? _modalidadeSelecionada;
    private bool _ehB2B = true;
    private UfOpcao? _ufOrigem;
    private UfOpcao? _ufDestino;
    private AnoOpcao? _anoSelecionado;
    private RegimePagadoraOpcao? _pagadora;
    private int _mes = DateTime.Now.Month;
    private int _dias = 22;

    public CalculadoraViewModel(
        NorteApi? norte,
        Action<string> navegar,
        Action<ConsultaNorte, NorteResposta?>? aoCalcular = null,
        string fonte = "Motores publicados pela Receita")
    {
        _norte = norte;
        _navegar = navegar;
        _aoCalcular = aoCalcular;
        _fonte = fonte;

        Regimes = Catalogo.Regimes;
        Ufs = Catalogo.Ufs;
        Anos = Catalogo.Anos;
        RegimesPagadora = Catalogo.RegimesPagadora;

        _ufOrigem = Ufs.First(u => u.Sigla == "SP");
        _ufDestino = Ufs.First(u => u.Sigla == "BA");
        _anoSelecionado = Anos.First(a => a.Ano == 2027);
        _pagadora = RegimesPagadora[0];

        AtualizarModalidades(inicial: true);

        CalcularCommand = new AsyncRelayCommand(RecalcularAgoraAsync);
        TentarNovamenteCommand = new AsyncRelayCommand(RecalcularAgoraAsync);
        RestaurarCommand = new RelayCommand(Restaurar);
        IrParaMemoriaCommand = new RelayCommand(() => _navegar(AbaNavegacao.Memoria));
        IrParaHorizonteCommand = new RelayCommand(() => _navegar(AbaNavegacao.Horizonte));

        AgendarRecalculo(imediato: true);
    }

    public IReadOnlyList<RegimeOpcao> Regimes { get; }

    public IReadOnlyList<UfOpcao> Ufs { get; }

    public IReadOnlyList<AnoOpcao> Anos { get; }

    public IReadOnlyList<RegimePagadoraOpcao> RegimesPagadora { get; }

    public ObservableCollection<ModalidadeOpcao> Modalidades { get; } = new();

    public AsyncRelayCommand CalcularCommand { get; }

    public AsyncRelayCommand TentarNovamenteCommand { get; }

    public RelayCommand RestaurarCommand { get; }

    public RelayCommand IrParaMemoriaCommand { get; }

    public RelayCommand IrParaHorizonteCommand { get; }

    /// <summary>Comandos de arquivo injetados pela janela; previewer/testes ficam sem eles.</summary>
    public ICommand? AbrirCenarioCommand { get; set; }

    public ICommand? SalvarCenarioCommand { get; set; }

    public ICommand? ExportarRelatorioCommand { get; set; }

    /// <summary>Último retrato do norte; null até a primeira resposta.</summary>
    public NorteTela? Tela
    {
        get => _tela;
        private set
        {
            if (Definir(ref _tela, value))
            {
                Notificar(nameof(TemResultado), nameof(MostrarRecomendacao), nameof(Resumo), nameof(StatusTexto));
            }
        }
    }

    public bool TemResultado => _tela is not null;

    public bool MostrarRecomendacao => _tela?.TemRecomendacao == true;

    /// <summary>Última consulta efetivamente aplicada; usada para exportar só dados coerentes.</summary>
    public ConsultaNorte? UltimaConsulta { get; private set; }

    /// <summary>Resposta que gerou a tela atual; null na prévia sem motores.</summary>
    public NorteResposta? UltimaResposta { get; private set; }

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
        private set => Definir(ref _detalheErro, value);
    }

    /// <summary>Verdadeiro quando o resultado na tela é de uma consulta anterior.</summary>
    public bool Desatualizado
    {
        get => _desatualizado;
        private set
        {
            if (Definir(ref _desatualizado, value))
            {
                Notificar(nameof(TemAvisoDesatualizado));
            }
        }
    }

    public bool TemAvisoDesatualizado => _desatualizado;

    public string Resumo => _tela?.Resumo ?? "SP → BA · 22 dias";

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
                return _tela is null ? "sem resultado" : "falha ao atualizar · último resultado mantido";
            }

            return _tela is null
                ? "aguardando o motor"
                : $"resultado atualizado às {_tela.AtualizadoEm}";
        }
    }

    public string ValorFreteTexto
    {
        get => _valorFreteTexto;
        set
        {
            if (Definir(ref _valorFreteTexto, value))
            {
                if (Formatador.TentarLerValor(value, out var valor) && valor > 0m)
                {
                    ErroValor = null;
                    AgendarRecalculo();
                }
                else
                {
                    ErroValor = "Informe um valor de frete maior que zero.";
                    _cancelamento?.Cancel();
                    Carregando = false;
                    MarcarDesatualizado();
                }
            }
        }
    }

    public string? ErroValor
    {
        get => _erroValor;
        private set
        {
            if (Definir(ref _erroValor, value))
            {
                Notificar(nameof(TemErroValor));
            }
        }
    }

    public bool TemErroValor => !string.IsNullOrEmpty(ErroValor);

    public bool EhSimples
    {
        get => _ehSimples;
        set
        {
            if (value)
            {
                DefinirRegime(simples: true);
            }
        }
    }

    public bool EhRegular
    {
        get => !_ehSimples;
        set
        {
            if (value)
            {
                DefinirRegime(simples: false);
            }
        }
    }

    public string RegimeDescricao => _ehSimples ? Regimes[0].Descricao : Regimes[1].Descricao;

    public ModalidadeOpcao? ModalidadeSelecionada
    {
        get => _modalidadeSelecionada;
        set
        {
            if (value is not null && Definir(ref _modalidadeSelecionada, value))
            {
                Notificar(nameof(ModalidadeDescricao), nameof(ModalidadeFonte));
                AgendarRecalculo();
            }
        }
    }

    public string ModalidadeDescricao => _modalidadeSelecionada?.Descricao ?? string.Empty;

    public string ModalidadeFonte => _modalidadeSelecionada?.Fonte ?? string.Empty;

    public bool EhB2B
    {
        get => _ehB2B;
        set
        {
            if (value)
            {
                DefinirOperacao(b2b: true);
            }
        }
    }

    public bool EhB2C
    {
        get => !_ehB2B;
        set
        {
            if (value)
            {
                DefinirOperacao(b2b: false);
            }
        }
    }

    public string OperacaoDescricao => _ehB2B
        ? Catalogo.TiposOperacao[0].Descricao
        : Catalogo.TiposOperacao[1].Descricao;

    public UfOpcao? UfOrigem
    {
        get => _ufOrigem;
        set
        {
            if (value is not null && Definir(ref _ufOrigem, value))
            {
                AgendarRecalculo();
            }
        }
    }

    public UfOpcao? UfDestino
    {
        get => _ufDestino;
        set
        {
            if (value is not null && Definir(ref _ufDestino, value))
            {
                AgendarRecalculo();
            }
        }
    }

    public AnoOpcao? AnoSelecionado
    {
        get => _anoSelecionado;
        set
        {
            if (value is not null && Definir(ref _anoSelecionado, value))
            {
                Notificar(nameof(AnoFase));
                AgendarRecalculo();
            }
        }
    }

    public string AnoFase => _anoSelecionado?.Fase ?? string.Empty;

    public RegimePagadoraOpcao? PagadoraSelecionada
    {
        get => _pagadora;
        set
        {
            if (value is not null && Definir(ref _pagadora, value))
            {
                Notificar(nameof(PagadoraDescricao));
                AgendarRecalculo();
            }
        }
    }

    public string PagadoraDescricao => _pagadora?.Descricao ?? string.Empty;

    private void DefinirRegime(bool simples)
    {
        if (_ehSimples == simples)
        {
            return;
        }

        _ehSimples = simples;
        Notificar(nameof(EhSimples), nameof(EhRegular), nameof(RegimeDescricao));
        AtualizarModalidades(inicial: false);
        AgendarRecalculo();
    }

    private void DefinirOperacao(bool b2b)
    {
        if (_ehB2B == b2b)
        {
            return;
        }

        _ehB2B = b2b;
        Notificar(nameof(EhB2B), nameof(EhB2C), nameof(OperacaoDescricao));
        AgendarRecalculo();
    }

    private void AtualizarModalidades(bool inicial, string? perfil = null)
    {
        var regimeId = _ehSimples ? RegimeOpcao.Simples : RegimeOpcao.Regular;
        var filtradas = Catalogo.ModalidadesDoRegime(regimeId);

        Modalidades.Clear();
        foreach (var modalidade in filtradas)
        {
            Modalidades.Add(modalidade);
        }

        if (!string.IsNullOrWhiteSpace(perfil))
        {
            _modalidadeSelecionada = filtradas.FirstOrDefault(m => m.Id == perfil) ?? filtradas[0];
        }
        else if (inicial || _modalidadeSelecionada is null || filtradas.All(m => m.Id != _modalidadeSelecionada.Id))
        {
            _modalidadeSelecionada = filtradas[0];
        }

        Notificar(nameof(ModalidadeSelecionada), nameof(ModalidadeDescricao), nameof(ModalidadeFonte));
    }

    private bool TentarMontarConsulta(out ConsultaNorte consulta)
    {
        consulta = default!;
        if (!Formatador.TentarLerValor(_valorFreteTexto, out var valor) || valor <= 0m)
        {
            ErroValor = "Informe um valor de frete maior que zero.";
            MarcarDesatualizado();
            return false;
        }

        ErroValor = null;
        var modalidade = _modalidadeSelecionada ?? Catalogo.Modalidades[2];
        consulta = new ConsultaNorte(
            valor,
            modalidade.Id,
            _ehB2B ? TipoOperacaoOpcao.B2B : TipoOperacaoOpcao.B2C,
            (_ufOrigem ?? Ufs.First(u => u.Sigla == "SP")).Sigla,
            (_ufDestino ?? Ufs.First(u => u.Sigla == "BA")).Sigla,
            _anoSelecionado?.Ano ?? 2027,
            (_pagadora ?? RegimesPagadora[0]).Id,
            _mes,
            _dias);
        return true;
    }

    /// <summary>Retrato do formulário no formato que o disco entende.</summary>
    public bool TentarObterCenario(out Cenario? cenario, out string erro)
    {
        if (!TentarMontarConsulta(out var consulta))
        {
            cenario = null;
            erro = ErroValor ?? "O cenário atual não é válido.";
            return false;
        }

        cenario = Cenario.De(consulta);
        erro = string.Empty;
        return true;
    }

    /// <summary>
    /// Aplica um cenário vindo do disco e agenda a recarga. O arquivo já passou
    /// pela validação de formato; aqui só o estado da tela é trocado.
    /// </summary>
    public void AplicarCenario(Cenario cenario)
    {
        ServicoCenarios.Validar(cenario);

        _valorFreteTexto = Formatador.Numero(cenario.ValorFrete);
        _ehSimples = Catalogo.Modalidade(cenario.Perfil).RegimeId == RegimeOpcao.Simples;
        _ehB2B = cenario.TipoOperacao == TipoOperacaoOpcao.B2B;
        _ufOrigem = Ufs.First(u => u.Sigla == cenario.UfOrigem);
        _ufDestino = Ufs.First(u => u.Sigla == cenario.UfDestino);
        _anoSelecionado = Anos.First(a => a.Ano == cenario.Ano);
        _pagadora = RegimesPagadora.First(r => r.Id == cenario.RegimePagadora);
        _mes = cenario.Mes;
        _dias = cenario.Dias;
        ErroValor = null;

        Notificar(
            nameof(ValorFreteTexto),
            nameof(EhSimples),
            nameof(EhRegular),
            nameof(RegimeDescricao),
            nameof(EhB2B),
            nameof(EhB2C),
            nameof(OperacaoDescricao),
            nameof(UfOrigem),
            nameof(UfDestino),
            nameof(AnoSelecionado),
            nameof(AnoFase),
            nameof(PagadoraSelecionada),
            nameof(PagadoraDescricao));

        AtualizarModalidades(inicial: false, cenario.Perfil);
        AgendarRecalculo(imediato: true);
    }

    private void AgendarRecalculo(bool imediato = false)
    {
        _cancelamento?.Cancel();
        _cancelamento = new CancellationTokenSource();
        var token = _cancelamento.Token;
        _ = ExecutarRecalculoAsync(imediato, token);
    }

    private Task RecalcularAgoraAsync()
    {
        AgendarRecalculo(imediato: true);
        return Task.CompletedTask;
    }

    private async Task ExecutarRecalculoAsync(bool imediato, CancellationToken token)
    {
        if (!TentarMontarConsulta(out var consulta))
        {
            Carregando = false;
            return;
        }

        MarcarDesatualizado();
        TemErro = false;
        Carregando = true;

        try
        {
            if (!imediato)
            {
                await Task.Delay(280, token);
            }

            if (_norte is null)
            {
                UltimaConsulta = null;
                UltimaResposta = null;
                Tela = NorteTela.Vazia;
                Desatualizado = false;
                return;
            }

            var resposta = await _norte.ConsultarAsync(consulta, token);
            token.ThrowIfCancellationRequested();

            if (resposta.Anos.Count == 0)
            {
                throw new ApiException("O motor não devolveu a série do norte.", null, null);
            }

            UltimaConsulta = consulta;
            UltimaResposta = resposta;
            Tela = NorteTela.Criar(resposta, consulta, _fonte);
            Desatualizado = false;
            Notificar(nameof(Resumo));
            _aoCalcular?.Invoke(consulta, resposta);
        }
        catch (OperationCanceledException)
        {
            // Uma edição nova cancelou esta consulta; a próxima assume.
        }
        catch (Exception ex)
        {
            TemErro = true;
            MensagemErro = "Não foi possível atualizar o norte.";
            DetalheErro = ex.Message;
            Desatualizado = true;
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                Carregando = false;
                Notificar(nameof(StatusTexto));
            }
        }
    }

    private void MarcarDesatualizado()
    {
        if (_tela is not null)
        {
            Desatualizado = true;
        }
    }

    private void Restaurar()
    {
        _valorFreteTexto = "1.000,00";
        _ehSimples = false;
        _ehB2B = true;
        _ufOrigem = Ufs.First(u => u.Sigla == "SP");
        _ufDestino = Ufs.First(u => u.Sigla == "BA");
        _anoSelecionado = Anos.First(a => a.Ano == 2027);
        _pagadora = RegimesPagadora[0];
        _mes = DateTime.Now.Month;
        _dias = 22;

        Notificar(
            nameof(ValorFreteTexto),
            nameof(EhSimples),
            nameof(EhRegular),
            nameof(RegimeDescricao),
            nameof(EhB2B),
            nameof(EhB2C),
            nameof(OperacaoDescricao),
            nameof(UfOrigem),
            nameof(UfDestino),
            nameof(AnoSelecionado),
            nameof(AnoFase),
            nameof(PagadoraSelecionada),
            nameof(PagadoraDescricao));

        AtualizarModalidades(inicial: true);
        ErroValor = null;
        AgendarRecalculo(imediato: true);
    }
}
