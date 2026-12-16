using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateWebhookError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<UpdateWebhookValidationError> _updateWebhookValidationErrorValue;

    private UpdateWebhookError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<UpdateWebhookValidationError> updateWebhookValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _updateWebhookValidationErrorValue = updateWebhookValidationErrorValue;
    }

    private static UpdateWebhookError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateWebhookError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpdateWebhookError AsUpdateWebhookValidationError(UpdateWebhookValidationError value) =>
        new(default, default, Optional<UpdateWebhookValidationError>.Some(value), default);

    private static UpdateWebhookError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetUpdateWebhookValidationError([NotNullWhen(true)] out UpdateWebhookValidationError? value) =>
        _updateWebhookValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<UpdateWebhookValidationError, TResult> onUpdateWebhookValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetUpdateWebhookValidationError(
                out var updateWebhookValidationErrorValue) => onUpdateWebhookValidationError(
                updateWebhookValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateWebhookError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<UpdateWebhookValidationError> onUpdateWebhookValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetUpdateWebhookValidationError(
            out var updateWebhookValidationErrorValue)) onUpdateWebhookValidationError(
            updateWebhookValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateWebhookError)} holds no value.");
    }

    private static Task<UpdateWebhookError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<UpdateWebhookValidationError>().As(AsUpdateWebhookValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateWebhookError> Response { get; } = new(Create);
}
