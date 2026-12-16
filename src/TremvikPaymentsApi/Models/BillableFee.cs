using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record BillableFee
{
    /// <summary>
    /// A unique identifier for a Tremvik resource. Supports UUID format (xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx) or typed format with base32-encoded UUID and type suffix (e.g., kuoaydiojf7uszaokc2ggnaaaa_xfer).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billableFeeId")]
    [MaxLength(36)]
    public string? BillableFeeId { get; init; }

    /// <summary>
    /// A unique code identifying a charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billableEvent")]
    public string? BillableEvent { get; init; }

    /// <summary>
    /// Specifies the name of the fee that will be billed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeName")]
    public string? FeeName { get; init; }

    /// <summary>
    /// Specifies the pricing model used for the calculation of the final fee.
    /// </summary>
    [JsonPropertyName("feeModel")]
    public required FeeModel FeeModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("feeCategory")]
    public required FeeCategory FeeCategory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Defines the specific parameters used for fee calculation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeProperties")]
    public FeeProperties? FeeProperties { get; init; }

    /// <summary>
    /// Defines the specific conditions that must be met for the fee to be applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("feeConditions")]
    public IReadOnlyDictionary<string, JsonElement>? FeeConditions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BillableFee? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BillableFeeId.ValueEquals(other.BillableFeeId)
            && BillableEvent.ValueEquals(other.BillableEvent)
            && FeeName.ValueEquals(other.FeeName)
            && FeeModel.ValueEquals(other.FeeModel)
            && FeeCategory.ValueEquals(other.FeeCategory)
            && FeeProperties.ValueEquals(other.FeeProperties)
            && FeeConditions.ValueEquals(other.FeeConditions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BillableFeeId);
        hash.AddValue(BillableEvent);
        hash.AddValue(FeeName);
        hash.AddValue(FeeModel);
        hash.AddValue(FeeCategory);
        hash.AddValue(FeeProperties);
        hash.AddValue(FeeConditions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
