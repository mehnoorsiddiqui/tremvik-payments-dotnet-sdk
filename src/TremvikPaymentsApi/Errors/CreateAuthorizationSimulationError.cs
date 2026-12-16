using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateAuthorizationSimulationError : ApiError
{
    private readonly Optional<AuthorizationSimulationValidationError> _authorizationSimulationValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateAuthorizationSimulationError(Optional<AuthorizationSimulationValidationError> authorizationSimulationValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authorizationSimulationValidationErrorValue = authorizationSimulationValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateAuthorizationSimulationError AsAuthorizationSimulationValidationError(AuthorizationSimulationValidationError value) =>
        new(Optional<AuthorizationSimulationValidationError>.Some(value), default, default, default);

    private static CreateAuthorizationSimulationError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateAuthorizationSimulationError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateAuthorizationSimulationError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthorizationSimulationValidationError([NotNullWhen(true)] out AuthorizationSimulationValidationError? value) =>
        _authorizationSimulationValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthorizationSimulationValidationError, TResult> onAuthorizationSimulationValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthorizationSimulationValidationError(
                out var authorizationSimulationValidationErrorValue) => onAuthorizationSimulationValidationError(
                authorizationSimulationValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateAuthorizationSimulationError)} holds no value.")
        };

    public void Match(Action<AuthorizationSimulationValidationError> onAuthorizationSimulationValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetAuthorizationSimulationValidationError(
            out var authorizationSimulationValidationErrorValue)) onAuthorizationSimulationValidationError(
            authorizationSimulationValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateAuthorizationSimulationError)} holds no value.");
    }

    private static Task<CreateAuthorizationSimulationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<AuthorizationSimulationValidationError>().As(AsAuthorizationSimulationValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateAuthorizationSimulationError> Response { get; } = new(Create);
}
