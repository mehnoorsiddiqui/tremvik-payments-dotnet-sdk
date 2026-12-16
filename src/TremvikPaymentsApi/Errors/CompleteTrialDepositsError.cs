using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CompleteTrialDepositsError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<TrialDepositValidationError> _trialDepositValidationErrorValue;

    private CompleteTrialDepositsError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<TrialDepositValidationError> trialDepositValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _trialDepositValidationErrorValue = trialDepositValidationErrorValue;
    }

    private static CompleteTrialDepositsError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CompleteTrialDepositsError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CompleteTrialDepositsError AsTrialDepositValidationError(TrialDepositValidationError value) =>
        new(default, default, Optional<TrialDepositValidationError>.Some(value), default);

    private static CompleteTrialDepositsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetTrialDepositValidationError([NotNullWhen(true)] out TrialDepositValidationError? value) =>
        _trialDepositValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<TrialDepositValidationError, TResult> onTrialDepositValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetTrialDepositValidationError(
                out var trialDepositValidationErrorValue) => onTrialDepositValidationError(
                trialDepositValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CompleteTrialDepositsError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<TrialDepositValidationError> onTrialDepositValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetTrialDepositValidationError(
            out var trialDepositValidationErrorValue)) onTrialDepositValidationError(trialDepositValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CompleteTrialDepositsError)} holds no value.");
    }

    private static Task<CompleteTrialDepositsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<TrialDepositValidationError>().As(AsTrialDepositValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CompleteTrialDepositsError> Response { get; } = new(Create);
}
