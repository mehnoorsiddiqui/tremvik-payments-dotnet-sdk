using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreatePaymentLinkApiError : ApiError
{
    private readonly Optional<CreatePaymentLinkError> _createPaymentLinkErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreatePaymentLinkApiError(Optional<CreatePaymentLinkError> createPaymentLinkErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _createPaymentLinkErrorValue = createPaymentLinkErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreatePaymentLinkApiError AsCreatePaymentLinkError(CreatePaymentLinkError value) =>
        new(Optional<CreatePaymentLinkError>.Some(value), default, default, default);

    private static CreatePaymentLinkApiError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreatePaymentLinkApiError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreatePaymentLinkApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCreatePaymentLinkError([NotNullWhen(true)] out CreatePaymentLinkError? value) =>
        _createPaymentLinkErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CreatePaymentLinkError, TResult> onCreatePaymentLinkError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreatePaymentLinkError(out var createPaymentLinkErrorValue) => onCreatePaymentLinkError(
                createPaymentLinkErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreatePaymentLinkApiError)} holds no value.")
        };

    public void Match(Action<CreatePaymentLinkError> onCreatePaymentLinkError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCreatePaymentLinkError(out var createPaymentLinkErrorValue)) onCreatePaymentLinkError(
            createPaymentLinkErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreatePaymentLinkApiError)} holds no value.");
    }

    private static Task<CreatePaymentLinkApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CreatePaymentLinkError>().As(AsCreatePaymentLinkError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreatePaymentLinkApiError> Response { get; } = new(Create);
}
