using Avalonia.Controls;
using Avalonia.Interactivity;
using FreteLiquido.Desktop.ViewModels;

namespace FreteLiquido.Desktop.Views;

public partial class MainWindow : Window
{
    private SobreWindow? _sobre;

    public MainWindow()
    {
        InitializeComponent();
    }

    public void AbrirSobre()
    {
        if (!IsVisible)
        {
            Show();
        }

        Activate();

        if (_sobre is { IsVisible: true })
        {
            _sobre.Activate();
            return;
        }

        var janela = DataContext is PrincipalViewModel vm
            ? new SobreWindow(vm.Versao)
            : new SobreWindow();

        _sobre = janela;
        janela.Closed += (_, _) => _sobre = null;
        _ = janela.ShowDialog(this);
    }

    private void AbrirSobre_Click(object? sender, RoutedEventArgs e) => AbrirSobre();
}
