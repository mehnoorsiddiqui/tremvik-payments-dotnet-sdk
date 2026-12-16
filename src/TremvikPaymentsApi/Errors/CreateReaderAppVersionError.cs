using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateReaderAppVersionError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<ReaderAppError> _readerAppErrorValue;

    private CreateReaderAppVersionError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<ReaderAppError> readerAppErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _readerAppErrorValue = readerAppErrorValue;
    }

    private static CreateReaderAppVersionError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static CreateReaderAppVersionError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CreateReaderAppVersionError AsReaderAppError(ReaderAppError value) =>
        new(default, default, Optional<ReaderAppError>.Some(value), default);

    private static CreateReaderAppVersionError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetReaderAppError([NotNullWhen(true)] out ReaderAppError? value) =>
        _readerAppErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<ReaderAppError, TResult> onReaderAppError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetReaderAppError(out var readerAppErrorValue) => onReaderAppError(readerAppErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateReaderAppVersionError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<ReaderAppError> onReaderAppError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetReaderAppError(out var readerAppErrorValue)) onReaderAppError(readerAppErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateReaderAppVersionError)} holds no value.");
    }

    private static Task<CreateReaderAppVersionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ReaderAppError>().As(AsReaderAppError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateReaderAppVersionError> Response { get; } = new(Create);
}
