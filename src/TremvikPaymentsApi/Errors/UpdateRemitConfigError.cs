using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateRemitConfigError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<PatchRemitConfigError> _patchRemitConfigErrorValue;

    private UpdateRemitConfigError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<PatchRemitConfigError> patchRemitConfigErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _patchRemitConfigErrorValue = patchRemitConfigErrorValue;
    }

    private static UpdateRemitConfigError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateRemitConfigError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpdateRemitConfigError AsPatchRemitConfigError(PatchRemitConfigError value) =>
        new(default, default, Optional<PatchRemitConfigError>.Some(value), default);

    private static UpdateRemitConfigError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetPatchRemitConfigError([NotNullWhen(true)] out PatchRemitConfigError? value) =>
        _patchRemitConfigErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<PatchRemitConfigError, TResult> onPatchRemitConfigError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetPatchRemitConfigError(out var patchRemitConfigErrorValue) => onPatchRemitConfigError(
                patchRemitConfigErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateRemitConfigError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<PatchRemitConfigError> onPatchRemitConfigError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetPatchRemitConfigError(out var patchRemitConfigErrorValue)) onPatchRemitConfigError(
            patchRemitConfigErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateRemitConfigError)} holds no value.");
    }

    private static Task<UpdateRemitConfigError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<PatchRemitConfigError>().As(AsPatchRemitConfigError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateRemitConfigError> Response { get; } = new(Create);
}
