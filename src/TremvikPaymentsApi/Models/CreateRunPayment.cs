using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Defines the attributes of a payment.
/// </summary>
public record CreateRunPayment
{
    /// <summary>
    /// An amount of money as a whole number of the currency's smallest unit (cents for USD).
    /// </summary>
    [JsonPropertyName("amount")]
    public required Amount Amount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional sales tax amount. This amount is included in the total payment amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salesTaxAmount")]
    public Amount? SalesTaxAmount { get; init; }

    [JsonPropertyName("destination")]
    public required SchedulePaymentMethod Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("partnerAccountId")]
    public required string PartnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source")]
    public required SchedulePaymentMethod Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Simple description to place on the payment.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional collection of line items for a scheduled payment.
    /// When line items are provided their total must equal <c>amount</c> minus <c>salesTaxAmount</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineItems")]
    public CreateScheduledPaymentLineItems? LineItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
