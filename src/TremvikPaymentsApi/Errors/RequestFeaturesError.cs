using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class RequestFeaturesError : ApiError
{
    private readonly Optional<AddFeaturesError> _addFeaturesErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private RequestFeaturesError(Optional<AddFeaturesError> addFeaturesErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _addFeaturesErrorValue = addFeaturesErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static RequestFeaturesError AsAddFeaturesError(AddFeaturesError value) =>
        new(Optional<AddFeaturesError>.Some(value), default, default, default);

    private static RequestFeaturesError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static RequestFeaturesError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static RequestFeaturesError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAddFeaturesError([NotNullWhen(true)] out AddFeaturesError? value) =>
        _addFeaturesErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AddFeaturesError, TResult> onAddFeaturesError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAddFeaturesError(out var addFeaturesErrorValue) => onAddFeaturesError(addFeaturesErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RequestFeaturesError)} holds no value.")
        };

    public void Match(Action<AddFeaturesError> onAddFeaturesError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetAddFeaturesError(out var addFeaturesErrorValue)) onAddFeaturesError(addFeaturesErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RequestFeaturesError)} holds no value.");
    }

    private static Task<RequestFeaturesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<AddFeaturesError>().As(AsAddFeaturesError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RequestFeaturesError> Response { get; } = new(Create);
}
