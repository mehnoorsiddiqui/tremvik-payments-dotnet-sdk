using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record ReversedWithVoid
{
    /// <summary>
    /// Void of a payment.
    /// </summary>
    [JsonPropertyName("void")]
    public required VoidModel Void
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
