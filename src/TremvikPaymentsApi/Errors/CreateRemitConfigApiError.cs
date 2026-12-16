using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateRemitConfigApiError : ApiError
{
    private readonly Optional<CreateRemitConfigError> _createRemitConfigErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateRemitConfigApiError(Optional<CreateRemitConfigError> createRemitConfigErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _createRemitConfigErrorValue = createRemitConfigErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateRemitConfigApiError AsCreateRemitConfigError(CreateRemitConfigError value) =>
        new(Optional<CreateRemitConfigError>.Some(value), default, default, default);

    private static CreateRemitConfigApiError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateRemitConfigApiError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateRemitConfigApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCreateRemitConfigError([NotNullWhen(true)] out CreateRemitConfigError? value) =>
        _createRemitConfigErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CreateRemitConfigError, TResult> onCreateRemitConfigError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreateRemitConfigError(out var createRemitConfigErrorValue) => onCreateRemitConfigError(
                createRemitConfigErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateRemitConfigApiError)} holds no value.")
        };

    public void Match(Action<CreateRemitConfigError> onCreateRemitConfigError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCreateRemitConfigError(out var createRemitConfigErrorValue)) onCreateRemitConfigError(
            createRemitConfigErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateRemitConfigApiError)} holds no value.");
    }

    private static Task<CreateRemitConfigApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CreateRemitConfigError>().As(AsCreateRemitConfigError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateRemitConfigApiError> Response { get; } = new(Create);
}
