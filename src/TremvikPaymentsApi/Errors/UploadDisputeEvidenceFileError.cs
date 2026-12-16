using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UploadDisputeEvidenceFileError : ApiError
{
    private readonly Optional<FileUploadValidationError> _fileUploadValidationErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private UploadDisputeEvidenceFileError(Optional<FileUploadValidationError> fileUploadValidationErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _fileUploadValidationErrorValue = fileUploadValidationErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static UploadDisputeEvidenceFileError AsFileUploadValidationError(FileUploadValidationError value) =>
        new(Optional<FileUploadValidationError>.Some(value), default, default, default);

    private static UploadDisputeEvidenceFileError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static UploadDisputeEvidenceFileError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static UploadDisputeEvidenceFileError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetFileUploadValidationError([NotNullWhen(true)] out FileUploadValidationError? value) =>
        _fileUploadValidationErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<FileUploadValidationError, TResult> onFileUploadValidationError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFileUploadValidationError(
                out var fileUploadValidationErrorValue) => onFileUploadValidationError(fileUploadValidationErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UploadDisputeEvidenceFileError)} holds no value.")
        };

    public void Match(Action<FileUploadValidationError> onFileUploadValidationError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetFileUploadValidationError(out var fileUploadValidationErrorValue)) onFileUploadValidationError(
            fileUploadValidationErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UploadDisputeEvidenceFileError)} holds no value.");
    }

    private static Task<UploadDisputeEvidenceFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<FileUploadValidationError>().As(AsFileUploadValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UploadDisputeEvidenceFileError> Response { get; } = new(Create);
}
