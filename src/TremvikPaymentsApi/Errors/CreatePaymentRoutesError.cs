using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreatePaymentRoutesError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<PaymentRoutesValidationError> _paymentRoutesValidationErrorValue;

    private CreatePaymentRoutesError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<PaymentRoutesValidationError> paymentRoutesValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _paymentRoutesValidationErrorValue = paymentRoutesValidationErrorValue;
    }

    private static CreatePaymentRoutesError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CreatePaymentRoutesError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CreatePaymentRoutesError AsPaymentRoutesValidationError(PaymentRoutesValidationError value) =>
        new(default, default, Optional<PaymentRoutesValidationError>.Some(value), default);

    private static CreatePaymentRoutesError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetPaymentRoutesValidationError([NotNullWhen(true)] out PaymentRoutesValidationError? value) =>
        _paymentRoutesValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<PaymentRoutesValidationError, TResult> onPaymentRoutesValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetPaymentRoutesValidationError(
                out var paymentRoutesValidationErrorValue) => onPaymentRoutesValidationError(
                paymentRoutesValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreatePaymentRoutesError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<PaymentRoutesValidationError> onPaymentRoutesValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetPaymentRoutesValidationError(
            out var paymentRoutesValidationErrorValue)) onPaymentRoutesValidationError(
            paymentRoutesValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreatePaymentRoutesError)} holds no value.");
    }

    private static Task<CreatePaymentRoutesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<PaymentRoutesValidationError>().As(AsPaymentRoutesValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreatePaymentRoutesError> Response { get; } = new(Create);
}
