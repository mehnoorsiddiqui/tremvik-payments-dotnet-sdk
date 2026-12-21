using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Filters for the dispute list (GET /disputes).
/// </summary>
public record DisputeFilter
{
    /// <summary>
    /// Optional date-time parameter to filter all disputes created on and after the provided date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// Optional date-time parameter to filter all disputes created on and before the provided date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all disputes with respond by before this date-time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("respondStartDateTime")]
    public DateTimeOffset? RespondStartDateTime { get; init; }

    /// <summary>
    /// Optional date-time which exclusively filters all disputes with respond by before this date-time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("respondEndDateTime")]
    public DateTimeOffset? RespondEndDateTime { get; init; }

    /// <summary>
    /// Optional dispute status by which to filter the disputes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public DisputeStatus? Status { get; init; }

    /// <summary>
    /// Optional parameter to filter by merchant account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merchantAccountId")]
    public string? MerchantAccountId { get; init; }

    /// <summary>
    /// Optional parameter to filter by cardholder account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardholderAccountId")]
    public string? CardholderAccountId { get; init; }

    /// <summary>
    /// Optional parameter to filter by a list of dispute IDs.
    /// <para>
    /// Repeat <c>filter[disputeIds]</c> for several values, or separate them with commas.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disputeIds")]
    public IReadOnlyList<string>? DisputeIds { get; init; }

    /// <summary>
    /// Optional parameter to filter by a list of payment IDs.
    /// <para>
    /// Repeat <c>filter[paymentIds]</c> for several values, or separate them with commas.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentIds")]
    public IReadOnlyList<string>? PaymentIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisputeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartDateTime.ValueEquals(other.StartDateTime)
            && EndDateTime.ValueEquals(other.EndDateTime)
            && RespondStartDateTime.ValueEquals(other.RespondStartDateTime)
            && RespondEndDateTime.ValueEquals(other.RespondEndDateTime)
            && Status.ValueEquals(other.Status)
            && MerchantAccountId.ValueEquals(other.MerchantAccountId)
            && CardholderAccountId.ValueEquals(other.CardholderAccountId)
            && DisputeIds.ValueEquals(other.DisputeIds)
            && PaymentIds.ValueEquals(other.PaymentIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartDateTime);
        hash.AddValue(EndDateTime);
        hash.AddValue(RespondStartDateTime);
        hash.AddValue(RespondEndDateTime);
        hash.AddValue(Status);
        hash.AddValue(MerchantAccountId);
        hash.AddValue(CardholderAccountId);
        hash.AddValue(DisputeIds);
        hash.AddValue(PaymentIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
