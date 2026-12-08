using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.Text;

namespace FreteLiquido.Desktop.Servicos;

/// <summary>Arquivo lido do disco, com o caminho para a mensagem de confirmação.</summary>
public sealed record ArquivoAberto(string Caminho, string Texto);

/// <summary>
/// Fronteira entre a ViewModel e os seletores de arquivo do sistema. Os testes e
/// o previewer usam uma implementação falsa; a janela usa o StorageProvider.
/// </summary>
public interface IArmazenamentoArquivos
{
    Task<string?> SalvarTextoAsync(string titulo, string nomeSugerido, string texto);

    Task<ArquivoAberto?> AbrirTextoAsync(string titulo);
}

/// <summary>Seletores nativos do Avalonia, sem caixas de diálogo próprias.</summary>
public sealed class ArmazenamentoAvalonia : IArmazenamentoArquivos
{
    private static readonly FilePickerFileType TipoJson = new("JSON")
    {
        Patterns = new[] { "*.json" },
        MimeTypes = new[] { "application/json" },
    };

    private readonly TopLevel _topo;

    public ArmazenamentoAvalonia(TopLevel topo)
    {
        _topo = topo;
    }

    public async Task<string?> SalvarTextoAsync(string titulo, string nomeSugerido, string texto)
    {
        var arquivo = await _topo.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = titulo,
            SuggestedFileName = nomeSugerido,
            DefaultExtension = "json",
            FileTypeChoices = new[] { TipoJson },
            ShowOverwritePrompt = true,
        });

        if (arquivo is null)
        {
            return null;
        }

        await using var fluxo = await arquivo.OpenWriteAsync();
        await using var escritor = new StreamWriter(fluxo, new UTF8Encoding(false));
        await escritor.WriteAsync(texto);
        return Caminho(arquivo);
    }

    public async Task<ArquivoAberto?> AbrirTextoAsync(string titulo)
    {
        var arquivos = await _topo.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = titulo,
            AllowMultiple = false,
            FileTypeFilter = new[] { TipoJson },
        });

        var arquivo = arquivos.FirstOrDefault();
        if (arquivo is null)
        {
            return null;
        }

        await using var fluxo = await arquivo.OpenReadAsync();
        using var leitor = new StreamReader(fluxo, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return new ArquivoAberto(Caminho(arquivo), await leitor.ReadToEndAsync());
    }

    private static string Caminho(IStorageFile arquivo)
    {
        try
        {
            return arquivo.Path.LocalPath;
        }
        catch
        {
            return arquivo.Name;
        }
    }
}
