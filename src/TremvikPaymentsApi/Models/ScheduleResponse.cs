using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record ScheduleResponse
{
    /// <summary>
    /// Simple description to place on the payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("destinationAccountId")]
    public required string DestinationAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operating mode for an account.
    /// </summary>
    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("occurrences")]
    public IReadOnlyList<OccurrencesResponse>? Occurrences { get; init; }

    [JsonPropertyName("ownerAccountId")]
    public required string OwnerAccountId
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recur")]
    public RecurResponse? Recur { get; init; }

    [JsonPropertyName("scheduleId")]
    public required string ScheduleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sourceAccountId")]
    public required string SourceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledOn")]
    public DateTimeOffset? DisabledOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScheduleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && DestinationAccountId.ValueEquals(other.DestinationAccountId)
            && Mode.ValueEquals(other.Mode)
            && Occurrences.ValueEquals(other.Occurrences)
            && OwnerAccountId.ValueEquals(other.OwnerAccountId)
            && PartnerAccountId.ValueEquals(other.PartnerAccountId)
            && Recur.ValueEquals(other.Recur)
            && ScheduleId.ValueEquals(other.ScheduleId)
            && SourceAccountId.ValueEquals(other.SourceAccountId)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && DisabledOn.ValueEquals(other.DisabledOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(DestinationAccountId);
        hash.AddValue(Mode);
        hash.AddValue(Occurrences);
        hash.AddValue(OwnerAccountId);
        hash.AddValue(PartnerAccountId);
        hash.AddValue(Recur);
        hash.AddValue(ScheduleId);
        hash.AddValue(SourceAccountId);
        hash.AddValue(CreatedOn);
        hash.AddValue(UpdatedOn);
        hash.AddValue(DisabledOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
