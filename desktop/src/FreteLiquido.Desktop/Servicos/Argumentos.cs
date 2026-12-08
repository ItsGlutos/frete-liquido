namespace FreteLiquido.Desktop.Servicos;

/// <summary>Portas e modo de inicialização passados na linha de comando.</summary>
public sealed record Argumentos(int Porta, int Motor, int MotorSimples, bool SemServicos)
{
    public static Argumentos Padrao { get; } = new(5180, 8080, 8082, false);

    public static Argumentos Atual { get; set; } = Padrao;

    public static Argumentos Ler(string[] args)
    {
        var porta = Padrao.Porta;
        var motor = Padrao.Motor;
        var motorSimples = Padrao.MotorSimples;
        var semServicos = false;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--porta" when i + 1 < args.Length:
                    porta = LerPorta(args[++i], porta);
                    break;
                case "--motor" when i + 1 < args.Length:
                    motor = LerPorta(args[++i], motor);
                    break;
                case "--motor-simples" when i + 1 < args.Length:
                    motorSimples = LerPorta(args[++i], motorSimples);
                    break;
                case "--sem-servicos":
                    semServicos = true;
                    break;
            }
        }

        return new Argumentos(porta, motor, motorSimples, semServicos);
    }

    private static int LerPorta(string texto, int padrao) =>
        int.TryParse(texto, out var valor) && valor is > 0 and <= 65535 ? valor : padrao;
}
