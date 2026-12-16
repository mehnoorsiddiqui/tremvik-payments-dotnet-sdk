using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// Request to complete the trial-deposit verification workflow.
/// </summary>
public record CompleteTrialDeposits
{
    /// <summary>
    /// Two positive integers, in cents, equal to the values of the trial-deposits sent to the bank account.
    /// </summary>
    [JsonPropertyName("amounts")]
    public required IReadOnlyList<int> Amounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompleteTrialDeposits? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Amounts.ValueEquals(other.Amounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Amounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
