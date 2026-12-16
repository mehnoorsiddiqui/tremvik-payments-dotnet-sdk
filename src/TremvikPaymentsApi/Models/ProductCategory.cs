using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models;

/// <summary>
/// A product category from the product taxonomy.
/// </summary>
public record ProductCategory
{
    /// <summary>
    /// The unique identifier for the category.
    /// </summary>
    [JsonPropertyName("categoryId")]
    public required string CategoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The short display name of the category.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The full taxonomy path name of the category.
    /// </summary>
    [JsonPropertyName("fullName")]
    public required string FullName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The depth of the category in the taxonomy tree (1 = top-level).
    /// </summary>
    [JsonPropertyName("level")]
    public required int Level { get; init; }

    /// <summary>
    /// The identifier of the parent category, if any. Absent for top-level categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentId")]
    public string? ParentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
