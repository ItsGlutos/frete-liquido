using System.Globalization;
using Avalonia;
using FreteLiquido.Desktop.Servicos;

namespace FreteLiquido.Desktop;

internal static class Program
{
    internal static InstanciaUnica? InstanciaAtual { get; private set; }

    [STAThread]
    public static void Main(string[] args)
    {
        var cultura = CultureInfo.GetCultureInfo("pt-BR");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;

        Argumentos.Atual = Argumentos.Ler(args);

        var instancia = new InstanciaUnica();
        if (!instancia.EhPrincipal)
        {
            instancia.SinalizarExistente();
            instancia.Dispose();
            return;
        }

        InstanciaAtual = instancia;
        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            InstanciaAtual = null;
            instancia.Dispose();
        }
    }

    // Referenciado pelo previewer do Avalonia — não remover.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
