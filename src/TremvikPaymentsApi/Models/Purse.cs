using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A Tremvik purse to store funds for payments.
/// </summary>
public record Purse
{
    [JsonPropertyName("purseId")]
    public required string PurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("availableBalance")]
    public required PurseAvailableBalance AvailableBalance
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

    /// <summary>
    /// Name of the purse
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of a purse.
    ///   - <c>active</c>: The purse is available for use and has an enabled payment method.
    ///   - <c>closed</c>: The purse is no longer active and the corresponding payment method has been disabled.
    /// </summary>
    [JsonPropertyName("status")]
    public required PurseStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of a purse.
    ///   - <c>default</c>: The system-generated purse automatically created when an account is granted the purse feature.
    ///   - <c>general</c>: An additional, user-defined purse created via API or Dashboard.
    ///   - <c>card-program</c>: The system-generated purse automatically created when an account is granted the card-program feature.
    /// </summary>
    [JsonPropertyName("purseType")]
    public required PurseType PurseType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the purse
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Free-form key-value pair list. Useful for storing information that is not captured elsewhere.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, string>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("closedOn")]
    public DateTimeOffset? ClosedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Purse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PurseId.ValueEquals(other.PurseId)
            && AvailableBalance.ValueEquals(other.AvailableBalance)
            && PartnerAccountId.ValueEquals(other.PartnerAccountId)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && PurseType.ValueEquals(other.PurseType)
            && Description.ValueEquals(other.Description)
            && Metadata.ValueEquals(other.Metadata)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && ClosedOn.ValueEquals(other.ClosedOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PurseId);
        hash.AddValue(AvailableBalance);
        hash.AddValue(PartnerAccountId);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(PurseType);
        hash.AddValue(Description);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedOn);
        hash.AddValue(ClosedOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
