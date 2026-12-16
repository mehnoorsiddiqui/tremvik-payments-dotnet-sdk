using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateInvoiceNotificationError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<InvoiceNotificationError> _invoiceNotificationErrorValue;

    private readonly Optional<InvoiceNotificationRateLimitedError> _invoiceNotificationRateLimitedErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateInvoiceNotificationError(Optional<GenericError> genericErrorValue,
        Optional<InvoiceNotificationError> invoiceNotificationErrorValue,
        Optional<InvoiceNotificationRateLimitedError> invoiceNotificationRateLimitedErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _invoiceNotificationErrorValue = invoiceNotificationErrorValue;
        _invoiceNotificationRateLimitedErrorValue = invoiceNotificationRateLimitedErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateInvoiceNotificationError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default, default);

    private static CreateInvoiceNotificationError AsInvoiceNotificationError(InvoiceNotificationError value) =>
        new(default, Optional<InvoiceNotificationError>.Some(value), default, default, default);

    private static CreateInvoiceNotificationError AsInvoiceNotificationRateLimitedError(InvoiceNotificationRateLimitedError value) =>
        new(default, default, Optional<InvoiceNotificationRateLimitedError>.Some(value), default, default);

    private static CreateInvoiceNotificationError AsNoContent(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value), default);

    private static CreateInvoiceNotificationError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetInvoiceNotificationError([NotNullWhen(true)] out InvoiceNotificationError? value) =>
        _invoiceNotificationErrorValue.TryGetValue(out value);

    public bool TryGetInvoiceNotificationRateLimitedError([NotNullWhen(true)] out InvoiceNotificationRateLimitedError? value) =>
        _invoiceNotificationRateLimitedErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<InvoiceNotificationError, TResult> onInvoiceNotificationError,
        Func<InvoiceNotificationRateLimitedError, TResult> onInvoiceNotificationRateLimitedError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetInvoiceNotificationError(out var invoiceNotificationErrorValue) => onInvoiceNotificationError(
                invoiceNotificationErrorValue),
            _ when TryGetInvoiceNotificationRateLimitedError(
                out var invoiceNotificationRateLimitedErrorValue) => onInvoiceNotificationRateLimitedError(
                invoiceNotificationRateLimitedErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateInvoiceNotificationError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<InvoiceNotificationError> onInvoiceNotificationError,
        Action<InvoiceNotificationRateLimitedError> onInvoiceNotificationRateLimitedError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetInvoiceNotificationError(out var invoiceNotificationErrorValue)) onInvoiceNotificationError(
            invoiceNotificationErrorValue);
        else if (TryGetInvoiceNotificationRateLimitedError(
            out var invoiceNotificationRateLimitedErrorValue)) onInvoiceNotificationRateLimitedError(
            invoiceNotificationRateLimitedErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateInvoiceNotificationError)} holds no value.");
    }

    private static Task<CreateInvoiceNotificationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<InvoiceNotificationError>().As(AsInvoiceNotificationError),
            429 => response.Json<InvoiceNotificationRateLimitedError>().As(AsInvoiceNotificationRateLimitedError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateInvoiceNotificationError> Response { get; } = new(Create);
}
