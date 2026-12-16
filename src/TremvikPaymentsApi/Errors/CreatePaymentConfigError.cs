using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreatePaymentConfigError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<PaymentConfigValidationError> _paymentConfigValidationErrorValue;

    private CreatePaymentConfigError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<PaymentConfigValidationError> paymentConfigValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _paymentConfigValidationErrorValue = paymentConfigValidationErrorValue;
    }

    private static CreatePaymentConfigError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CreatePaymentConfigError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CreatePaymentConfigError AsPaymentConfigValidationError(PaymentConfigValidationError value) =>
        new(default, default, Optional<PaymentConfigValidationError>.Some(value), default);

    private static CreatePaymentConfigError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetPaymentConfigValidationError([NotNullWhen(true)] out PaymentConfigValidationError? value) =>
        _paymentConfigValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<PaymentConfigValidationError, TResult> onPaymentConfigValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetPaymentConfigValidationError(
                out var paymentConfigValidationErrorValue) => onPaymentConfigValidationError(
                paymentConfigValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreatePaymentConfigError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<PaymentConfigValidationError> onPaymentConfigValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetPaymentConfigValidationError(
            out var paymentConfigValidationErrorValue)) onPaymentConfigValidationError(
            paymentConfigValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreatePaymentConfigError)} holds no value.");
    }

    private static Task<CreatePaymentConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<PaymentConfigValidationError>().As(AsPaymentConfigValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreatePaymentConfigError> Response { get; } = new(Create);
}
