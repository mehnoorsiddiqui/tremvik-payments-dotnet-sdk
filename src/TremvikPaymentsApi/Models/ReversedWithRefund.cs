using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ReversedWithRefund
{
    /// <summary>
    /// Details of a card refund.
    /// </summary>
    [JsonPropertyName("refund")]
    public required CardAcquiringRefund Refund
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
