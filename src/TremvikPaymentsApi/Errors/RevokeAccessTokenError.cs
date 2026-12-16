using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class RevokeAccessTokenError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<RevokeTokenRequestError> _revokeTokenRequestErrorValue;

    private RevokeAccessTokenError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RevokeTokenRequestError> revokeTokenRequestErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _revokeTokenRequestErrorValue = revokeTokenRequestErrorValue;
    }

    private static RevokeAccessTokenError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static RevokeAccessTokenError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static RevokeAccessTokenError AsRevokeTokenRequestError(RevokeTokenRequestError value) =>
        new(default, default, Optional<RevokeTokenRequestError>.Some(value), default);

    private static RevokeAccessTokenError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetRevokeTokenRequestError([NotNullWhen(true)] out RevokeTokenRequestError? value) =>
        _revokeTokenRequestErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RevokeTokenRequestError, TResult> onRevokeTokenRequestError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRevokeTokenRequestError(out var revokeTokenRequestErrorValue) => onRevokeTokenRequestError(
                revokeTokenRequestErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RevokeAccessTokenError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RevokeTokenRequestError> onRevokeTokenRequestError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRevokeTokenRequestError(out var revokeTokenRequestErrorValue)) onRevokeTokenRequestError(
            revokeTokenRequestErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RevokeAccessTokenError)} holds no value.");
    }

    private static Task<RevokeAccessTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            422 => response.Json<RevokeTokenRequestError>().As(AsRevokeTokenRequestError),
            429 or 500 or 504 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RevokeAccessTokenError> Response { get; } = new(Create);
}
