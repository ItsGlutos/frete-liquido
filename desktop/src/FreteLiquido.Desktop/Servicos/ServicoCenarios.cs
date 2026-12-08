using System.Text.Json;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Desktop.Modelos;

namespace FreteLiquido.Desktop.Servicos;

/// <summary>Arquivo de cenário inválido, com mensagem pronta para a interface.</summary>
public sealed class CenarioInvalidoException : Exception
{
    public CenarioInvalidoException(string mensagem) : base(mensagem) { }
}

/// <summary>
/// Lê e grava o arquivo de cenário. O envelope tem formato e versão próprios para
/// que uma versão futura possa migrar o conteúdo sem confundir um JSON qualquer
/// com um cenário do Frete Líquido.
/// </summary>
public static class ServicoCenarios
{
    public const string Formato = "frete-liquido.cenario";
    public const int VersaoAtual = 1;
    private const int TamanhoMaximo = 2 * 1024 * 1024;

    public static string Serializar(Cenario cenario, string versaoApp, DateTimeOffset? momento = null)
    {
        Validar(cenario);
        var documento = new DocumentoCenario
        {
            Formato = Formato,
            Versao = VersaoAtual,
            SalvoEm = momento ?? DateTimeOffset.Now,
            Aplicativo = new AplicativoInfo("Frete Líquido", versaoApp),
            Cenario = cenario with { Nome = cenario.Nome.Trim() },
        };

        return JsonSerializer.Serialize(documento, JsonDocumento.Opcoes);
    }

    public static Cenario Ler(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new CenarioInvalidoException("O arquivo está vazio.");
        }

        if (json.Length > TamanhoMaximo)
        {
            throw new CenarioInvalidoException("O arquivo é grande demais para ser um cenário do Frete Líquido.");
        }

        DocumentoCenario? documento;
        try
        {
            documento = JsonSerializer.Deserialize<DocumentoCenario>(json, JsonDocumento.Opcoes);
        }
        catch (JsonException)
        {
            throw new CenarioInvalidoException("O arquivo não é um JSON válido.");
        }

        if (documento is null)
        {
            throw new CenarioInvalidoException("O arquivo não contém um cenário.");
        }

        if (!string.Equals(documento.Formato, Formato, StringComparison.Ordinal))
        {
            throw new CenarioInvalidoException("Este JSON não é um cenário do Frete Líquido.");
        }

        if (documento.Versao != VersaoAtual)
        {
            throw new CenarioInvalidoException(
                $"O cenário foi salvo na versão {documento.Versao} e esta build lê a versão {VersaoAtual}.");
        }

        if (documento.Cenario is null)
        {
            throw new CenarioInvalidoException("O arquivo não contém os dados do cenário.");
        }

        var cenario = documento.Cenario with
        {
            Nome = string.IsNullOrWhiteSpace(documento.Cenario.Nome)
                ? $"{documento.Cenario.UfOrigem} → {documento.Cenario.UfDestino} · {documento.Cenario.Ano}"
                : documento.Cenario.Nome.Trim(),
        };
        Validar(cenario);
        return cenario;
    }

    public static bool TentarLer(string json, out Cenario? cenario, out string erro)
    {
        try
        {
            cenario = Ler(json);
            erro = string.Empty;
            return true;
        }
        catch (CenarioInvalidoException ex)
        {
            cenario = null;
            erro = ex.Message;
            return false;
        }
        catch (Exception ex)
        {
            cenario = null;
            erro = $"Não foi possível ler o cenário: {ex.Message}";
            return false;
        }
    }

    public static void Validar(Cenario cenario)
    {
        if (string.IsNullOrWhiteSpace(cenario.Nome))
        {
            throw new CenarioInvalidoException("O cenário precisa de um nome.");
        }

        if (cenario.Nome.Trim().Length > 120)
        {
            throw new CenarioInvalidoException("O nome do cenário deve ter no máximo 120 caracteres.");
        }

        if (cenario.ValorFrete <= 0m)
        {
            throw new CenarioInvalidoException("O valor do frete precisa ser maior que zero.");
        }

        if (Catalogo.Modalidades.All(m => m.Id != cenario.Perfil))
        {
            throw new CenarioInvalidoException($"A modalidade “{cenario.Perfil}” não existe nesta versão.");
        }

        if (cenario.TipoOperacao is not (TipoOperacaoOpcao.B2B or TipoOperacaoOpcao.B2C))
        {
            throw new CenarioInvalidoException("A operação deve ser B2B ou B2C.");
        }

        if (Catalogo.Ufs.All(u => u.Sigla != cenario.UfOrigem) ||
            Catalogo.Ufs.All(u => u.Sigla != cenario.UfDestino))
        {
            throw new CenarioInvalidoException("A rota contém uma UF desconhecida.");
        }

        if (Catalogo.Anos.All(a => a.Ano != cenario.Ano))
        {
            throw new CenarioInvalidoException("O ano de referência não é aceito por esta versão.");
        }

        if (Catalogo.RegimesPagadora.All(r => r.Id != cenario.RegimePagadora))
        {
            throw new CenarioInvalidoException("O regime de crédito da empresa não é reconhecido.");
        }

        if (cenario.Mes is < 1 or > 12)
        {
            throw new CenarioInvalidoException("O mês do cenário deve estar entre 1 e 12.");
        }

        if (cenario.Dias is < 1 or > 31)
        {
            throw new CenarioInvalidoException("Os dias faturáveis devem estar entre 1 e 31.");
        }
    }

    public static string NomeArquivo(Cenario cenario) =>
        $"cenario-{cenario.UfOrigem.ToLowerInvariant()}-{cenario.UfDestino.ToLowerInvariant()}-{cenario.Ano}.json";

    private sealed class DocumentoCenario
    {
        public string Formato { get; init; } = ServicoCenarios.Formato;
        public int Versao { get; init; } = VersaoAtual;
        public DateTimeOffset SalvoEm { get; init; }
        public AplicativoInfo? Aplicativo { get; init; }
        public Cenario? Cenario { get; init; }
    }
}
