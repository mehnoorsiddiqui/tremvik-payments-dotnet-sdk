using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateResolutionLinkApiError : ApiError
{
    private readonly Optional<CreateResolutionLinkError> _createResolutionLinkErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateResolutionLinkApiError(Optional<CreateResolutionLinkError> createResolutionLinkErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _createResolutionLinkErrorValue = createResolutionLinkErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateResolutionLinkApiError AsCreateResolutionLinkError(CreateResolutionLinkError value) =>
        new(Optional<CreateResolutionLinkError>.Some(value), default, default, default);

    private static CreateResolutionLinkApiError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateResolutionLinkApiError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateResolutionLinkApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCreateResolutionLinkError([NotNullWhen(true)] out CreateResolutionLinkError? value) =>
        _createResolutionLinkErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CreateResolutionLinkError, TResult> onCreateResolutionLinkError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreateResolutionLinkError(
                out var createResolutionLinkErrorValue) => onCreateResolutionLinkError(createResolutionLinkErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateResolutionLinkApiError)} holds no value.")
        };

    public void Match(Action<CreateResolutionLinkError> onCreateResolutionLinkError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCreateResolutionLinkError(out var createResolutionLinkErrorValue)) onCreateResolutionLinkError(
            createResolutionLinkErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateResolutionLinkApiError)} holds no value.");
    }

    private static Task<CreateResolutionLinkApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CreateResolutionLinkError>().As(AsCreateResolutionLinkError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateResolutionLinkApiError> Response { get; } = new(Create);
}
