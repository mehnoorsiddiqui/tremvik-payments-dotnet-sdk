using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CompleteBankAccountVerification
{
    /// <summary>
    /// Code provided by user from their bank account transactions
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
