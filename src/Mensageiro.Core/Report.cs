using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Mensageiro.Core;

public sealed class Report
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("descricao")]
    public string Descricao { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public string Data { get; set; } = string.Empty;

    [JsonPropertyName("nomeEmpresa")]
    public string NomeEmpresa { get; set; } = string.Empty;

    [JsonPropertyName("cnpj")]
    public string Cnpj { get; set; } = string.Empty;

    [JsonPropertyName("informacoes")]
    public string Informacoes { get; set; } = string.Empty;

    [JsonPropertyName("criadoPor")]
    public string CriadoPor { get; set; } = string.Empty;

    public string CnpjFormatado
    {
        get
        {
            var digits = Regex.Replace(Cnpj ?? string.Empty, @"\D", string.Empty);
            if (digits.Length != 14)
            {
                return Cnpj ?? string.Empty;
            }

            return $"{digits[..2]}.{digits[2..5]}.{digits[5..8]}/{digits[8..12]}-{digits[12..]}";
        }
    }

    public string ToText()
    {
        return
            $"Nome do relatorio: {Nome}\n" +
            $"Criado por:{CriadoPor}\n" +
            $"Nome Empresa: {NomeEmpresa}\n" +
            $"CNPJ: {CnpjFormatado}\n" +
            $"Data: {Data}\n" +
            $"Descrição: {Descricao}\n" +
            $"Informações: {Informacoes}";
    }

    public string ToJsonLine() => JsonSerializer.Serialize(this, JsonOptions);

    public static Report? FromJsonLine(string json) =>
        JsonSerializer.Deserialize<Report>(json, JsonOptions);
}
