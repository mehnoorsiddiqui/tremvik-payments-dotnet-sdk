using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A transaction that funds or deducts from the purse.
/// </summary>
public record PurseTransaction
{
    [JsonPropertyName("purseId")]
    public required string PurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("transactionID")]
    public required string TransactionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("transactionType")]
    public required PurseTransactionType TransactionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sourceType")]
    public required PurseTransactionSourceType SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Tremvik object to which this transaction is related.
    /// </summary>
    [JsonPropertyName("sourceId")]
    public required string SourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required PurseTransactionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Detailed description of the transaction.
    /// </summary>
    [JsonPropertyName("memo")]
    public required string Memo
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedOn")]
    public DateTimeOffset? CompletedOn { get; init; }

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
    /// The total transaction amount. The amount is in the smallest unit of the specified currency. In USD this is cents, for example, $12.04 is 1204 and $0.99 is 99.
    /// </summary>
    [JsonPropertyName("grossAmount")]
    public required long GrossAmount { get; init; }

    /// <summary>
    /// The total transaction amount. Same as <c>grossAmount</c>, but a decimal-formatted numerical string that represents up to 9 decimal place precision. In USD for example, 12.987654321 is $12.987654321 and 0.9987634521 is $0.9987634521.
    /// </summary>
    [JsonPropertyName("grossAmountDecimal")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public required string GrossAmountDecimal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total fees paid for the transaction. The value is in the smallest unit of the specified currency. In USD this is cents, for example, $12.04 is 1204 and $0.99 is 99.
    /// </summary>
    [JsonPropertyName("fee")]
    public required long Fee { get; init; }

    /// <summary>
    /// The IDs of the fees paid for the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeIds")]
    public IReadOnlyList<string>? FeeIds { get; init; }

    /// <summary>
    /// Total fees paid for the transaction. Same as <c>fee</c>, but a decimal-formatted numerical string that represents up to 9 decimal place precision. In USD for example, 12.987654321 is $12.987654321 and 0.9987634521 is $0.9987634521.
    /// </summary>
    [JsonPropertyName("feeDecimal")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public required string FeeDecimal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Net amount is the gross amount less fees paid, and the amount that affects the purse's balance. The amount is in the smallest unit of the specified currency. In USD this is cents, for example, $12.04 is 1204 and $0.99 is 99.
    /// </summary>
    [JsonPropertyName("netAmount")]
    public required long NetAmount { get; init; }

    /// <summary>
    /// Net amount is the gross amount less fees paid, and the amount that affects the purse's balance. Same as <c>netAmount</c>, but a decimal-formatted numerical string that represents up to 9 decimal place precision. In USD for example, 12.987654321 is $12.987654321 and 0.9987634521 is $0.9987634521.
    /// </summary>
    [JsonPropertyName("netAmountDecimal")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public required string NetAmountDecimal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The purse's total available balance after recording a completed transaction. The value is in the smallest unit of the specified currency. In USD this is cents, for example, $12.04 is 1204 and $0.99 is 99.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableBalance")]
    public long? AvailableBalance { get; init; }

    /// <summary>
    /// The purse's total available balance after recording a completed transaction. Same as <c>availableBalance</c>, but a decimal-formatted numerical string that represents up to 9 decimal place precision. In USD for example, 12.987654321 is $12.987654321 and 0.9987634521 is $0.9987634521.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availableBalanceDecimal")]
    [RegularExpression("^\\d+\\.\\d{1,9}$")]
    public string? AvailableBalanceDecimal { get; init; }

    /// <summary>
    /// ID of the remit this transaction accrued in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remitId")]
    public string? RemitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurseTransaction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PurseId.ValueEquals(other.PurseId)
            && TransactionId.ValueEquals(other.TransactionId)
            && TransactionType.ValueEquals(other.TransactionType)
            && SourceType.ValueEquals(other.SourceType)
            && SourceId.ValueEquals(other.SourceId)
            && Status.ValueEquals(other.Status)
            && Memo.ValueEquals(other.Memo)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && CompletedOn.ValueEquals(other.CompletedOn)
            && Currency.ValueEquals(other.Currency)
            && GrossAmount.ValueEquals(other.GrossAmount)
            && GrossAmountDecimal.ValueEquals(other.GrossAmountDecimal)
            && Fee.ValueEquals(other.Fee)
            && FeeIds.ValueEquals(other.FeeIds)
            && FeeDecimal.ValueEquals(other.FeeDecimal)
            && NetAmount.ValueEquals(other.NetAmount)
            && NetAmountDecimal.ValueEquals(other.NetAmountDecimal)
            && AvailableBalance.ValueEquals(other.AvailableBalance)
            && AvailableBalanceDecimal.ValueEquals(other.AvailableBalanceDecimal)
            && RemitId.ValueEquals(other.RemitId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PurseId);
        hash.AddValue(TransactionId);
        hash.AddValue(TransactionType);
        hash.AddValue(SourceType);
        hash.AddValue(SourceId);
        hash.AddValue(Status);
        hash.AddValue(Memo);
        hash.AddValue(CreatedOn);
        hash.AddValue(CompletedOn);
        hash.AddValue(Currency);
        hash.AddValue(GrossAmount);
        hash.AddValue(GrossAmountDecimal);
        hash.AddValue(Fee);
        hash.AddValue(FeeIds);
        hash.AddValue(FeeDecimal);
        hash.AddValue(NetAmount);
        hash.AddValue(NetAmountDecimal);
        hash.AddValue(AvailableBalance);
        hash.AddValue(AvailableBalanceDecimal);
        hash.AddValue(RemitId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
