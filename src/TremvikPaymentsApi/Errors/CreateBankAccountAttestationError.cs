using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateBankAccountAttestationError : ApiError
{
    private readonly Optional<BankAccountAttestationValidationError> _bankAccountAttestationValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateBankAccountAttestationError(Optional<BankAccountAttestationValidationError> bankAccountAttestationValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bankAccountAttestationValidationErrorValue = bankAccountAttestationValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateBankAccountAttestationError AsBankAccountAttestationValidationError(BankAccountAttestationValidationError value) =>
        new(Optional<BankAccountAttestationValidationError>.Some(value), default, default, default);

    private static CreateBankAccountAttestationError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateBankAccountAttestationError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateBankAccountAttestationError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBankAccountAttestationValidationError([NotNullWhen(true)] out BankAccountAttestationValidationError? value) =>
        _bankAccountAttestationValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BankAccountAttestationValidationError, TResult> onBankAccountAttestationValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBankAccountAttestationValidationError(
                out var bankAccountAttestationValidationErrorValue) => onBankAccountAttestationValidationError(
                bankAccountAttestationValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateBankAccountAttestationError)} holds no value.")
        };

    public void Match(Action<BankAccountAttestationValidationError> onBankAccountAttestationValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetBankAccountAttestationValidationError(
            out var bankAccountAttestationValidationErrorValue)) onBankAccountAttestationValidationError(
            bankAccountAttestationValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateBankAccountAttestationError)} holds no value.");
    }

    private static Task<CreateBankAccountAttestationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<BankAccountAttestationValidationError>().As(AsBankAccountAttestationValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateBankAccountAttestationError> Response { get; } = new(Create);
}
