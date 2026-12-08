using Avalonia.Media;

namespace FreteLiquido.Desktop.Infrastructure;

/// <summary>
/// Espelho em código dos tokens de <c>Temas/Cores.axaml</c>, para os itens de
/// lista que carregam a própria cor (barras do gráfico, deltas e avisos).
/// </summary>
public static class Paleta
{
    public static readonly IBrush Tinta = new SolidColorBrush(Color.Parse("#F3F6FB"));
    public static readonly IBrush TintaSuave = new SolidColorBrush(Color.Parse("#DDE5F0"));
    public static readonly IBrush Texto = new SolidColorBrush(Color.Parse("#BCC8D8"));
    public static readonly IBrush TextoFraco = new SolidColorBrush(Color.Parse("#8C9AAD"));
    public static readonly IBrush Superficie = new SolidColorBrush(Color.Parse("#0C131D"));
    public static readonly IBrush SuperficieSuave = new SolidColorBrush(Color.Parse("#101927"));
    public static readonly IBrush Linha = new SolidColorBrush(Color.Parse("#1B2634"));
    public static readonly IBrush Magma = new SolidColorBrush(Color.Parse("#FF6A2C"));
    public static readonly IBrush MagmaSuave = new SolidColorBrush(Color.Parse("#1AFF6A2C"));
    public static readonly IBrush MagmaLinha = new SolidColorBrush(Color.Parse("#61FF6A2C"));
    public static readonly IBrush MagmaTinta = new SolidColorBrush(Color.Parse("#180C06"));
    public static readonly IBrush Positivo = new SolidColorBrush(Color.Parse("#79D6B2"));
    public static readonly IBrush PositivoSuave = new SolidColorBrush(Color.Parse("#1A79D6B2"));
    public static readonly IBrush Perigo = new SolidColorBrush(Color.Parse("#FF7A6B"));
    public static readonly IBrush PerigoSuave = new SolidColorBrush(Color.Parse("#1AFF7A6B"));
    public static readonly IBrush Track = new SolidColorBrush(Color.Parse("#151E2B"));
    public static readonly IBrush Branco = new SolidColorBrush(Color.Parse("#FFFFFF"));
    public static readonly IBrush CinzaBarra = new SolidColorBrush(Color.Parse("#BCC8D8"));

    // Aliases usados pelas telas ainda não migradas.
    public static readonly IBrush Oliva = Magma;
    public static readonly IBrush Oliva050 = MagmaSuave;
    public static readonly IBrush Oliva200 = MagmaLinha;
    public static readonly IBrush Verde = Positivo;
    public static readonly IBrush Verde050 = PositivoSuave;
    public static readonly IBrush VerdeLinha = PositivoSuave;
    public static readonly IBrush Ambar = Magma;
    public static readonly IBrush Ambar050 = MagmaSuave;
    public static readonly IBrush AmbarLinha = MagmaLinha;
    public static readonly IBrush Vermelho = Perigo;
    public static readonly IBrush Vermelho050 = PerigoSuave;

    public static readonly IBrush GradienteBarra = new SolidColorBrush(Color.Parse("#BCC8D8"));
    public static readonly IBrush GradienteBarraAntes = new SolidColorBrush(Color.Parse("#2A3748"));
    public static readonly IBrush GradienteBarraDestaque = Branco;
}
