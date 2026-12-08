using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace FreteLiquido.Desktop.Controles;

/// <summary>
/// Trilho do comparador: a largura representa o bruto; o preenchimento, o
/// líquido. O vazio entre os dois é o crédito. No vencedor, um cap de 2 px
/// magma marca o fim do líquido.
/// </summary>
public sealed class BarraComparador : Control
{
    public static readonly StyledProperty<decimal> BrutoProperty =
        AvaloniaProperty.Register<BarraComparador, decimal>(nameof(Bruto));

    public static readonly StyledProperty<decimal> LiquidoProperty =
        AvaloniaProperty.Register<BarraComparador, decimal>(nameof(Liquido));

    public static readonly StyledProperty<decimal> MaximoProperty =
        AvaloniaProperty.Register<BarraComparador, decimal>(nameof(Maximo));

    public static readonly StyledProperty<bool> MelhorProperty =
        AvaloniaProperty.Register<BarraComparador, bool>(nameof(Melhor));

    public static readonly StyledProperty<IBrush?> TrilhoProperty =
        AvaloniaProperty.Register<BarraComparador, IBrush?>(nameof(Trilho));

    public static readonly StyledProperty<IBrush?> PreenchimentoProperty =
        AvaloniaProperty.Register<BarraComparador, IBrush?>(nameof(Preenchimento));

    public static readonly StyledProperty<IBrush?> BordaProperty =
        AvaloniaProperty.Register<BarraComparador, IBrush?>(nameof(Borda));

    public static readonly StyledProperty<IBrush?> CapProperty =
        AvaloniaProperty.Register<BarraComparador, IBrush?>(nameof(Cap));

    static BarraComparador()
    {
        AffectsRender<BarraComparador>(
            BrutoProperty,
            LiquidoProperty,
            MaximoProperty,
            MelhorProperty,
            TrilhoProperty,
            PreenchimentoProperty,
            BordaProperty,
            CapProperty);
    }

    public decimal Bruto
    {
        get => GetValue(BrutoProperty);
        set => SetValue(BrutoProperty, value);
    }

    public decimal Liquido
    {
        get => GetValue(LiquidoProperty);
        set => SetValue(LiquidoProperty, value);
    }

    public decimal Maximo
    {
        get => GetValue(MaximoProperty);
        set => SetValue(MaximoProperty, value);
    }

    public bool Melhor
    {
        get => GetValue(MelhorProperty);
        set => SetValue(MelhorProperty, value);
    }

    public IBrush? Trilho
    {
        get => GetValue(TrilhoProperty);
        set => SetValue(TrilhoProperty, value);
    }

    public IBrush? Preenchimento
    {
        get => GetValue(PreenchimentoProperty);
        set => SetValue(PreenchimentoProperty, value);
    }

    public IBrush? Borda
    {
        get => GetValue(BordaProperty);
        set => SetValue(BordaProperty, value);
    }

    public IBrush? Cap
    {
        get => GetValue(CapProperty);
        set => SetValue(CapProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var largura = Bounds.Width;
        var altura = Bounds.Height;
        if (largura <= 0d || altura <= 0d)
        {
            return;
        }

        var referencia = Maximo > 0m ? Maximo : Bruto;
        var larguraTrilho = referencia > 0m
            ? Math.Clamp((double)(Bruto / referencia), 0d, 1d) * largura
            : 0d;
        var larguraLiquido = Bruto > 0m
            ? Math.Clamp((double)(Liquido / Bruto), 0d, 1d) * larguraTrilho
            : 0d;

        var borda = Borda is null ? null : new Pen(Borda, 1);
        if (larguraTrilho > 0d)
        {
            var trilho = new Rect(0.5d, 0.5d, Math.Max(0d, larguraTrilho - 1d), Math.Max(0d, altura - 1d));
            context.DrawRectangle(Trilho, borda, trilho, 2d, 2d);
        }

        if (larguraLiquido > 0d)
        {
            var liquido = new Rect(1d, 1d, Math.Max(0d, larguraLiquido - 1d), Math.Max(0d, altura - 2d));
            context.DrawRectangle(Preenchimento, null, liquido, 1d, 1d);
        }

        if (Melhor && Cap is not null && larguraLiquido > 0d)
        {
            context.DrawRectangle(Cap, null, new Rect(Math.Max(0d, larguraLiquido - 2d), 0d, 2d, altura));
        }
    }
}
