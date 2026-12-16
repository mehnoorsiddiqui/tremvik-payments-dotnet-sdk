using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record CreateRemitConfig
{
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
    /// ID of the payment method.
    /// </summary>
    [JsonPropertyName("pushPaymentMethodId")]
    public required string PushPaymentMethodId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the payment method.
    /// </summary>
    [JsonPropertyName("pullPaymentMethodId")]
    public required string PullPaymentMethodId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The text that appears on the banking statement. The default descriptor is a 10 character ID if an override is not set in the remit configs statementDescriptor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statementDescriptor")]
    [StringLength(10, MinimumLength = 4)]
    public string? StatementDescriptor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumBalance")]
    [RegularExpression("^\\d+\\.\\d{1,2}$")]
    public string? MinimumBalance { get; init; }

    /// <summary>
    /// Overrides the time of day this purse's remit runs. Remits only run on US banking days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public RemitConfigSchedule? Schedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
