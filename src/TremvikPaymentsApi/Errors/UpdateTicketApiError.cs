using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class UpdateTicketApiError : ApiError
{
    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<UpdateTicketError> _updateTicketErrorValue;

    private UpdateTicketApiError(Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<UpdateTicketError> updateTicketErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
        _updateTicketErrorValue = updateTicketErrorValue;
    }

    private static UpdateTicketApiError AsGenericError(GenericError value) =>
        new(Optional<GenericError>.Some(value), default, default, default);

    private static UpdateTicketApiError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static UpdateTicketApiError AsUpdateTicketError(UpdateTicketError value) =>
        new(default, default, Optional<UpdateTicketError>.Some(value), default);

    private static UpdateTicketApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetUpdateTicketError([NotNullWhen(true)] out UpdateTicketError? value) =>
        _updateTicketErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<UpdateTicketError, TResult> onUpdateTicketError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetUpdateTicketError(out var updateTicketErrorValue) => onUpdateTicketError(
                updateTicketErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateTicketApiError)} holds no value.")
        };

    public void Match(Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<UpdateTicketError> onUpdateTicketError,
        Action<RawError> otherwise)
    {
        if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetUpdateTicketError(out var updateTicketErrorValue)) onUpdateTicketError(updateTicketErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateTicketApiError)} holds no value.");
    }

    private static Task<UpdateTicketApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<UpdateTicketError>().As(AsUpdateTicketError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateTicketApiError> Response { get; } = new(Create);
}
