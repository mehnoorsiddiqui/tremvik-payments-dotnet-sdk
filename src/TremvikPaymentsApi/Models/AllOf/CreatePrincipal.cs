using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AllOf;

/// <summary>
/// All Of BaseType_CreatePrincipal, CreatePrincipal.
/// </summary>
[JsonConverter(typeof(CreatePrincipalConverter))]
public record CreatePrincipal
{
    public required BaseTypeCreatePrincipal BaseTypeCreatePrincipal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required CreatePrincipalProperties CreatePrincipalProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out BaseTypeCreatePrincipal baseTypeCreatePrincipal,
        out CreatePrincipalProperties createPrincipalProperties)
    {
        baseTypeCreatePrincipal = BaseTypeCreatePrincipal;
        createPrincipalProperties = CreatePrincipalProperties;
    }

    public static implicit operator BaseTypeCreatePrincipal(CreatePrincipal value) => value.BaseTypeCreatePrincipal;

    public static implicit operator CreatePrincipalProperties(CreatePrincipal value) => value.CreatePrincipalProperties;
}

file class CreatePrincipalConverter : JsonConverter<CreatePrincipal>
{
    public override CreatePrincipal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var baseTypeCreatePrincipal = root.Deserialize<BaseTypeCreatePrincipal>(options) ??
            throw new JsonException("Failed to deserialize BaseTypeCreatePrincipal");
        var createPrincipalProperties = root.Deserialize<CreatePrincipalProperties>(options) ??
            throw new JsonException("Failed to deserialize CreatePrincipalProperties");
        var extras =
            AdditionalProperties.SharedBy(
                baseTypeCreatePrincipal.AdditionalProperties,
                createPrincipalProperties.AdditionalProperties);
        baseTypeCreatePrincipal.AdditionalProperties.Clear();
        createPrincipalProperties.AdditionalProperties.Clear();
        return new CreatePrincipal
        {
            BaseTypeCreatePrincipal = baseTypeCreatePrincipal,
            CreatePrincipalProperties = createPrincipalProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, CreatePrincipal value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.CreatePrincipalProperties, options), written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.BaseTypeCreatePrincipal, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
