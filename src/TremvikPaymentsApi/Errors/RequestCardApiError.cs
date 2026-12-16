using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class RequestCardApiError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<RequestCardError> _requestCardErrorValue;

    private RequestCardApiError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RequestCardError> requestCardErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _requestCardErrorValue = requestCardErrorValue;
    }

    private static RequestCardApiError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static RequestCardApiError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static RequestCardApiError AsRequestCardError(RequestCardError value) =>
        new(default, default, Optional<RequestCardError>.Some(value), default);

    private static RequestCardApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetRequestCardError([NotNullWhen(true)] out RequestCardError? value) =>
        _requestCardErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RequestCardError, TResult> onRequestCardError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRequestCardError(out var requestCardErrorValue) => onRequestCardError(requestCardErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RequestCardApiError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RequestCardError> onRequestCardError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRequestCardError(out var requestCardErrorValue)) onRequestCardError(requestCardErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RequestCardApiError)} holds no value.");
    }

    private static Task<RequestCardApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<RequestCardError>().As(AsRequestCardError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RequestCardApiError> Response { get; } = new(Create);
}
