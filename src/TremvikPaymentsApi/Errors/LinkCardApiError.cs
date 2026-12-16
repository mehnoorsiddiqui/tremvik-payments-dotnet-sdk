using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class LinkCardApiError : ApiError
{
    private readonly Optional<DuplicateCardError> _duplicateCardErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<LinkCardError> _linkCardErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private LinkCardApiError(Optional<DuplicateCardError> duplicateCardErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<LinkCardError> linkCardErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _duplicateCardErrorValue = duplicateCardErrorValue;
        _genericErrorValue = genericErrorValue;
        _linkCardErrorValue = linkCardErrorValue;
        _noContentValue = noContentValue;
    }

    private static LinkCardApiError AsDuplicateCardError(DuplicateCardError value) =>
        new(Optional<DuplicateCardError>.Some(value), default, default, default, default);

    private static LinkCardApiError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default, default);

    private static LinkCardApiError AsLinkCardError(LinkCardError value) =>
        new(default, default, Optional<LinkCardError>.Some(value), default, default);

    private static LinkCardApiError AsNoContent(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value), default);

    private static LinkCardApiError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDuplicateCardError([NotNullWhen(true)] out DuplicateCardError? value) =>
        _duplicateCardErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetLinkCardError([NotNullWhen(true)] out LinkCardError? value) =>
        _linkCardErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DuplicateCardError, TResult> onDuplicateCardError,
        Func<GenericError, TResult> onGenericError,
        Func<LinkCardError, TResult> onLinkCardError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDuplicateCardError(out var duplicateCardErrorValue) => onDuplicateCardError(
                duplicateCardErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetLinkCardError(out var linkCardErrorValue) => onLinkCardError(linkCardErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(LinkCardApiError)} holds no value.")
        };

    public void Match(Action<DuplicateCardError> onDuplicateCardError,
        Action<GenericError> onGenericError,
        Action<LinkCardError> onLinkCardError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetDuplicateCardError(out var duplicateCardErrorValue)) onDuplicateCardError(duplicateCardErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetLinkCardError(out var linkCardErrorValue)) onLinkCardError(linkCardErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(LinkCardApiError)} holds no value.");
    }

    private static Task<LinkCardApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            409 => response.Json<DuplicateCardError>().As(AsDuplicateCardError),
            422 => response.Json<LinkCardError>().As(AsLinkCardError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<LinkCardApiError> Response { get; } = new(Create);
}
