using System.Text.Json.Serialization;
using FreteLiquido.Core.Modelos;
using FreteLiquido.Desktop.Api;

namespace FreteLiquido.Desktop.Modelos;

/// <summary>
/// Cenário completo da Norte, independente da tela. É o formato salvo em disco e
/// exportado no relatório: se a interface mudar, o cenário continua legível.
/// </summary>
public sealed record Cenario(
    string Nome,
    decimal ValorFrete,
    string Perfil,
    string TipoOperacao,
    string UfOrigem,
    string UfDestino,
    int Ano,
    string RegimePagadora,
    int Mes,
    int Dias)
{
    [JsonIgnore]
    public string Resumo =>
        $"{UfOrigem} → {UfDestino} · {Catalogo.Modalidade(Perfil).Curto} · {Ano}";

    public ConsultaNorte ParaConsulta() => new(
        ValorFrete,
        Perfil,
        TipoOperacao,
        UfOrigem,
        UfDestino,
        Ano,
        RegimePagadora,
        Mes,
        Dias);

    public static Cenario De(ConsultaNorte consulta, string? nome = null) => new(
        string.IsNullOrWhiteSpace(nome)
            ? $"{consulta.UfOrigem} → {consulta.UfDestino} · {consulta.AnoAlvo}"
            : nome.Trim(),
        consulta.ValorFrete,
        consulta.Perfil,
        consulta.TipoOperacao,
        consulta.UfOrigem,
        consulta.UfDestino,
        consulta.AnoAlvo,
        consulta.RegimePagadora,
        consulta.Mes,
        consulta.Dias);
}

/// <summary>Identificação do aplicativo no JSON salvo.</summary>
public sealed record AplicativoInfo(string Nome, string Versao);
