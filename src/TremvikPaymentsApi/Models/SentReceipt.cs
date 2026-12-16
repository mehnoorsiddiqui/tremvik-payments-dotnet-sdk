using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record SentReceipt
{
    /// <summary>
    /// Unique identifier for the receipt.
    /// </summary>
    [JsonPropertyName("receiptId")]
    public required string ReceiptId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The idempotency key used when creating the receipt.
    /// </summary>
    [JsonPropertyName("idempotencyKey")]
    public required string IdempotencyKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the receipt was sent.
    /// </summary>
    [JsonPropertyName("sentOn")]
    public required DateTimeOffset SentOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
