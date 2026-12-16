using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models.Enums;

namespace TremvikPaymentsApi.Models;

public record Document
{
    [JsonPropertyName("documentId")]
    public required string DocumentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Types of documents that can be uploaded.
    /// </summary>
    [JsonPropertyName("type")]
    public required DocumentType Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The document's MIME type.
    /// </summary>
    [JsonPropertyName("contentType")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional array of errors encountered during automated parsing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parseErrors")]
    public IReadOnlyList<string>? ParseErrors { get; init; }

    [JsonPropertyName("uploadedAt")]
    public required DateTimeOffset UploadedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Document? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentId.ValueEquals(other.DocumentId)
            && Type.ValueEquals(other.Type)
            && ContentType.ValueEquals(other.ContentType)
            && ParseErrors.ValueEquals(other.ParseErrors)
            && UploadedAt.ValueEquals(other.UploadedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentId);
        hash.AddValue(Type);
        hash.AddValue(ContentType);
        hash.AddValue(ParseErrors);
        hash.AddValue(UploadedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
