using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

/// <summary>
/// Body of a <c>409</c> from a void request: the original void when the <c>x-idempotency-key</c> was already used, otherwise the error.
/// </summary>
[JsonConverter(typeof(CreateVoidConflictConverter))]
public record CreateVoidConflict
{
    private readonly Optional<VoidModel> _voidModelValue;

    private readonly Optional<ErrorDetails> _errorDetailsValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CreateVoidConflict(Optional<VoidModel> voidModelValue,
        Optional<ErrorDetails> errorDetailsValue,
        Optional<UnknownArm> unknownValue)
    {
        _voidModelValue = voidModelValue;
        _errorDetailsValue = errorDetailsValue;
        _unknownValue = unknownValue;
    }

    public static CreateVoidConflict VoidModel(VoidModel value) =>
        new(Optional<VoidModel>.Some(value), default, default);

    public static CreateVoidConflict ErrorDetails(ErrorDetails value) =>
        new(default, Optional<ErrorDetails>.Some(value), default);

    internal static CreateVoidConflict Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetVoidModel([NotNullWhen(true)] out VoidModel? value) => _voidModelValue.TryGetValue(out value);

    public bool TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value) =>
        _errorDetailsValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CreateVoidConflict(VoidModel value) => VoidModel(value);

    public static implicit operator CreateVoidConflict(ErrorDetails value) => ErrorDetails(value);

    public TResult Match<TResult>(Func<VoidModel, TResult> onVoidModel,
        Func<ErrorDetails, TResult> onErrorDetails,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetVoidModel(out var voidModelValue) => onVoidModel(voidModelValue),
            _ when TryGetErrorDetails(out var errorDetailsValue) => onErrorDetails(errorDetailsValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(CreateVoidConflict)} holds no value.")
        };

    public void Match(Action<VoidModel> onVoidModel, Action<ErrorDetails> onErrorDetails, Action<JsonElement> otherwise)
    {
        if (TryGetVoidModel(out var voidModelValue)) onVoidModel(voidModelValue);
        else if (TryGetErrorDetails(out var errorDetailsValue)) onErrorDetails(errorDetailsValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(CreateVoidConflict)} holds no value.");
    }

    public virtual bool Equals(CreateVoidConflict? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetVoidModel(out var value) => other.TryGetVoidModel(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetErrorDetails(out var value) => other.TryGetErrorDetails(out var otherValue)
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

        if (TryGetVoidModel(out var voidModelValue))
        {
            hash.Add(0);
            hash.AddValue(voidModelValue);
        }
        else if (TryGetErrorDetails(out var errorDetailsValue))
        {
            hash.Add(1);
            hash.AddValue(errorDetailsValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CreateVoidConflictConverter : JsonConverter<CreateVoidConflict>
{
    public override CreateVoidConflict Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<VoidModel>(root, options, out var voidModelValue))
        {
            return CreateVoidConflict.VoidModel(voidModelValue);
        }
        if (JsonSerializer.TryDeserialize<ErrorDetails>(root, options, out var errorDetailsValue))
        {
            return CreateVoidConflict.ErrorDetails(errorDetailsValue);
        }
        return CreateVoidConflict.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, CreateVoidConflict value, JsonSerializerOptions options)
    {
        if (value.TryGetVoidModel(out var voidModelValue))
        {
            JsonSerializer.Serialize(writer, voidModelValue, options);
        }
        else if (value.TryGetErrorDetails(out var errorDetailsValue))
        {
            JsonSerializer.Serialize(writer, errorDetailsValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(CreateVoidConflict)} contains no valid value to serialize.");
        }
    }
}
