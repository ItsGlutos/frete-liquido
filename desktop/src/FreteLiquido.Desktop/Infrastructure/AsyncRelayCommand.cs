using System.Windows.Input;

namespace FreteLiquido.Desktop.Infrastructure;

/// <summary>
/// Comando assíncrono sem parâmetro. Desabilita enquanto a tarefa roda, para o
/// botão não disparar duas chamadas iguais e para o estado ficar visível.
/// </summary>
public sealed class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> _executar;
    private readonly Func<bool>? _podeExecutar;
    private bool _executando;

    public AsyncRelayCommand(Func<Task> executar, Func<bool>? podeExecutar = null)
    {
        _executar = executar ?? throw new ArgumentNullException(nameof(executar));
        _podeExecutar = podeExecutar;
    }

    public event EventHandler? CanExecuteChanged;

    public bool Executando => _executando;

    public bool CanExecute(object? parameter) => !_executando && (_podeExecutar?.Invoke() ?? true);

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        _executando = true;
        Revalidar();
        try
        {
            await _executar();
        }
        finally
        {
            _executando = false;
            Revalidar();
        }
    }

    public void Revalidar() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
