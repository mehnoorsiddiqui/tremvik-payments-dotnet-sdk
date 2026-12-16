using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AllOf;

/// <summary>
/// All Of ScheduleResponse, ScheduleListResponse.
/// </summary>
[JsonConverter(typeof(ScheduleListResponseConverter))]
public record ScheduleListResponse
{
    public required ScheduleResponse ScheduleResponse
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public required ScheduleListResponseProperties ScheduleListResponseProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public void Deconstruct(out ScheduleResponse scheduleResponse,
        out ScheduleListResponseProperties scheduleListResponseProperties)
    {
        scheduleResponse = ScheduleResponse;
        scheduleListResponseProperties = ScheduleListResponseProperties;
    }

    public static implicit operator ScheduleResponse(ScheduleListResponse value) => value.ScheduleResponse;

    public static implicit operator ScheduleListResponseProperties(ScheduleListResponse value) =>
        value.ScheduleListResponseProperties;
}

file class ScheduleListResponseConverter : JsonConverter<ScheduleListResponse>
{
    public override ScheduleListResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        var scheduleResponse = root.Deserialize<ScheduleResponse>(options) ??
            throw new JsonException("Failed to deserialize ScheduleResponse");
        var scheduleListResponseProperties = root.Deserialize<ScheduleListResponseProperties>(options) ??
            throw new JsonException("Failed to deserialize ScheduleListResponseProperties");
        var extras =
            AdditionalProperties.SharedBy(
                scheduleResponse.AdditionalProperties,
                scheduleListResponseProperties.AdditionalProperties);
        scheduleResponse.AdditionalProperties.Clear();
        scheduleListResponseProperties.AdditionalProperties.Clear();
        return new ScheduleListResponse
        {
            ScheduleResponse = scheduleResponse,
            ScheduleListResponseProperties = scheduleListResponseProperties,
            AdditionalProperties = extras,
        };
    }

    public override void Write(Utf8JsonWriter writer, ScheduleListResponse value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        var written = new HashSet<string>(StringComparer.Ordinal);
        writer.WriteUnwritten(
            JsonSerializer.SerializeToElement(value.ScheduleListResponseProperties, options),
            written);
        writer.WriteUnwritten(JsonSerializer.SerializeToElement(value.ScheduleResponse, options), written);
        writer.WriteUnwritten(value.AdditionalProperties, written);
        writer.WriteEndObject();
    }
}
