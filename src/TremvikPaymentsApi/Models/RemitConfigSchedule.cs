using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record RemitConfigSchedule
{
    /// <summary>
    /// Time of day the remit runs, in 24-hour <c>HH:mm</c> format. Must fall on a 15-minute mark (<c>:00</c>, <c>:15</c>, <c>:30</c>, <c>:45</c>).
    /// </summary>
    [JsonPropertyName("cutoffTime")]
    [RegularExpression("^([01]\\d|2[0-3]):(00|15|30|45)$")]
    public required string CutoffTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// IANA timezone for <c>cutoffTime</c>, such as <c>America/New_York</c> or <c>UTC</c>.
    /// </summary>
    [JsonPropertyName("timezone")]
    public required string Timezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How often the remit runs. Defaults to <c>daily</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frequency")]
    public RemitScheduleFrequency? Frequency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
