using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class SaveVettingError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<UpsertVettingError> _upsertVettingErrorValue;

    private SaveVettingError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<UpsertVettingError> upsertVettingErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _upsertVettingErrorValue = upsertVettingErrorValue;
    }

    private static SaveVettingError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static SaveVettingError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static SaveVettingError AsUpsertVettingError(UpsertVettingError value) =>
        new(default, default, Optional<UpsertVettingError>.Some(value), default);

    private static SaveVettingError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetUpsertVettingError([NotNullWhen(true)] out UpsertVettingError? value) =>
        _upsertVettingErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<UpsertVettingError, TResult> onUpsertVettingError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetUpsertVettingError(out var upsertVettingErrorValue) => onUpsertVettingError(
                upsertVettingErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SaveVettingError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<UpsertVettingError> onUpsertVettingError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetUpsertVettingError(out var upsertVettingErrorValue)) onUpsertVettingError(
            upsertVettingErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SaveVettingError)} holds no value.");
    }

    private static Task<SaveVettingError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<UpsertVettingError>().As(AsUpsertVettingError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SaveVettingError> Response { get; } = new(Create);
}
