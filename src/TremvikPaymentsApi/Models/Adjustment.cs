using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// An adjustment to a purse.
/// </summary>
public record Adjustment
{
    [JsonPropertyName("adjustmentId")]
    public required string AdjustmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("purseId")]
    public required string PurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An amount of money as a decimal string, for example "12.50" (twelve dollars and fifty cents).
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
