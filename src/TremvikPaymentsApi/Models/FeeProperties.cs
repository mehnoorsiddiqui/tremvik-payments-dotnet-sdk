using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Defines the specific parameters used for fee calculation.
/// </summary>
public record FeeProperties
{
    /// <summary>
    /// A fixed fee that is applied to the amount of each transaction in the <c>fixed</c> and <c>blended</c> fee models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixedAmount")]
    public AmountDecimal? FixedAmount { get; init; }

    /// <summary>
    /// A percentage fee that is applied to the amount of each transaction in the <c>blended</c> fee model, expressed as a decimal.
    /// <para>
    /// For example, 0.05% is '0.05'.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variableRate")]
    [RegularExpression("^[0-9]+.?[0-9]*$")]
    public string? VariableRate { get; init; }

    /// <summary>
    /// Specifies the minimum allowable spending for a single transaction, working as a transaction floor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minPerTransaction")]
    public AmountDecimal? MinPerTransaction { get; init; }

    /// <summary>
    /// Specifies the maximum allowable spending for a single transaction, working as a transaction ceiling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxPerTransaction")]
    public AmountDecimal? MaxPerTransaction { get; init; }

    /// <summary>
    /// Defines the volume ranges for tiered pricing models.
    /// </summary>
    [JsonPropertyName("volumeRanges")]
    public required IReadOnlyList<VolumeRange> VolumeRanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FeeProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FixedAmount.ValueEquals(other.FixedAmount)
            && VariableRate.ValueEquals(other.VariableRate)
            && MinPerTransaction.ValueEquals(other.MinPerTransaction)
            && MaxPerTransaction.ValueEquals(other.MaxPerTransaction)
            && VolumeRanges.ValueEquals(other.VolumeRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FixedAmount);
        hash.AddValue(VariableRate);
        hash.AddValue(MinPerTransaction);
        hash.AddValue(MaxPerTransaction);
        hash.AddValue(VolumeRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
