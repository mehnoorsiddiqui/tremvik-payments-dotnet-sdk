using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A proposed payment to check: its source, destination and amount.
/// </summary>
public record CreatePaymentRoutes
{
    /// <summary>
    /// The side that would pay. Give its <c>paymentMethodId</c>, or its <c>accountId</c> to see all its options.
    /// </summary>
    [JsonPropertyName("source")]
    public required SourceDestinationOptions Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The side that would be paid. Give its <c>paymentMethodId</c>, or its <c>accountId</c> to see all its options.
    /// </summary>
    [JsonPropertyName("destination")]
    public required SourceDestinationOptions Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How much the proposed payment would be for.
    /// </summary>
    [JsonPropertyName("amount")]
    public required AmountDecimal Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
