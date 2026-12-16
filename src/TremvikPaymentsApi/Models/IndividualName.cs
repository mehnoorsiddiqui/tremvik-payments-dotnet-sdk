using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

public record IndividualName
{
    /// <summary>
    /// The individual's first given name.
    /// </summary>
    [JsonPropertyName("firstName")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!-]*")]
    public required string FirstName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The individual's second given name, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("middleName")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!-]*")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// The individual's family name.
    /// </summary>
    [JsonPropertyName("lastName")]
    [MaxLength(64)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!-]*")]
    public required string LastName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Suffix of a given name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suffix")]
    [MaxLength(20)]
    [RegularExpression("[À-ÖØ-öø-ÿ\"'(),.0-9A-Za-z~ &!-]*")]
    public string? Suffix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
