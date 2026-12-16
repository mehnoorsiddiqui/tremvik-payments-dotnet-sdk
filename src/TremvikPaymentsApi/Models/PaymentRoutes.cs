using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.OneOf;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// The payment methods that could be used on each side of a proposed payment.
/// </summary>
public record PaymentRoutes
{
    /// <summary>
    /// Payment methods that could fund the payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceOptions")]
    public IReadOnlyList<SourceOption>? SourceOptions { get; init; }

    /// <summary>
    /// Payment methods that could receive the payment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationOptions")]
    public IReadOnlyList<SourceOption>? DestinationOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PaymentRoutes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceOptions.ValueEquals(other.SourceOptions)
            && DestinationOptions.ValueEquals(other.DestinationOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceOptions);
        hash.AddValue(DestinationOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
