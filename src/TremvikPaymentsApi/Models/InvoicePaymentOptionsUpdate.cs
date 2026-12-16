using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Payment options to update on an invoice.
/// </summary>
public record InvoicePaymentOptionsUpdate
{
    /// <summary>
    /// Payment methods the customer can use to pay the invoice. Omit to leave unchanged. Set to null to allow all methods the merchant supports. The request is rejected if a listed method is not supported by the merchant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedMethods")]
    [MinLength(1)]
    public IReadOnlyList<CollectionPaymentMethodType>? AllowedMethods { get; init; }

    /// <summary>
    /// Options for payment links used to collect a card payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardDetails")]
    public CardPaymentDetails? CardDetails { get; init; }

    /// <summary>
    /// Options for payment links used to collect an ACH payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achDetails")]
    public AchPaymentDetails? AchDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvoicePaymentOptionsUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedMethods.ValueEquals(other.AllowedMethods)
            && CardDetails.ValueEquals(other.CardDetails)
            && AchDetails.ValueEquals(other.AchDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedMethods);
        hash.AddValue(CardDetails);
        hash.AddValue(AchDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
