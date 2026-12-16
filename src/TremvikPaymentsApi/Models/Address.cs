using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record Address
{
    [JsonPropertyName("addressLine1")]
    [MaxLength(60)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public required string AddressLine1
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addressLine2")]
    [MaxLength(32)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public string? AddressLine2 { get; init; }

    [JsonPropertyName("city")]
    [MaxLength(32)]
    [RegularExpression("[a-zA-Z0-9,.\\/?:'\"|~!@#$%^&*()+_= -]+")]
    public required string City
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("stateOrProvince")]
    [MaxLength(2)]
    public required string StateOrProvince
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("postalCode")]
    [MaxLength(5)]
    public required string PostalCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("country")]
    [MaxLength(2)]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
