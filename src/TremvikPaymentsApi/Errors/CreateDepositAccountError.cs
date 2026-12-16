using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateDepositAccountError : ApiError
{
    private readonly Optional<DepositAccountValidationError> _depositAccountValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateDepositAccountError(Optional<DepositAccountValidationError> depositAccountValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _depositAccountValidationErrorValue = depositAccountValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateDepositAccountError AsDepositAccountValidationError(DepositAccountValidationError value) =>
        new(Optional<DepositAccountValidationError>.Some(value), default, default, default);

    private static CreateDepositAccountError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateDepositAccountError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateDepositAccountError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetDepositAccountValidationError([NotNullWhen(true)] out DepositAccountValidationError? value) =>
        _depositAccountValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DepositAccountValidationError, TResult> onDepositAccountValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDepositAccountValidationError(
                out var depositAccountValidationErrorValue) => onDepositAccountValidationError(
                depositAccountValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateDepositAccountError)} holds no value.")
        };

    public void Match(Action<DepositAccountValidationError> onDepositAccountValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetDepositAccountValidationError(
            out var depositAccountValidationErrorValue)) onDepositAccountValidationError(
            depositAccountValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateDepositAccountError)} holds no value.");
    }

    private static Task<CreateDepositAccountError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<DepositAccountValidationError>().As(AsDepositAccountValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateDepositAccountError> Response { get; } = new(Create);
}
