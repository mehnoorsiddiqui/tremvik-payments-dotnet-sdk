using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class CreateInvoiceApiError : ApiError
{
    private readonly Optional<CreateInvoiceError> _createInvoiceErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private CreateInvoiceApiError(Optional<CreateInvoiceError> createInvoiceErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _createInvoiceErrorValue = createInvoiceErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static CreateInvoiceApiError AsCreateInvoiceError(CreateInvoiceError value) =>
        new(Optional<CreateInvoiceError>.Some(value), default, default, default);

    private static CreateInvoiceApiError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static CreateInvoiceApiError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static CreateInvoiceApiError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCreateInvoiceError([NotNullWhen(true)] out CreateInvoiceError? value) =>
        _createInvoiceErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CreateInvoiceError, TResult> onCreateInvoiceError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCreateInvoiceError(out var createInvoiceErrorValue) => onCreateInvoiceError(
                createInvoiceErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateInvoiceApiError)} holds no value.")
        };

    public void Match(Action<CreateInvoiceError> onCreateInvoiceError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetCreateInvoiceError(out var createInvoiceErrorValue)) onCreateInvoiceError(createInvoiceErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateInvoiceApiError)} holds no value.");
    }

    private static Task<CreateInvoiceApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<CreateInvoiceError>().As(AsCreateInvoiceError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateInvoiceApiError> Response { get; } = new(Create);
}
