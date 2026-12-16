using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

[JsonConverter(typeof(DisableResponsesProblemConverter))]
public record DisableResponsesProblem
{
    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<BadRequestProblemResponse> _badRequestProblemResponseValue;

    private readonly Optional<StateConflictProblemResponse> _stateConflictProblemResponseValue;

    private readonly Optional<RateLimitedProblemResponse> _rateLimitedProblemResponseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DisableResponsesProblem(Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<BadRequestProblemResponse> badRequestProblemResponseValue,
        Optional<StateConflictProblemResponse> stateConflictProblemResponseValue,
        Optional<RateLimitedProblemResponse> rateLimitedProblemResponseValue,
        Optional<UnknownArm> unknownValue)
    {
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _badRequestProblemResponseValue = badRequestProblemResponseValue;
        _stateConflictProblemResponseValue = stateConflictProblemResponseValue;
        _rateLimitedProblemResponseValue = rateLimitedProblemResponseValue;
        _unknownValue = unknownValue;
    }

    public static DisableResponsesProblem MapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(
            Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value.ToOrdinalDictionary()),
            default,
            default,
            default,
            default);

    public static DisableResponsesProblem BadRequestProblemResponse(BadRequestProblemResponse value) =>
        new(default, Optional<BadRequestProblemResponse>.Some(value), default, default, default);

    public static DisableResponsesProblem StateConflictProblemResponse(StateConflictProblemResponse value) =>
        new(default, default, Optional<StateConflictProblemResponse>.Some(value), default, default);

    public static DisableResponsesProblem RateLimitedProblemResponse(RateLimitedProblemResponse value) =>
        new(default, default, default, Optional<RateLimitedProblemResponse>.Some(value), default);

    internal static DisableResponsesProblem Unknown(JsonElement value) =>
        new(default, default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetBadRequestProblemResponse([NotNullWhen(true)] out BadRequestProblemResponse? value) =>
        _badRequestProblemResponseValue.TryGetValue(out value);

    public bool TryGetStateConflictProblemResponse([NotNullWhen(true)] out StateConflictProblemResponse? value) =>
        _stateConflictProblemResponseValue.TryGetValue(out value);

    public bool TryGetRateLimitedProblemResponse([NotNullWhen(true)] out RateLimitedProblemResponse? value) =>
        _rateLimitedProblemResponseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator DisableResponsesProblem(BadRequestProblemResponse value) =>
        BadRequestProblemResponse(value);

    public static implicit operator DisableResponsesProblem(StateConflictProblemResponse value) =>
        StateConflictProblemResponse(value);

    public static implicit operator DisableResponsesProblem(RateLimitedProblemResponse value) =>
        RateLimitedProblemResponse(value);

    public TResult Match<TResult>(Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<BadRequestProblemResponse, TResult> onBadRequestProblemResponse,
        Func<StateConflictProblemResponse, TResult> onStateConflictProblemResponse,
        Func<RateLimitedProblemResponse, TResult> onRateLimitedProblemResponse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetBadRequestProblemResponse(
                out var badRequestProblemResponseValue) => onBadRequestProblemResponse(badRequestProblemResponseValue),
            _ when TryGetStateConflictProblemResponse(
                out var stateConflictProblemResponseValue) => onStateConflictProblemResponse(
                stateConflictProblemResponseValue),
            _ when TryGetRateLimitedProblemResponse(
                out var rateLimitedProblemResponseValue) => onRateLimitedProblemResponse(
                rateLimitedProblemResponseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(DisableResponsesProblem)} holds no value.")
        };

    public void Match(Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<BadRequestProblemResponse> onBadRequestProblemResponse,
        Action<StateConflictProblemResponse> onStateConflictProblemResponse,
        Action<RateLimitedProblemResponse> onRateLimitedProblemResponse,
        Action<JsonElement> otherwise)
    {
        if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetBadRequestProblemResponse(out var badRequestProblemResponseValue)) onBadRequestProblemResponse(
            badRequestProblemResponseValue);
        else if (TryGetStateConflictProblemResponse(
            out var stateConflictProblemResponseValue)) onStateConflictProblemResponse(
            stateConflictProblemResponseValue);
        else if (TryGetRateLimitedProblemResponse(
            out var rateLimitedProblemResponseValue)) onRateLimitedProblemResponse(rateLimitedProblemResponseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(DisableResponsesProblem)} holds no value.");
    }

    public virtual bool Equals(DisableResponsesProblem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetMapOfJsonElement(out var value) => other.TryGetMapOfJsonElement(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetBadRequestProblemResponse(out var value) => other.TryGetBadRequestProblemResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetStateConflictProblemResponse(out var value) => other.TryGetStateConflictProblemResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRateLimitedProblemResponse(out var value) => other.TryGetRateLimitedProblemResponse(
                    out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            hash.Add(0);
            hash.AddValue(mapOfJsonElementValue);
        }
        else if (TryGetBadRequestProblemResponse(out var badRequestProblemResponseValue))
        {
            hash.Add(1);
            hash.AddValue(badRequestProblemResponseValue);
        }
        else if (TryGetStateConflictProblemResponse(out var stateConflictProblemResponseValue))
        {
            hash.Add(2);
            hash.AddValue(stateConflictProblemResponseValue);
        }
        else if (TryGetRateLimitedProblemResponse(out var rateLimitedProblemResponseValue))
        {
            hash.Add(3);
            hash.AddValue(rateLimitedProblemResponseValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(4);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DisableResponsesProblemConverter : JsonConverter<DisableResponsesProblem>
{
    public override DisableResponsesProblem Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, JsonElement>>(
            root,
            options,
            out var mapOfJsonElementValue))
        {
            return DisableResponsesProblem.MapOfJsonElement(mapOfJsonElementValue);
        }
        if (JsonSerializer.TryDeserialize<BadRequestProblemResponse>(
            root,
            options,
            out var badRequestProblemResponseValue))
        {
            return DisableResponsesProblem.BadRequestProblemResponse(badRequestProblemResponseValue);
        }
        if (JsonSerializer.TryDeserialize<StateConflictProblemResponse>(
            root,
            options,
            out var stateConflictProblemResponseValue))
        {
            return DisableResponsesProblem.StateConflictProblemResponse(stateConflictProblemResponseValue);
        }
        if (JsonSerializer.TryDeserialize<RateLimitedProblemResponse>(
            root,
            options,
            out var rateLimitedProblemResponseValue))
        {
            return DisableResponsesProblem.RateLimitedProblemResponse(rateLimitedProblemResponseValue);
        }
        return DisableResponsesProblem.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, DisableResponsesProblem value, JsonSerializerOptions options)
    {
        if (value.TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            JsonSerializer.Serialize(writer, mapOfJsonElementValue, options);
        }
        else if (value.TryGetBadRequestProblemResponse(out var badRequestProblemResponseValue))
        {
            JsonSerializer.Serialize(writer, badRequestProblemResponseValue, options);
        }
        else if (value.TryGetStateConflictProblemResponse(out var stateConflictProblemResponseValue))
        {
            JsonSerializer.Serialize(writer, stateConflictProblemResponseValue, options);
        }
        else if (value.TryGetRateLimitedProblemResponse(out var rateLimitedProblemResponseValue))
        {
            JsonSerializer.Serialize(writer, rateLimitedProblemResponseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(DisableResponsesProblem)} contains no valid value to serialize.");
        }
    }
}
