using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record AddressUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressLine1")]
    [MaxLength(60)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? AddressLine1 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressLine2")]
    [MaxLength(32)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? AddressLine2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("city")]
    [MaxLength(32)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? City { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateOrProvince")]
    [MaxLength(2)]
    public string? StateOrProvince { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postalCode")]
    [MaxLength(5)]
    public string? PostalCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    [MaxLength(2)]
    public string? Country { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
