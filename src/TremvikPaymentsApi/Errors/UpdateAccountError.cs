using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateAccountError : ApiError
{
    private readonly Optional<ErrorDetails> _errorDetailsValue;

    private readonly Optional<RawError> _noContentValue;

    private UpdateAccountError(Optional<ErrorDetails> errorDetailsValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorDetailsValue = errorDetailsValue;
        _noContentValue = noContentValue;
    }

    private static UpdateAccountError AsErrorDetails(ErrorDetails value) =>
        new(Optional<ErrorDetails>.Some(value), default, default);

    private static UpdateAccountError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static UpdateAccountError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value) =>
        _errorDetailsValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorDetails, TResult> onErrorDetails,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorDetails(out var errorDetailsValue) => onErrorDetails(errorDetailsValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateAccountError)} holds no value.")
        };

    public void Match(Action<ErrorDetails> onErrorDetails, Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetErrorDetails(out var errorDetailsValue)) onErrorDetails(errorDetailsValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateAccountError)} holds no value.");
    }

    private static Task<UpdateAccountError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 or 409 or 422 => response.Json<ErrorDetails>().As(AsErrorDetails),
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateAccountError> Response { get; } = new(Create);
}
