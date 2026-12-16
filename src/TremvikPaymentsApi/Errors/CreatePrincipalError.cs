using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreatePrincipalError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<PrincipalValidationError> _principalValidationErrorValue;

    private CreatePrincipalError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<PrincipalValidationError> principalValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _principalValidationErrorValue = principalValidationErrorValue;
    }

    private static CreatePrincipalError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CreatePrincipalError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CreatePrincipalError AsPrincipalValidationError(PrincipalValidationError value) =>
        new(default, default, Optional<PrincipalValidationError>.Some(value), default);

    private static CreatePrincipalError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetPrincipalValidationError([NotNullWhen(true)] out PrincipalValidationError? value) =>
        _principalValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<PrincipalValidationError, TResult> onPrincipalValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetPrincipalValidationError(out var principalValidationErrorValue) => onPrincipalValidationError(
                principalValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreatePrincipalError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<PrincipalValidationError> onPrincipalValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetPrincipalValidationError(out var principalValidationErrorValue)) onPrincipalValidationError(
            principalValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreatePrincipalError)} holds no value.");
    }

    private static Task<CreatePrincipalError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<PrincipalValidationError>().As(AsPrincipalValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreatePrincipalError> Response { get; } = new(Create);
}
