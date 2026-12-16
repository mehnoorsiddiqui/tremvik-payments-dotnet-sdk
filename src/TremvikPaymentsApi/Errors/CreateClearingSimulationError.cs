using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateClearingSimulationError : ApiError
{
    private readonly Optional<ClearingSimulationValidationError> _clearingSimulationValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateClearingSimulationError(Optional<ClearingSimulationValidationError> clearingSimulationValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _clearingSimulationValidationErrorValue = clearingSimulationValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateClearingSimulationError AsClearingSimulationValidationError(ClearingSimulationValidationError value) =>
        new(Optional<ClearingSimulationValidationError>.Some(value), default, default, default);

    private static CreateClearingSimulationError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateClearingSimulationError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateClearingSimulationError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetClearingSimulationValidationError([NotNullWhen(true)] out ClearingSimulationValidationError? value) =>
        _clearingSimulationValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ClearingSimulationValidationError, TResult> onClearingSimulationValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetClearingSimulationValidationError(
                out var clearingSimulationValidationErrorValue) => onClearingSimulationValidationError(
                clearingSimulationValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateClearingSimulationError)} holds no value.")
        };

    public void Match(Action<ClearingSimulationValidationError> onClearingSimulationValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetClearingSimulationValidationError(
            out var clearingSimulationValidationErrorValue)) onClearingSimulationValidationError(
            clearingSimulationValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateClearingSimulationError)} holds no value.");
    }

    private static Task<CreateClearingSimulationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ClearingSimulationValidationError>().As(AsClearingSimulationValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateClearingSimulationError> Response { get; } = new(Create);
}
