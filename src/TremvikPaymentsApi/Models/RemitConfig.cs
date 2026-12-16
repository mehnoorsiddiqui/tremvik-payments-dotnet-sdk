using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record RemitConfig
{
    [JsonPropertyName("remitConfigId")]
    public required string RemitConfigId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("purseId")]
    public required string PurseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required RemitConfigStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment method used to push or pull funds to a bank account.
    /// The push payment method can only be ach-credit-regular, ach-credit-same-day, Realtime-credit, or express-bank-credit. The pull payment method can only be ach-debit-load.
    /// </summary>
    [JsonPropertyName("pushPaymentMethod")]
    public required RemitConfigPaymentMethod PushPaymentMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment method used to push or pull funds to a bank account.
    /// The push payment method can only be ach-credit-regular, ach-credit-same-day, Realtime-credit, or express-bank-credit. The pull payment method can only be ach-debit-load.
    /// </summary>
    [JsonPropertyName("pullPaymentMethod")]
    public required RemitConfigPaymentMethod PullPaymentMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional field to specify an amount to maintain in the purse. This is a decimal-formatted numerical string that represents up to 2 decimal place precision. In USD for example, 12.34 is $12.34 and 0.99 is $0.99. If not supplied, the default is 0.00.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumBalance")]
    [RegularExpression("^\\d+\\.\\d{1,2}$")]
    public string? MinimumBalance { get; init; }

    /// <summary>
    /// The text that appears on the banking statement. The default descriptor is a 10 character ID if an override is not set in the remit configs statementDescriptor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statementDescriptor")]
    [StringLength(10, MinimumLength = 4)]
    public string? StatementDescriptor { get; init; }

    /// <summary>
    /// A configured purse-level override of the time of day the remit runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public RemitConfigSchedule? Schedule { get; init; }

    /// <summary>
    /// An array of fields that are locked. To request updates, please contact Tremvik support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lockedFields")]
    public IReadOnlyList<string>? LockedFields { get; init; }

    [JsonPropertyName("createdOn")]
    public required DateTimeOffset CreatedOn { get; init; }

    [JsonPropertyName("updatedOn")]
    public required DateTimeOffset UpdatedOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemitConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RemitConfigId.ValueEquals(other.RemitConfigId)
            && PurseId.ValueEquals(other.PurseId)
            && Status.ValueEquals(other.Status)
            && PushPaymentMethod.ValueEquals(other.PushPaymentMethod)
            && PullPaymentMethod.ValueEquals(other.PullPaymentMethod)
            && MinimumBalance.ValueEquals(other.MinimumBalance)
            && StatementDescriptor.ValueEquals(other.StatementDescriptor)
            && Schedule.ValueEquals(other.Schedule)
            && LockedFields.ValueEquals(other.LockedFields)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && UpdatedOn.ValueEquals(other.UpdatedOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RemitConfigId);
        hash.AddValue(PurseId);
        hash.AddValue(Status);
        hash.AddValue(PushPaymentMethod);
        hash.AddValue(PullPaymentMethod);
        hash.AddValue(MinimumBalance);
        hash.AddValue(StatementDescriptor);
        hash.AddValue(Schedule);
        hash.AddValue(LockedFields);
        hash.AddValue(CreatedOn);
        hash.AddValue(UpdatedOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
