using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateSpendCardApiError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<UpdateSpendCardError> _updateSpendCardErrorValue;

    private UpdateSpendCardApiError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<UpdateSpendCardError> updateSpendCardErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _updateSpendCardErrorValue = updateSpendCardErrorValue;
    }

    private static UpdateSpendCardApiError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateSpendCardApiError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpdateSpendCardApiError AsUpdateSpendCardError(UpdateSpendCardError value) =>
        new(default, default, Optional<UpdateSpendCardError>.Some(value), default);

    private static UpdateSpendCardApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetUpdateSpendCardError([NotNullWhen(true)] out UpdateSpendCardError? value) =>
        _updateSpendCardErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<UpdateSpendCardError, TResult> onUpdateSpendCardError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetUpdateSpendCardError(out var updateSpendCardErrorValue) => onUpdateSpendCardError(
                updateSpendCardErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateSpendCardApiError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<UpdateSpendCardError> onUpdateSpendCardError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetUpdateSpendCardError(out var updateSpendCardErrorValue)) onUpdateSpendCardError(
            updateSpendCardErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateSpendCardApiError)} holds no value.");
    }

    private static Task<UpdateSpendCardApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<UpdateSpendCardError>().As(AsUpdateSpendCardError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateSpendCardApiError> Response { get; } = new(Create);
}
