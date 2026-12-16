using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record BankAccountIntegration
{
    [JsonPropertyName("holderName")]
    public required string HolderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of holder on a funding source.
    /// </summary>
    [JsonPropertyName("holderType")]
    public required BankAccountHolderType HolderType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("accountNumber")]
    public required string AccountNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bank account type.
    /// </summary>
    [JsonPropertyName("bankAccountType")]
    public required BankAccountType BankAccountType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("routingNumber")]
    public required string RoutingNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
