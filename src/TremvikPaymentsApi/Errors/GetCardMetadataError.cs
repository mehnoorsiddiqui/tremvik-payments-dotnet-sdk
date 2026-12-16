using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class GetCardMetadataError : ApiError
{
    private readonly Optional<CardMetadataRequestError> _cardMetadataRequestErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private GetCardMetadataError(Optional<CardMetadataRequestError> cardMetadataRequestErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _cardMetadataRequestErrorValue = cardMetadataRequestErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static GetCardMetadataError AsCardMetadataRequestError(CardMetadataRequestError value) =>
        new(Optional<CardMetadataRequestError>.Some(value), default, default, default);

    private static GetCardMetadataError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static GetCardMetadataError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static GetCardMetadataError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCardMetadataRequestError([NotNullWhen(true)] out CardMetadataRequestError? value) =>
        _cardMetadataRequestErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CardMetadataRequestError, TResult> onCardMetadataRequestError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCardMetadataRequestError(out var cardMetadataRequestErrorValue) => onCardMetadataRequestError(
                cardMetadataRequestErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCardMetadataError)} holds no value.")
        };

    public void Match(Action<CardMetadataRequestError> onCardMetadataRequestError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCardMetadataRequestError(out var cardMetadataRequestErrorValue)) onCardMetadataRequestError(
            cardMetadataRequestErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCardMetadataError)} holds no value.");
    }

    private static Task<GetCardMetadataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CardMetadataRequestError>().As(AsCardMetadataRequestError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCardMetadataError> Response { get; } = new(Create);
}
