using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateCaptureError : ApiError
{
    private readonly Optional<CaptureValidationError> _captureValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateCaptureError(Optional<CaptureValidationError> captureValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _captureValidationErrorValue = captureValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateCaptureError AsCaptureValidationError(CaptureValidationError value) =>
        new(Optional<CaptureValidationError>.Some(value), default, default, default);

    private static CreateCaptureError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateCaptureError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateCaptureError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCaptureValidationError([NotNullWhen(true)] out CaptureValidationError? value) =>
        _captureValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CaptureValidationError, TResult> onCaptureValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCaptureValidationError(out var captureValidationErrorValue) => onCaptureValidationError(
                captureValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateCaptureError)} holds no value.")
        };

    public void Match(Action<CaptureValidationError> onCaptureValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCaptureValidationError(out var captureValidationErrorValue)) onCaptureValidationError(
            captureValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateCaptureError)} holds no value.");
    }

    private static Task<CreateCaptureError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CaptureValidationError>().As(AsCaptureValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateCaptureError> Response { get; } = new(Create);
}
