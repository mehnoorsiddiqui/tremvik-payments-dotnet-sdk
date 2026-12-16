using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record CardCreditOptions
{
    /// <summary>
    /// An optional override of the default card statement descriptor for a payment. Accounts must be enabled by Tremvik to set this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dynamicDescriptor")]
    [StringLength(22, MinimumLength = 4)]
    public string? DynamicDescriptor { get; init; }

    /// <summary>
    /// The scheduled date and time for the card-credit payment to be delivered, as set when the payment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledDeliveryOn")]
    public DateTimeOffset? ScheduledDeliveryOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
