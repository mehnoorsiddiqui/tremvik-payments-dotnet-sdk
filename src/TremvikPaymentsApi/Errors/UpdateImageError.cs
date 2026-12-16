using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateImageError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<ImageRequestValidationError> _imageRequestValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private UpdateImageError(Optional<GenericError> genericErrorValue,
        Optional<ImageRequestValidationError> imageRequestValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _imageRequestValidationErrorValue = imageRequestValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static UpdateImageError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateImageError AsImageRequestValidationError(ImageRequestValidationError value) =>
        new(default, Optional<ImageRequestValidationError>.Some(value), default, default);

    private static UpdateImageError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static UpdateImageError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetImageRequestValidationError([NotNullWhen(true)] out ImageRequestValidationError? value) =>
        _imageRequestValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<ImageRequestValidationError, TResult> onImageRequestValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetImageRequestValidationError(
                out var imageRequestValidationErrorValue) => onImageRequestValidationError(
                imageRequestValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateImageError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<ImageRequestValidationError> onImageRequestValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetImageRequestValidationError(
            out var imageRequestValidationErrorValue)) onImageRequestValidationError(imageRequestValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateImageError)} holds no value.");
    }

    private static Task<UpdateImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ImageRequestValidationError>().As(AsImageRequestValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateImageError> Response { get; } = new(Create);
}
