using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Core.Validation.Attributes;

namespace TremvikPaymentsApi.Models;

public record BaseProductOptionGroup
{
    [JsonPropertyName("name")]
    [MaxLength(100)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed description of the option group.
    /// <list type="bullet">
    ///   <item><description>Must be valid UTF-8 text</description></item>
    ///   <item><description>Supports Markdown for formatting</description></item>
    ///   <item><description>HTML is not permitted and will be rejected</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(500)]
    public string? Description { get; init; }

    /// <summary>
    /// The minimum number of options that must be selected from this group.
    /// <para>
    /// A value of 0 indicates that no selection from this group is required.
    /// </para>
    /// </summary>
    [JsonPropertyName("minSelect")]
    public required int MinSelect { get; init; }

    /// <summary>
    /// The maximum number of options that can be selected from this group.
    /// </summary>
    [JsonPropertyName("maxSelect")]
    [Minimum(1)]
    public required int MaxSelect { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
