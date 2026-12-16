using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Extensions;
using TremvikPaymentsApi.Core.Models;

namespace TremvikPaymentsApi.Models.AnyOf;

[JsonConverter(typeof(CreatePaymentResponseConverter))]
public record CreatePaymentResponse
{
    private readonly Optional<CreatedPayment> _createdPaymentValue;

    private readonly Optional<AsyncPayment> _asyncPaymentValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CreatePaymentResponse(Optional<CreatedPayment> createdPaymentValue,
        Optional<AsyncPayment> asyncPaymentValue,
        Optional<UnknownArm> unknownValue)
    {
        _createdPaymentValue = createdPaymentValue;
        _asyncPaymentValue = asyncPaymentValue;
        _unknownValue = unknownValue;
    }

    public static CreatePaymentResponse CreatedPayment(CreatedPayment value) =>
        new(Optional<CreatedPayment>.Some(value), default, default);

    public static CreatePaymentResponse AsyncPayment(AsyncPayment value) =>
        new(default, Optional<AsyncPayment>.Some(value), default);

    internal static CreatePaymentResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCreatedPayment([NotNullWhen(true)] out CreatedPayment? value) =>
        _createdPaymentValue.TryGetValue(out value);

    public bool TryGetAsyncPayment([NotNullWhen(true)] out AsyncPayment? value) =>
        _asyncPaymentValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CreatePaymentResponse(CreatedPayment value) => CreatedPayment(value);

    public static implicit operator CreatePaymentResponse(AsyncPayment value) => AsyncPayment(value);

    public TResult Match<TResult>(Func<CreatedPayment, TResult> onCreatedPayment,
        Func<AsyncPayment, TResult> onAsyncPayment,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreatedPayment(out var createdPaymentValue) => onCreatedPayment(createdPaymentValue),
            _ when TryGetAsyncPayment(out var asyncPaymentValue) => onAsyncPayment(asyncPaymentValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(CreatePaymentResponse)} holds no value.")
        };

    public void Match(Action<CreatedPayment> onCreatedPayment,
        Action<AsyncPayment> onAsyncPayment,
        Action<JsonElement> otherwise)
    {
        if (TryGetCreatedPayment(out var createdPaymentValue)) onCreatedPayment(createdPaymentValue);
        else if (TryGetAsyncPayment(out var asyncPaymentValue)) onAsyncPayment(asyncPaymentValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(CreatePaymentResponse)} holds no value.");
    }

    public virtual bool Equals(CreatePaymentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCreatedPayment(out var value) => other.TryGetCreatedPayment(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAsyncPayment(out var value) => other.TryGetAsyncPayment(out var otherValue)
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

        if (TryGetCreatedPayment(out var createdPaymentValue))
        {
            hash.Add(0);
            hash.AddValue(createdPaymentValue);
        }
        else if (TryGetAsyncPayment(out var asyncPaymentValue))
        {
            hash.Add(1);
            hash.AddValue(asyncPaymentValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CreatePaymentResponseConverter : JsonConverter<CreatePaymentResponse>
{
    public override CreatePaymentResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CreatedPayment>(root, options, out var createdPaymentValue))
        {
            return CreatePaymentResponse.CreatedPayment(createdPaymentValue);
        }
        if (JsonSerializer.TryDeserialize<AsyncPayment>(root, options, out var asyncPaymentValue))
        {
            return CreatePaymentResponse.AsyncPayment(asyncPaymentValue);
        }
        return CreatePaymentResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, CreatePaymentResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetCreatedPayment(out var createdPaymentValue))
        {
            JsonSerializer.Serialize(writer, createdPaymentValue, options);
        }
        else if (value.TryGetAsyncPayment(out var asyncPaymentValue))
        {
            JsonSerializer.Serialize(writer, asyncPaymentValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(CreatePaymentResponse)} contains no valid value to serialize.");
        }
    }
}
