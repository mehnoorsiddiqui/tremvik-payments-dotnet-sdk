using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Describes the bank account to link to the Tremvik account.
/// </summary>
public record BankAccountPayload
{
    [JsonPropertyName("account")]
    public required BankAccountIntegration Account
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Requests a synchronous risk-verification attempt on create or re-link. Only honored for
    /// allowlisted calling accounts; ignored otherwise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestRiskVerification")]
    public bool? RequestRiskVerification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
