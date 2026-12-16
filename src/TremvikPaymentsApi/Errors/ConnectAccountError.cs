using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class ConnectAccountError : ApiError
{
    private readonly Optional<ConnectAccountRequestValidationError> _connectAccountRequestValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private ConnectAccountError(Optional<ConnectAccountRequestValidationError> connectAccountRequestValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectAccountRequestValidationErrorValue = connectAccountRequestValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static ConnectAccountError AsConnectAccountRequestValidationError(ConnectAccountRequestValidationError value) =>
        new(Optional<ConnectAccountRequestValidationError>.Some(value), default, default, default);

    private static ConnectAccountError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static ConnectAccountError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static ConnectAccountError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConnectAccountRequestValidationError([NotNullWhen(true)] out ConnectAccountRequestValidationError? value) =>
        _connectAccountRequestValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectAccountRequestValidationError, TResult> onConnectAccountRequestValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectAccountRequestValidationError(
                out var connectAccountRequestValidationErrorValue) => onConnectAccountRequestValidationError(
                connectAccountRequestValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ConnectAccountError)} holds no value.")
        };

    public void Match(Action<ConnectAccountRequestValidationError> onConnectAccountRequestValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetConnectAccountRequestValidationError(
            out var connectAccountRequestValidationErrorValue)) onConnectAccountRequestValidationError(
            connectAccountRequestValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ConnectAccountError)} holds no value.");
    }

    private static Task<ConnectAccountError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ConnectAccountRequestValidationError>().As(AsConnectAccountRequestValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ConnectAccountError> Response { get; } = new(Create);
}
