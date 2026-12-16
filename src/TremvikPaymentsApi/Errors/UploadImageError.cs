using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UploadImageError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<ImageMetadata> _imageMetadataValue;

    private readonly Optional<ImageRequestValidationError> _imageRequestValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private UploadImageError(Optional<GenericError> genericErrorValue,
        Optional<ImageMetadata> imageMetadataValue,
        Optional<ImageRequestValidationError> imageRequestValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _imageMetadataValue = imageMetadataValue;
        _imageRequestValidationErrorValue = imageRequestValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static UploadImageError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default, default);

    private static UploadImageError AsImageMetadata(ImageMetadata value) =>
        new(default, Optional<ImageMetadata>.Some(value), default, default, default);

    private static UploadImageError AsImageRequestValidationError(ImageRequestValidationError value) =>
        new(default, default, Optional<ImageRequestValidationError>.Some(value), default, default);

    private static UploadImageError AsNoContent(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value), default);

    private static UploadImageError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetImageMetadata([NotNullWhen(true)] out ImageMetadata? value) =>
        _imageMetadataValue.TryGetValue(out value);

    public bool TryGetImageRequestValidationError([NotNullWhen(true)] out ImageRequestValidationError? value) =>
        _imageRequestValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<ImageMetadata, TResult> onImageMetadata,
        Func<ImageRequestValidationError, TResult> onImageRequestValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetImageMetadata(out var imageMetadataValue) => onImageMetadata(imageMetadataValue),
            _ when TryGetImageRequestValidationError(
                out var imageRequestValidationErrorValue) => onImageRequestValidationError(
                imageRequestValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UploadImageError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<ImageMetadata> onImageMetadata,
        Action<ImageRequestValidationError> onImageRequestValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetImageMetadata(out var imageMetadataValue)) onImageMetadata(imageMetadataValue);
        else if (TryGetImageRequestValidationError(
            out var imageRequestValidationErrorValue)) onImageRequestValidationError(imageRequestValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UploadImageError)} holds no value.");
    }

    private static Task<UploadImageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            409 => response.Json<ImageMetadata>().As(AsImageMetadata),
            422 => response.Json<ImageRequestValidationError>().As(AsImageRequestValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UploadImageError> Response { get; } = new(Create);
}
