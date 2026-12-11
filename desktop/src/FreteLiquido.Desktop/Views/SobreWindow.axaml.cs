using Avalonia.Controls;
using Avalonia.Interactivity;

namespace FreteLiquido.Desktop.Views;

public partial class SobreWindow : Window
{
    public SobreWindow()
    {
        InitializeComponent();
        TextoVersao.Text = "Frete Líquido · motores publicados pela Receita Federal (MIT)";
    }

    public SobreWindow(string versao)
        : this()
    {
        TextoVersao.Text = $"Frete Líquido · {versao} · motores publicados pela Receita Federal (MIT)";
    }

    private void AbrirLink_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string url }
            && Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            _ = TopLevel.GetTopLevel(this)?.Launcher.LaunchUriAsync(uri);
        }
    }

    private void Fechar_Click(object? sender, RoutedEventArgs e) => Close();
}
