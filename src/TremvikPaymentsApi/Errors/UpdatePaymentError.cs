using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdatePaymentError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<PatchPaymentValidationError> _patchPaymentValidationErrorValue;

    private UpdatePaymentError(Optional<RawError> noContentValue,
        Optional<PatchPaymentValidationError> patchPaymentValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
        _patchPaymentValidationErrorValue = patchPaymentValidationErrorValue;
    }

    private static UpdatePaymentError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default, default);

    private static UpdatePaymentError AsPatchPaymentValidationError(PatchPaymentValidationError value) =>
        new(default, Optional<PatchPaymentValidationError>.Some(value), default);

    private static UpdatePaymentError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetPatchPaymentValidationError([NotNullWhen(true)] out PatchPaymentValidationError? value) =>
        _patchPaymentValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent,
        Func<PatchPaymentValidationError, TResult> onPatchPaymentValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetPatchPaymentValidationError(
                out var patchPaymentValidationErrorValue) => onPatchPaymentValidationError(
                patchPaymentValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdatePaymentError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent,
        Action<PatchPaymentValidationError> onPatchPaymentValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetPatchPaymentValidationError(
            out var patchPaymentValidationErrorValue)) onPatchPaymentValidationError(patchPaymentValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdatePaymentError)} holds no value.");
    }

    private static Task<UpdatePaymentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<PatchPaymentValidationError>().As(AsPatchPaymentValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdatePaymentError> Response { get; } = new(Create);
}
