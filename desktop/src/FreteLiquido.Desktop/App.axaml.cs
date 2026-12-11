using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Threading;
using FreteLiquido.Core.Servicos;
using FreteLiquido.Desktop.Api;
using FreteLiquido.Desktop.Infrastructure;
using FreteLiquido.Desktop.Servicos;
using FreteLiquido.Desktop.ViewModels;
using FreteLiquido.Desktop.Views;

namespace FreteLiquido.Desktop;

public partial class App : Application
{
    private ServicosProntos? _servicos;
    private ClienteApi? _cliente;
    private IClassicDesktopStyleApplicationLifetime? _desktop;
    private MainWindow? _janela;
    private PrincipalViewModel? _principal;
    private TrayIcon? _bandeja;
    private bool _saindo;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // A janela principal pode ser escondida para a bandeja; o app só
            // termina quando o menu da bandeja pedir "Sair".
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            _desktop = desktop;
            desktop.Exit += (_, _) => Encerrar();

            var splash = new JanelaCarregamento();
            desktop.MainWindow = splash;
            splash.Closing += (_, _) =>
            {
                // Fechar o splash durante a partida encerra o app; fechá-lo
                // depois que a janela principal existe é só a transição normal.
                if (_janela is null)
                {
                    desktop.Shutdown();
                }
            };
            _ = IniciarAsync(desktop, splash);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private async Task IniciarAsync(IClassicDesktopStyleApplicationLifetime desktop, JanelaCarregamento splash)
    {
        try
        {
            var progresso = new Progress<string>(texto => splash.DefinirStatus(texto));
            _servicos = await Task.Run(() =>
                SupervisorServicos.PrepararAsync(Argumentos.Atual, progresso, CancellationToken.None));

            _cliente = new ClienteApi(_servicos.UrlApi);
            var simulador = new SimuladorDemonstracao();
            var norte = new NorteApi(_cliente);
            var reforma = new ReformaApi(_cliente);
            var comparador = new ComparadorApi(_cliente);
            var versaoApi = string.IsNullOrWhiteSpace(_servicos.VersaoMotor)
                ? "motores online"
                : $"API {_servicos.VersaoMotor}";
            var detalhe = string.IsNullOrWhiteSpace(_servicos.VersaoMotor)
                ? $"motor regular · base {_servicos.BaseDados ?? "—"}"
                : $"API {_servicos.VersaoMotor} · base {_servicos.BaseDados ?? "—"}";
            _principal = new PrincipalViewModel(
                norte,
                reforma,
                comparador,
                simulador,
                "conectados",
                detalhe,
                $"{VersaoApp.Numero} · {versaoApi}");
            _janela = new MainWindow { DataContext = _principal };
            _principal.DefinirArmazenamento(new ArmazenamentoAvalonia(_janela));
            _janela.Closing += AoFecharJanela;

            desktop.MainWindow = _janela;
            _janela.Show();
            splash.Close();

            CriarBandeja();
            Program.InstanciaAtual?.IniciarEscuta(AtivarJanela);
        }
        catch (Exception ex)
        {
            splash.MostrarErro(ex.Message);
        }
    }

    private void AoFecharJanela(object? sender, WindowClosingEventArgs e)
    {
        if (_saindo)
        {
            return;
        }

        if (_bandeja is null)
        {
            _saindo = true;
            _desktop?.Shutdown();
            return;
        }

        e.Cancel = true;
        _janela?.Hide();
        _principal?.MostrarMensagem(
            "O Frete Líquido continua na bandeja. Clique no ícone para reabrir.");
    }

    private void CriarBandeja()
    {
        try
        {
            var icone = new WindowIcon(AssetLoader.Open(
                new Uri("avares://FreteLiquido/Assets/frete-liquido.ico")));
            var menu = new NativeMenu();
            var abrir = new NativeMenuItem("Abrir Frete Líquido");
            abrir.Click += (_, _) => AtivarJanela();
            var sobre = new NativeMenuItem("Sobre e licenças");
            sobre.Click += (_, _) => Dispatcher.UIThread.Post(() => _janela?.AbrirSobre());
            var sair = new NativeMenuItem("Sair");
            sair.Click += (_, _) => SolicitarSaida();
            menu.Items.Add(abrir);
            menu.Items.Add(sobre);
            menu.Items.Add(sair);

            _bandeja = new TrayIcon
            {
                Icon = icone,
                ToolTipText = "Frete Líquido",
                Menu = menu,
                IsVisible = true,
            };
            _bandeja.Clicked += (_, _) => AtivarJanela();
            TrayIcon.SetIcons(this, new TrayIcons { _bandeja });
        }
        catch
        {
            // Sem bandeja o app continua abrindo; ao fechar a janela ele encerra
            // de verdade, em vez de ficar invisível e inacessível.
            _bandeja = null;
        }
    }

    private void AtivarJanela()
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (_janela is null)
            {
                return;
            }

            if (!_janela.IsVisible)
            {
                _janela.Show();
            }

            if (_janela.WindowState == WindowState.Minimized)
            {
                _janela.WindowState = WindowState.Normal;
            }

            _janela.Activate();
            _janela.Topmost = true;
            _janela.Topmost = false;
        });
    }

    private void SolicitarSaida()
    {
        _saindo = true;
        try
        {
            _bandeja?.Dispose();
        }
        catch
        {
            // Fechar a bandeja não pode impedir a saída.
        }

        _bandeja = null;
        _desktop?.Shutdown();
    }

    private void Encerrar()
    {
        try
        {
            _bandeja?.Dispose();
        }
        catch
        {
            // O processo já está terminando.
        }

        _bandeja = null;
        _cliente?.Dispose();
        _cliente = null;
        _servicos?.Dispose();
        _servicos = null;
    }
}
