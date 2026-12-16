using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateInvoicePaymentApiError : ApiError
{
    private readonly Optional<CreateInvoicePaymentError> _createInvoicePaymentErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateInvoicePaymentApiError(Optional<CreateInvoicePaymentError> createInvoicePaymentErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _createInvoicePaymentErrorValue = createInvoicePaymentErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateInvoicePaymentApiError AsCreateInvoicePaymentError(CreateInvoicePaymentError value) =>
        new(Optional<CreateInvoicePaymentError>.Some(value), default, default, default);

    private static CreateInvoicePaymentApiError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateInvoicePaymentApiError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateInvoicePaymentApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCreateInvoicePaymentError([NotNullWhen(true)] out CreateInvoicePaymentError? value) =>
        _createInvoicePaymentErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CreateInvoicePaymentError, TResult> onCreateInvoicePaymentError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreateInvoicePaymentError(
                out var createInvoicePaymentErrorValue) => onCreateInvoicePaymentError(createInvoicePaymentErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateInvoicePaymentApiError)} holds no value.")
        };

    public void Match(Action<CreateInvoicePaymentError> onCreateInvoicePaymentError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCreateInvoicePaymentError(out var createInvoicePaymentErrorValue)) onCreateInvoicePaymentError(
            createInvoicePaymentErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateInvoicePaymentApiError)} holds no value.");
    }

    private static Task<CreateInvoicePaymentApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CreateInvoicePaymentError>().As(AsCreateInvoicePaymentError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateInvoicePaymentApiError> Response { get; } = new(Create);
}
