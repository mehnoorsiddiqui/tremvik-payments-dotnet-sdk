using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record Remit
{
    [JsonPropertyName("remitId")]
    public required string RemitId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required RemitStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total net amount of purse transactions accrued in the remit.
    /// </summary>
    [JsonPropertyName("accruedAmount")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public required string AccruedAmount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount remaining in the purse after the remit payment completes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("residualBalance")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public string? ResidualBalance { get; init; }

    /// <summary>
    /// A 3-letter ISO 4217 currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    [RegularExpression("^[A-Za-z]{3}$")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date-time the remit began accruing transactions.
    /// </summary>
    [JsonPropertyName("accrualStartedOn")]
    public required DateTimeOffset AccrualStartedOn { get; init; }

    /// <summary>
    /// The date-time the remit stopped accruing transactions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accrualEndedOn")]
    public DateTimeOffset? AccrualEndedOn { get; init; }

    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pushPaymentMethodId")]
    public string? PushPaymentMethodId { get; init; }

    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullPaymentMethodId")]
    public string? PullPaymentMethodId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentId")]
    public string? PaymentId { get; init; }

    /// <summary>
    /// Amount that is paid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentAmount")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public string? PaymentAmount { get; init; }

    /// <summary>
    /// The text that appears on the banking statement. The default descriptor is a 10 character ID if an override is not set in the remit configs statementDescriptor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statementDescriptor")]
    [StringLength(10, MinimumLength = 4)]
    public string? StatementDescriptor { get; init; }

    /// <summary>
    /// The subtotal of each transaction type contributing to the remit's accrued amount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subtotals")]
    public IReadOnlyList<RemitSubtotal>? Subtotals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Remit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RemitId.ValueEquals(other.RemitId)
            && Status.ValueEquals(other.Status)
            && AccruedAmount.ValueEquals(other.AccruedAmount)
            && ResidualBalance.ValueEquals(other.ResidualBalance)
            && Currency.ValueEquals(other.Currency)
            && AccrualStartedOn.ValueEquals(other.AccrualStartedOn)
            && AccrualEndedOn.ValueEquals(other.AccrualEndedOn)
            && PushPaymentMethodId.ValueEquals(other.PushPaymentMethodId)
            && PullPaymentMethodId.ValueEquals(other.PullPaymentMethodId)
            && PaymentId.ValueEquals(other.PaymentId)
            && PaymentAmount.ValueEquals(other.PaymentAmount)
            && StatementDescriptor.ValueEquals(other.StatementDescriptor)
            && Subtotals.ValueEquals(other.Subtotals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RemitId);
        hash.AddValue(Status);
        hash.AddValue(AccruedAmount);
        hash.AddValue(ResidualBalance);
        hash.AddValue(Currency);
        hash.AddValue(AccrualStartedOn);
        hash.AddValue(AccrualEndedOn);
        hash.AddValue(PushPaymentMethodId);
        hash.AddValue(PullPaymentMethodId);
        hash.AddValue(PaymentId);
        hash.AddValue(PaymentAmount);
        hash.AddValue(StatementDescriptor);
        hash.AddValue(Subtotals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
