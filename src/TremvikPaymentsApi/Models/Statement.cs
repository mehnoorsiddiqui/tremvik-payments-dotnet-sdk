using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A billing statement for a Tremvik account.
/// </summary>
public record Statement
{
    /// <summary>
    /// The unique identifier for the statement.
    /// </summary>
    [JsonPropertyName("statementId")]
    [MaxLength(36)]
    public required string StatementId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the statement.
    /// </summary>
    [JsonPropertyName("statementName")]
    public required string StatementName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the statement file.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the statement file in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; init; }

    /// <summary>
    /// The start date and time of the billing period.
    /// </summary>
    [JsonPropertyName("billingPeriodStartDateTime")]
    public required DateTimeOffset BillingPeriodStartDateTime { get; init; }

    /// <summary>
    /// The end date and time of the billing period.
    /// </summary>
    [JsonPropertyName("billingPeriodEndDateTime")]
    public required DateTimeOffset BillingPeriodEndDateTime { get; init; }

    /// <summary>
    /// List of subscription IDs associated with this statement.
    /// </summary>
    [JsonPropertyName("subscriptionIds")]
    public required IReadOnlyList<string> SubscriptionIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A summary of all fees included in a statement.
    /// </summary>
    [JsonPropertyName("summary")]
    public required BillingSummary Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed breakdown of card acquiring fees by card brand.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardAcquiringFees")]
    public CardAcquiringFees? CardAcquiringFees { get; init; }

    /// <summary>
    /// A detailed breakdown of ACH fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("achFees")]
    public AchFees? AchFees { get; init; }

    /// <summary>
    /// A detailed breakdown of instant payment fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instantPaymentFees")]
    public InstantPaymentFees? InstantPaymentFees { get; init; }

    /// <summary>
    /// A detailed breakdown of platform fees. This field is deprecated and will be removed in a future release. Use accountFees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFees")]
    public PlatformFees? PlatformFees { get; init; }

    /// <summary>
    /// A detailed breakdown of account fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountFees")]
    public AccountFees? AccountFees { get; init; }

    /// <summary>
    /// A detailed breakdown of other card-related fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherCardFees")]
    public OtherCardFees? OtherCardFees { get; init; }

    /// <summary>
    /// Monthly partner costs that are charged separately and not included in residual subtotal (e.g. platform fees, minimums).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partnerFees")]
    public PartnerFees? PartnerFees { get; init; }

    /// <summary>
    /// A detailed breakdown of adjustment (correction) fees by fee name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adjustments")]
    public AdjustmentFees? Adjustments { get; init; }

    /// <summary>
    /// The date and time the statement was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    /// <summary>
    /// The date and time the statement was last updated.
    /// </summary>
    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Statement? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StatementId.ValueEquals(other.StatementId)
            && StatementName.ValueEquals(other.StatementName)
            && FileName.ValueEquals(other.FileName)
            && FileSize.ValueEquals(other.FileSize)
            && BillingPeriodStartDateTime.ValueEquals(other.BillingPeriodStartDateTime)
            && BillingPeriodEndDateTime.ValueEquals(other.BillingPeriodEndDateTime)
            && SubscriptionIds.ValueEquals(other.SubscriptionIds)
            && Summary.ValueEquals(other.Summary)
            && CardAcquiringFees.ValueEquals(other.CardAcquiringFees)
            && AchFees.ValueEquals(other.AchFees)
            && InstantPaymentFees.ValueEquals(other.InstantPaymentFees)
            && PlatformFees.ValueEquals(other.PlatformFees)
            && AccountFees.ValueEquals(other.AccountFees)
            && OtherCardFees.ValueEquals(other.OtherCardFees)
            && PartnerFees.ValueEquals(other.PartnerFees)
            && Adjustments.ValueEquals(other.Adjustments)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StatementId);
        hash.AddValue(StatementName);
        hash.AddValue(FileName);
        hash.AddValue(FileSize);
        hash.AddValue(BillingPeriodStartDateTime);
        hash.AddValue(BillingPeriodEndDateTime);
        hash.AddValue(SubscriptionIds);
        hash.AddValue(Summary);
        hash.AddValue(CardAcquiringFees);
        hash.AddValue(AchFees);
        hash.AddValue(InstantPaymentFees);
        hash.AddValue(PlatformFees);
        hash.AddValue(AccountFees);
        hash.AddValue(OtherCardFees);
        hash.AddValue(PartnerFees);
        hash.AddValue(Adjustments);
        hash.AddValue(CreatedOn);
        hash.AddValue(UpdatedOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
