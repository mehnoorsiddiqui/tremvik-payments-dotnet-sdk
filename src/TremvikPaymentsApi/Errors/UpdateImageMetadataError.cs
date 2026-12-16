using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateImageMetadataError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<ImageMetadataValidationError> _imageMetadataValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private UpdateImageMetadataError(Optional<GenericError> genericErrorValue,
        Optional<ImageMetadataValidationError> imageMetadataValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _imageMetadataValidationErrorValue = imageMetadataValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static UpdateImageMetadataError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateImageMetadataError AsImageMetadataValidationError(ImageMetadataValidationError value) =>
        new(default, Optional<ImageMetadataValidationError>.Some(value), default, default);

    private static UpdateImageMetadataError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static UpdateImageMetadataError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetImageMetadataValidationError([NotNullWhen(true)] out ImageMetadataValidationError? value) =>
        _imageMetadataValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<ImageMetadataValidationError, TResult> onImageMetadataValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetImageMetadataValidationError(
                out var imageMetadataValidationErrorValue) => onImageMetadataValidationError(
                imageMetadataValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateImageMetadataError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<ImageMetadataValidationError> onImageMetadataValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetImageMetadataValidationError(
            out var imageMetadataValidationErrorValue)) onImageMetadataValidationError(
            imageMetadataValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateImageMetadataError)} holds no value.");
    }

    private static Task<UpdateImageMetadataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ImageMetadataValidationError>().As(AsImageMetadataValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateImageMetadataError> Response { get; } = new(Create);
}
