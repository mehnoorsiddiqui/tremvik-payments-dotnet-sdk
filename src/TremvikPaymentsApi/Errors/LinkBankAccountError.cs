using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class LinkBankAccountError : ApiError
{
    private readonly Optional<BankAccountValidationError> _bankAccountValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private LinkBankAccountError(Optional<BankAccountValidationError> bankAccountValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bankAccountValidationErrorValue = bankAccountValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static LinkBankAccountError AsBankAccountValidationError(BankAccountValidationError value) =>
        new(Optional<BankAccountValidationError>.Some(value), default, default, default);

    private static LinkBankAccountError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static LinkBankAccountError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static LinkBankAccountError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBankAccountValidationError([NotNullWhen(true)] out BankAccountValidationError? value) =>
        _bankAccountValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BankAccountValidationError, TResult> onBankAccountValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBankAccountValidationError(
                out var bankAccountValidationErrorValue) => onBankAccountValidationError(
                bankAccountValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(LinkBankAccountError)} holds no value.")
        };

    public void Match(Action<BankAccountValidationError> onBankAccountValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetBankAccountValidationError(out var bankAccountValidationErrorValue)) onBankAccountValidationError(
            bankAccountValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(LinkBankAccountError)} holds no value.");
    }

    private static Task<LinkBankAccountError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<BankAccountValidationError>().As(AsBankAccountValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<LinkBankAccountError> Response { get; } = new(Create);
}
