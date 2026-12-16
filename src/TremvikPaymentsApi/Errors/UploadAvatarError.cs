using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UploadAvatarError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private UploadAvatarError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static UploadAvatarError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default);

    private static UploadAvatarError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static UploadAvatarError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UploadAvatarError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError, Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UploadAvatarError)} holds no value.");
    }

    private static Task<UploadAvatarError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 413 or 415 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UploadAvatarError> Response { get; } = new(Create);
}
