using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateReceiptsError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<IReadOnlyDictionary<string, ReceiptValidationError>> _mapOfReceiptValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateReceiptsError(Optional<GenericError> genericErrorValue,
        Optional<IReadOnlyDictionary<string, ReceiptValidationError>> mapOfReceiptValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _mapOfReceiptValidationErrorValue = mapOfReceiptValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateReceiptsError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CreateReceiptsError AsMapOfReceiptValidationError(IReadOnlyDictionary<string, ReceiptValidationError> value) =>
        new(default, Optional<IReadOnlyDictionary<string, ReceiptValidationError>>.Some(value), default, default);

    private static CreateReceiptsError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateReceiptsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetMapOfReceiptValidationError([NotNullWhen(true)] out IReadOnlyDictionary<string, ReceiptValidationError>? value) =>
        _mapOfReceiptValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<IReadOnlyDictionary<string, ReceiptValidationError>, TResult> onMapOfReceiptValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetMapOfReceiptValidationError(
                out var mapOfReceiptValidationErrorValue) => onMapOfReceiptValidationError(
                mapOfReceiptValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateReceiptsError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<IReadOnlyDictionary<string, ReceiptValidationError>> onMapOfReceiptValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetMapOfReceiptValidationError(
            out var mapOfReceiptValidationErrorValue)) onMapOfReceiptValidationError(mapOfReceiptValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateReceiptsError)} holds no value.");
    }

    private static Task<CreateReceiptsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<IReadOnlyDictionary<string, ReceiptValidationError>>().As(
                AsMapOfReceiptValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateReceiptsError> Response { get; } = new(Create);
}
