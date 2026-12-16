using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreatePaymentDestinationCard
{
    /// <summary>
    /// An optional override of the default card statement descriptor for a payment. Accounts must be enabled by Tremvik to set this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicDescriptor")]
    [StringLength(22, MinimumLength = 4)]
    public string? DynamicDescriptor { get; init; }

    /// <summary>
    /// The scheduled date and time for the payment to be delivered. This field is only valid for card-credit payments. Must be between 24 and 48 hours in the future in production. In sandbox mode, any future time up to 48 hours is accepted so integrations can test deferred delivery using the sandbox test cards with relaxed wait times.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledDeliveryOn")]
    public DateTimeOffset? ScheduledDeliveryOn { get; init; }

    /// <summary>
    /// An optional field to specify the type of card payout, used to route the payment with the appropriate business application identifier (BAI).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payoutType")]
    public CardPayoutType? PayoutType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
