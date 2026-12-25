using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;
using TremvikPaymentsApi.Models.AnyOf;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateVoidError : ApiError
{
    private readonly Optional<CreateVoidConflict> _createVoidConflictValue;

    private readonly Optional<ErrorDetails> _errorDetailsValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateVoidError(Optional<CreateVoidConflict> createVoidConflictValue,
        Optional<ErrorDetails> errorDetailsValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _createVoidConflictValue = createVoidConflictValue;
        _errorDetailsValue = errorDetailsValue;
        _noContentValue = noContentValue;
    }

    private static CreateVoidError AsCreateVoidConflict(CreateVoidConflict value) =>
        new(Optional<CreateVoidConflict>.Some(value), default, default, default);

    private static CreateVoidError AsErrorDetails(ErrorDetails value) =>
        new(default, Optional<ErrorDetails>.Some(value), default, default);

    private static CreateVoidError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateVoidError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCreateVoidConflict([NotNullWhen(true)] out CreateVoidConflict? value) =>
        _createVoidConflictValue.TryGetValue(out value);

    public bool TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value) =>
        _errorDetailsValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CreateVoidConflict, TResult> onCreateVoidConflict,
        Func<ErrorDetails, TResult> onErrorDetails,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreateVoidConflict(out var createVoidConflictValue) => onCreateVoidConflict(
                createVoidConflictValue),
            _ when TryGetErrorDetails(out var errorDetailsValue) => onErrorDetails(errorDetailsValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateVoidError)} holds no value.")
        };

    public void Match(Action<CreateVoidConflict> onCreateVoidConflict,
        Action<ErrorDetails> onErrorDetails,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCreateVoidConflict(out var createVoidConflictValue)) onCreateVoidConflict(createVoidConflictValue);
        else if (TryGetErrorDetails(out var errorDetailsValue)) onErrorDetails(errorDetailsValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateVoidError)} holds no value.");
    }

    private static Task<CreateVoidError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 or 422 => response.Json<ErrorDetails>().As(AsErrorDetails),
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            409 => response.Json<CreateVoidConflict>().As(AsCreateVoidConflict),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateVoidError> Response { get; } = new(Create);
}
