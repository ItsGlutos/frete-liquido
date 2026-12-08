namespace FreteLiquido.Desktop.Infrastructure;

/// <summary>
/// Versão exibida no app. Vem do assembly, que é preenchido por
/// <c>Directory.Build.props</c> no build e pelo <c>-p:Version</c> no publish.
/// </summary>
public static class VersaoApp
{
    public static string Numero { get; } = Ler();

    private static string Ler()
    {
        var versao = typeof(VersaoApp).Assembly.GetName().Version;
        if (versao is null || versao.Build < 0)
        {
            return "0.0.0";
        }

        return $"{versao.Major}.{versao.Minor}.{versao.Build}";
    }
}
