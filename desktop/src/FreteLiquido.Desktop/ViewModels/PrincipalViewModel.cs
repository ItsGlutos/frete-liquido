using Avalonia.Media;
using Avalonia.Threading;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;
using FreteLiquido.Desktop.Modelos;
using FreteLiquido.Desktop.Servicos;

namespace FreteLiquido.Desktop.ViewModels;

/// <summary>Janela principal: navegação, arquivo, status e as quatro telas.</summary>
public sealed class PrincipalViewModel : ObservableObject
{
    private readonly string _versao;
    private readonly string _versaoApp;
    private readonly string _statusDados;
    private readonly string _statusDetalhe;

    private IArmazenamentoArquivos? _arquivos;
    private ItemNavegacao _abaSelecionada;
    private object _paginaAtual;
    private string _mensagemGlobal = string.Empty;
    private bool _mensagemEhErro;
    private int _mensagemVersao;
    private CancellationTokenSource? _limpezaMensagem;

    /// <summary>Construtor do previewer e dos testes visuais, sem serviços.</summary>
    public PrincipalViewModel()
        : this(
            null,
            null,
            null,
            new SimuladorDemonstracao(),
            "Dados de demonstração",
            "Sem conexão com os motores",
            $"{VersaoApp.Numero} · prévia desktop")
    {
    }

    public PrincipalViewModel(
        NorteApi? norte,
        ReformaApi? reforma,
        ComparadorApi? comparador,
        ISimuladorFrete simulador,
        string statusDados,
        string statusDetalhe,
        string versao)
    {
        _statusDados = statusDados;
        _statusDetalhe = statusDetalhe;
        _versao = versao;
        _versaoApp = VersaoCurta(versao);

        Memoria = new MemoriaViewModel();
        Horizonte = new HorizonteViewModel(reforma, norte, simulador);
        Comparador = new ComparadorViewModel(comparador, simulador, IrPara);

        Calculadora = new CalculadoraViewModel(
            norte,
            IrPara,
            (consulta, resposta) =>
            {
                Horizonte.Atualizar(consulta);
                Comparador.Atualizar(consulta);
                if (resposta is not null)
                {
                    Memoria.Atualizar(consulta, resposta, "Norte · motor publicado pela Receita");
                }
            },
            $"{VersaoApp.Numero} · {statusDetalhe}");

        Calculadora.PropertyChanged += (_, evento) =>
        {
            if (evento.PropertyName is nameof(CalculadoraViewModel.Resumo)
                or nameof(CalculadoraViewModel.StatusTexto))
            {
                Notificar(nameof(Resumo), nameof(StatusCalculo));
            }
        };

        Abas = new[]
        {
            new ItemNavegacao(
                AbaNavegacao.Calculadora,
                "Norte",
                "Diferença vs. hoje",
                Geometry.Parse("M4 4.5H20V19.5H4Z M4 8.5H20 M7.5 12H9 M11.5 12H13 M15.5 12H17 M7.5 15.5H9 M11.5 15.5H13 M15.5 15.5H17"),
                Principal: true),
            new ItemNavegacao(
                AbaNavegacao.Horizonte,
                "Horizonte",
                "2025 a 2033, ano a ano",
                Geometry.Parse("M3.5 18L8.5 11L13 14L20.5 5.5 M3 21.5H21")),
            new ItemNavegacao(
                AbaNavegacao.Comparador,
                "Comparador",
                "Transportadoras lado a lado",
                Geometry.Parse("M4 20V12 M9.3 20V6 M14.6 20V10 M19.9 20V4 M3 21.5H21")),
            new ItemNavegacao(
                AbaNavegacao.Memoria,
                "Memória",
                "Recibo e resposta do Norte",
                Geometry.Parse("M6 3.5H14L18.5 8V20.5H6Z M14 3.5V8H18.5 M9 12H15 M9 15.5H15")),
        };

        _abaSelecionada = Abas[0];
        _paginaAtual = Calculadora;

        SalvarCenarioCommand = new AsyncRelayCommand(SalvarCenarioAsync, () => _arquivos is not null);
        AbrirCenarioCommand = new AsyncRelayCommand(AbrirCenarioAsync, () => _arquivos is not null);
        ExportarRelatorioCommand = new AsyncRelayCommand(ExportarRelatorioAsync, () => _arquivos is not null);
        FecharMensagemCommand = new RelayCommand(FecharMensagem);
        IrParaNorteCommand = new RelayCommand(() => IrPara(AbaNavegacao.Calculadora));
        IrParaHorizonteCommand = new RelayCommand(() => IrPara(AbaNavegacao.Horizonte));
        IrParaComparadorCommand = new RelayCommand(() => IrPara(AbaNavegacao.Comparador));
        IrParaMemoriaCommand = new RelayCommand(() => IrPara(AbaNavegacao.Memoria));

        Calculadora.AbrirCenarioCommand = AbrirCenarioCommand;
        Calculadora.SalvarCenarioCommand = SalvarCenarioCommand;
        Calculadora.ExportarRelatorioCommand = ExportarRelatorioCommand;
    }

    public IReadOnlyList<ItemNavegacao> Abas { get; }

    public CalculadoraViewModel Calculadora { get; }

    public ComparadorViewModel Comparador { get; }

    public HorizonteViewModel Horizonte { get; }

    public MemoriaViewModel Memoria { get; }

    public string Versao => _versao;

    public string StatusDados => _statusDados;

    public string StatusDetalhe => _statusDetalhe;

    public string Resumo => Calculadora.Resumo;

    public string StatusCalculo => Calculadora.StatusTexto;

    public AsyncRelayCommand SalvarCenarioCommand { get; }

    public AsyncRelayCommand AbrirCenarioCommand { get; }

    public AsyncRelayCommand ExportarRelatorioCommand { get; }

    public RelayCommand FecharMensagemCommand { get; }

    public RelayCommand IrParaNorteCommand { get; }

    public RelayCommand IrParaHorizonteCommand { get; }

    public RelayCommand IrParaComparadorCommand { get; }

    public RelayCommand IrParaMemoriaCommand { get; }

    public string MensagemGlobal
    {
        get => _mensagemGlobal;
        private set
        {
            if (Definir(ref _mensagemGlobal, value))
            {
                Notificar(nameof(TemMensagemGlobal));
            }
        }
    }

    public bool TemMensagemGlobal => !string.IsNullOrWhiteSpace(_mensagemGlobal);

    public bool MensagemEhErro
    {
        get => _mensagemEhErro;
        private set
        {
            if (Definir(ref _mensagemEhErro, value))
            {
                Notificar(nameof(CorMensagem), nameof(SimboloMensagem));
            }
        }
    }

    public IBrush CorMensagem => _mensagemEhErro ? Paleta.Perigo : Paleta.Magma;

    public string SimboloMensagem => _mensagemEhErro ? "!" : "i";

    public ItemNavegacao AbaSelecionada
    {
        get => _abaSelecionada;
        private set
        {
            if (!Definir(ref _abaSelecionada, value))
            {
                return;
            }

            PaginaAtual = value.Id switch
            {
                AbaNavegacao.Comparador => Comparador,
                AbaNavegacao.Horizonte => Horizonte,
                AbaNavegacao.Memoria => Memoria,
                _ => (object)Calculadora,
            };

            Notificar(nameof(AbaCalculadora), nameof(AbaComparador), nameof(AbaHorizonte), nameof(AbaMemoria));
        }
    }

    public object PaginaAtual
    {
        get => _paginaAtual;
        private set => Definir(ref _paginaAtual, value);
    }

    public bool AbaCalculadora
    {
        get => _abaSelecionada.Id == AbaNavegacao.Calculadora;
        set
        {
            if (value)
            {
                IrPara(AbaNavegacao.Calculadora);
            }
        }
    }

    public bool AbaComparador
    {
        get => _abaSelecionada.Id == AbaNavegacao.Comparador;
        set
        {
            if (value)
            {
                IrPara(AbaNavegacao.Comparador);
            }
        }
    }

    public bool AbaHorizonte
    {
        get => _abaSelecionada.Id == AbaNavegacao.Horizonte;
        set
        {
            if (value)
            {
                IrPara(AbaNavegacao.Horizonte);
            }
        }
    }

    public bool AbaMemoria
    {
        get => _abaSelecionada.Id == AbaNavegacao.Memoria;
        set
        {
            if (value)
            {
                IrPara(AbaNavegacao.Memoria);
            }
        }
    }

    public void IrPara(string id)
    {
        var aba = Abas.FirstOrDefault(a => a.Id == id);
        if (aba is not null)
        {
            AbaSelecionada = aba;
        }
    }

    /// <summary>A janela injeta o StorageProvider depois de existir; o previewer não injeta.</summary>
    public void DefinirArmazenamento(IArmazenamentoArquivos armazenamento)
    {
        _arquivos = armazenamento;
        SalvarCenarioCommand.Revalidar();
        AbrirCenarioCommand.Revalidar();
        ExportarRelatorioCommand.Revalidar();
    }

    public void MostrarMensagem(string texto, bool erro = false)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return;
        }

        MensagemEhErro = erro;
        MensagemGlobal = texto;
        var versao = ++_mensagemVersao;
        _limpezaMensagem?.Cancel();
        _limpezaMensagem?.Dispose();
        _limpezaMensagem = null;

        // Erros ficam até o usuário fechar; sucesso some sozinho.
        if (!erro)
        {
            _limpezaMensagem = new CancellationTokenSource();
            _ = LimparMensagemAsync(versao, _limpezaMensagem.Token);
        }
    }

    private void FecharMensagem()
    {
        _mensagemVersao++;
        _limpezaMensagem?.Cancel();
        MensagemGlobal = string.Empty;
    }

    private async Task LimparMensagemAsync(int versao, CancellationToken token)
    {
        try
        {
            await Task.Delay(6500, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        Dispatcher.UIThread.Post(() =>
        {
            if (_mensagemVersao == versao)
            {
                MensagemGlobal = string.Empty;
            }
        });
    }

    private async Task SalvarCenarioAsync()
    {
        if (_arquivos is null)
        {
            MostrarMensagem("O seletor de arquivos ainda não está pronto.", erro: true);
            return;
        }

        if (!TentarCenario(out var cenario, out var erro))
        {
            MostrarMensagem(erro, erro: true);
            return;
        }

        try
        {
            var json = ServicoCenarios.Serializar(cenario!, _versaoApp);
            var caminho = await _arquivos.SalvarTextoAsync(
                "Salvar cenário",
                ServicoCenarios.NomeArquivo(cenario!),
                json);

            if (caminho is not null)
            {
                MostrarMensagem($"Cenário salvo em {NomeArquivo(caminho)}.");
            }
        }
        catch (Exception ex)
        {
            MostrarMensagem($"Não foi possível salvar o cenário: {ex.Message}", erro: true);
        }
    }

    private async Task AbrirCenarioAsync()
    {
        if (_arquivos is null)
        {
            return;
        }

        try
        {
            var arquivo = await _arquivos.AbrirTextoAsync("Abrir cenário");
            if (arquivo is null)
            {
                return;
            }

            if (!ServicoCenarios.TentarLer(arquivo.Texto, out var cenario, out var erro))
            {
                MostrarMensagem(erro, erro: true);
                return;
            }

            Calculadora.AplicarCenario(cenario!);
            MostrarMensagem($"Cenário “{cenario!.Nome}” carregado de {NomeArquivo(arquivo.Caminho)}.");
        }
        catch (Exception ex)
        {
            MostrarMensagem($"Não foi possível abrir o cenário: {ex.Message}", erro: true);
        }
    }

    private async Task ExportarRelatorioAsync()
    {
        if (_arquivos is null)
        {
            MostrarMensagem("O seletor de arquivos ainda não está pronto.", erro: true);
            return;
        }

        if (!TentarCenario(out var cenario, out var erro))
        {
            MostrarMensagem(erro, erro: true);
            return;
        }

        try
        {
            var consulta = cenario!.ParaConsulta();
            var norte = Calculadora.UltimaConsulta == consulta ? Calculadora.UltimaResposta : null;
            var horizonte = Horizonte.ReformaPara(consulta);
            var comparador = Comparador.ComparacaoPara(consulta);
            var relatorio = ServicoExportacao.Criar(cenario, _versaoApp, norte, horizonte, comparador);
            var json = ServicoExportacao.Serializar(relatorio);
            var caminho = await _arquivos.SalvarTextoAsync(
                "Exportar relatório JSON",
                ServicoExportacao.NomeArquivo(cenario, relatorio.GeradoEm),
                json);

            if (caminho is null)
            {
                return;
            }

            var partes = new List<string>();
            if (norte is not null) partes.Add("Norte");
            if (horizonte is not null) partes.Add("Horizonte");
            if (comparador is not null) partes.Add("Comparador");
            var conteudo = partes.Count == 0 ? "só o cenário" : string.Join(", ", partes);
            MostrarMensagem($"Relatório exportado em {NomeArquivo(caminho)} · {conteudo}.");
        }
        catch (Exception ex)
        {
            MostrarMensagem($"Não foi possível exportar o relatório: {ex.Message}", erro: true);
        }
    }

    private bool TentarCenario(out Cenario? cenario, out string erro)
    {
        if (!Calculadora.TentarObterCenario(out cenario, out erro))
        {
            return false;
        }

        if (cenario is null)
        {
            erro = "O cenário atual não está disponível.";
            return false;
        }

        return true;
    }

    private static string NomeArquivo(string caminho)
    {
        try
        {
            return Path.GetFileName(caminho);
        }
        catch
        {
            return caminho;
        }
    }

    private static string VersaoCurta(string versao) =>
        versao.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? VersaoApp.Numero;
}
