using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdatePaymentLinkApiError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<UpdatePaymentLinkError> _updatePaymentLinkErrorValue;

    private UpdatePaymentLinkApiError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<UpdatePaymentLinkError> updatePaymentLinkErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _updatePaymentLinkErrorValue = updatePaymentLinkErrorValue;
    }

    private static UpdatePaymentLinkApiError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdatePaymentLinkApiError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpdatePaymentLinkApiError AsUpdatePaymentLinkError(UpdatePaymentLinkError value) =>
        new(default, default, Optional<UpdatePaymentLinkError>.Some(value), default);

    private static UpdatePaymentLinkApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetUpdatePaymentLinkError([NotNullWhen(true)] out UpdatePaymentLinkError? value) =>
        _updatePaymentLinkErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<UpdatePaymentLinkError, TResult> onUpdatePaymentLinkError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetUpdatePaymentLinkError(out var updatePaymentLinkErrorValue) => onUpdatePaymentLinkError(
                updatePaymentLinkErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdatePaymentLinkApiError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<UpdatePaymentLinkError> onUpdatePaymentLinkError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetUpdatePaymentLinkError(out var updatePaymentLinkErrorValue)) onUpdatePaymentLinkError(
            updatePaymentLinkErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdatePaymentLinkApiError)} holds no value.");
    }

    private static Task<UpdatePaymentLinkApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<UpdatePaymentLinkError>().As(AsUpdatePaymentLinkError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdatePaymentLinkApiError> Response { get; } = new(Create);
}
