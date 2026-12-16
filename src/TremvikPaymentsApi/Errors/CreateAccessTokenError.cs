using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateAccessTokenError : ApiError
{
    private readonly Optional<AuthTokenRequestError> _authTokenRequestErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateAccessTokenError(Optional<AuthTokenRequestError> authTokenRequestErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authTokenRequestErrorValue = authTokenRequestErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateAccessTokenError AsAuthTokenRequestError(AuthTokenRequestError value) =>
        new(Optional<AuthTokenRequestError>.Some(value), default, default, default);

    private static CreateAccessTokenError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateAccessTokenError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateAccessTokenError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthTokenRequestError([NotNullWhen(true)] out AuthTokenRequestError? value) =>
        _authTokenRequestErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthTokenRequestError, TResult> onAuthTokenRequestError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthTokenRequestError(out var authTokenRequestErrorValue) => onAuthTokenRequestError(
                authTokenRequestErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAccessTokenError)} holds no value.")
        };

    public void Match(Action<AuthTokenRequestError> onAuthTokenRequestError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetAuthTokenRequestError(out var authTokenRequestErrorValue)) onAuthTokenRequestError(
            authTokenRequestErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAccessTokenError)} holds no value.");
    }

    private static Task<CreateAccessTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            422 => response.Json<AuthTokenRequestError>().As(AsAuthTokenRequestError),
            429 or 500 or 504 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAccessTokenError> Response { get; } = new(Create);
}
