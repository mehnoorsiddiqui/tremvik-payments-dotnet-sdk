using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Descriptions of any field validations that failed while parsing the deposit account payload.
/// </summary>
public record DepositAccountValidationErrorError
{
    /// <summary>
    /// An error describing why the X-Source-System header was missing or unsupported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceSystem")]
    public string? SourceSystem { get; init; }

    /// <summary>
    /// An error describing why the request body could not be parsed for the given source system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
