using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Tremvik fee charged to an account involved in a payment.
/// </summary>
public record TremvikFee
{
    /// <summary>
    /// ID of the account that fees were charged to.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the account charged was the partner, source, or destination of the payment.
    /// </summary>
    [JsonPropertyName("paymentParty")]
    public required PaymentParty PaymentParty
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total amount of fees charged to the account.
    /// </summary>
    [JsonPropertyName("totalAmount")]
    public required AmountDecimal TotalAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of fee IDs that sum to the totalAmount.
    /// </summary>
    [JsonPropertyName("feeIds")]
    public required IReadOnlyList<string> FeeIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TremvikFee? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && PaymentParty.ValueEquals(other.PaymentParty)
            && TotalAmount.ValueEquals(other.TotalAmount)
            && FeeIds.ValueEquals(other.FeeIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(PaymentParty);
        hash.AddValue(TotalAmount);
        hash.AddValue(FeeIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
