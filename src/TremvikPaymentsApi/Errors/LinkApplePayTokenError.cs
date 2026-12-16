using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class LinkApplePayTokenError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<LinkApplePayError> _linkApplePayErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private LinkApplePayTokenError(Optional<GenericError> genericErrorValue,
        Optional<LinkApplePayError> linkApplePayErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _linkApplePayErrorValue = linkApplePayErrorValue;
        _noContentValue = noContentValue;
    }

    private static LinkApplePayTokenError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static LinkApplePayTokenError AsLinkApplePayError(LinkApplePayError value) =>
        new(default, Optional<LinkApplePayError>.Some(value), default, default);

    private static LinkApplePayTokenError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static LinkApplePayTokenError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetLinkApplePayError([NotNullWhen(true)] out LinkApplePayError? value) =>
        _linkApplePayErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<LinkApplePayError, TResult> onLinkApplePayError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetLinkApplePayError(out var linkApplePayErrorValue) => onLinkApplePayError(
                linkApplePayErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(LinkApplePayTokenError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<LinkApplePayError> onLinkApplePayError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetLinkApplePayError(out var linkApplePayErrorValue)) onLinkApplePayError(linkApplePayErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(LinkApplePayTokenError)} holds no value.");
    }

    private static Task<LinkApplePayTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<LinkApplePayError>().As(AsLinkApplePayError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<LinkApplePayTokenError> Response { get; } = new(Create);
}
