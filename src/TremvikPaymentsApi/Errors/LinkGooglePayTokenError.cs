using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class LinkGooglePayTokenError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<LinkGooglePayError> _linkGooglePayErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private LinkGooglePayTokenError(Optional<GenericError> genericErrorValue,
        Optional<LinkGooglePayError> linkGooglePayErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _linkGooglePayErrorValue = linkGooglePayErrorValue;
        _noContentValue = noContentValue;
    }

    private static LinkGooglePayTokenError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static LinkGooglePayTokenError AsLinkGooglePayError(LinkGooglePayError value) =>
        new(default, Optional<LinkGooglePayError>.Some(value), default, default);

    private static LinkGooglePayTokenError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static LinkGooglePayTokenError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetLinkGooglePayError([NotNullWhen(true)] out LinkGooglePayError? value) =>
        _linkGooglePayErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<LinkGooglePayError, TResult> onLinkGooglePayError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetLinkGooglePayError(out var linkGooglePayErrorValue) => onLinkGooglePayError(
                linkGooglePayErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(LinkGooglePayTokenError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<LinkGooglePayError> onLinkGooglePayError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetLinkGooglePayError(out var linkGooglePayErrorValue)) onLinkGooglePayError(
            linkGooglePayErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(LinkGooglePayTokenError)} holds no value.");
    }

    private static Task<LinkGooglePayTokenError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<LinkGooglePayError>().As(AsLinkGooglePayError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<LinkGooglePayTokenError> Response { get; } = new(Create);
}
