using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UploadFileError : ApiError
{
    private readonly Optional<FileValidationError> _fileValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private UploadFileError(Optional<FileValidationError> fileValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fileValidationErrorValue = fileValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static UploadFileError AsFileValidationError(FileValidationError value) =>
        new(Optional<FileValidationError>.Some(value), default, default, default);

    private static UploadFileError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static UploadFileError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static UploadFileError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetFileValidationError([NotNullWhen(true)] out FileValidationError? value) =>
        _fileValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FileValidationError, TResult> onFileValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFileValidationError(out var fileValidationErrorValue) => onFileValidationError(
                fileValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UploadFileError)} holds no value.")
        };

    public void Match(Action<FileValidationError> onFileValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetFileValidationError(out var fileValidationErrorValue)) onFileValidationError(
            fileValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UploadFileError)} holds no value.");
    }

    private static Task<UploadFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<FileValidationError>().As(AsFileValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UploadFileError> Response { get; } = new(Create);
}
