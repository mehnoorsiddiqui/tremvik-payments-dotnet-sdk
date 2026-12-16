using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Details of a specific interchange program fee.
/// </summary>
public record BillingInterchangeProgramFee
{
    /// <summary>
    /// The name of the interchange program.
    /// </summary>
    [JsonPropertyName("programName")]
    public required string ProgramName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of transactions for this program.
    /// </summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }

    /// <summary>
    /// The percentage rate for this program.
    /// </summary>
    [JsonPropertyName("percentageRate")]
    public required double PercentageRate { get; init; }

    /// <summary>
    /// The per-item rate for this program.
    /// </summary>
    [JsonPropertyName("perItemRate")]
    public required AmountDecimal PerItemRate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total fee amount for this program.
    /// </summary>
    [JsonPropertyName("total")]
    public required AmountDecimal Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total payment volume for this program.
    /// </summary>
    [JsonPropertyName("paymentVolume")]
    public required AmountDecimal PaymentVolume
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
