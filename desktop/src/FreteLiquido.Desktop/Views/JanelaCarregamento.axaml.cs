using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;

namespace FreteLiquido.Desktop.Views;

public partial class JanelaCarregamento : Window
{
    public JanelaCarregamento()
    {
        InitializeComponent();
    }

    public void DefinirStatus(string texto) => TextoStatus.Text = texto;

    public void MostrarErro(string texto)
    {
        TextoStatus.Text = "Não foi possível iniciar";
        TextoErro.Text = texto;
        TextoErro.IsVisible = true;
        BotaoFechar.IsVisible = true;
    }

    private void Fechar_Click(object? sender, RoutedEventArgs e)
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
        else
        {
            Close();
        }
    }
}
