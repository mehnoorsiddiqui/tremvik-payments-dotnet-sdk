using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpsertVettingApiError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<UpdateVettingError> _updateVettingErrorValue;

    private UpsertVettingApiError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<UpdateVettingError> updateVettingErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _updateVettingErrorValue = updateVettingErrorValue;
    }

    private static UpsertVettingApiError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpsertVettingApiError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpsertVettingApiError AsUpdateVettingError(UpdateVettingError value) =>
        new(default, default, Optional<UpdateVettingError>.Some(value), default);

    private static UpsertVettingApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetUpdateVettingError([NotNullWhen(true)] out UpdateVettingError? value) =>
        _updateVettingErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<UpdateVettingError, TResult> onUpdateVettingError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetUpdateVettingError(out var updateVettingErrorValue) => onUpdateVettingError(
                updateVettingErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpsertVettingApiError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<UpdateVettingError> onUpdateVettingError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetUpdateVettingError(out var updateVettingErrorValue)) onUpdateVettingError(
            updateVettingErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpsertVettingApiError)} holds no value.");
    }

    private static Task<UpsertVettingApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<UpdateVettingError>().As(AsUpdateVettingError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpsertVettingApiError> Response { get; } = new(Create);
}
