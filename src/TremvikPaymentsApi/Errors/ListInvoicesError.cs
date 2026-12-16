using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class ListInvoicesError : ApiError
{
    private readonly Optional<ListInvoicesValidationError> _listInvoicesValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private ListInvoicesError(Optional<ListInvoicesValidationError> listInvoicesValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listInvoicesValidationErrorValue = listInvoicesValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static ListInvoicesError AsListInvoicesValidationError(ListInvoicesValidationError value) =>
        new(Optional<ListInvoicesValidationError>.Some(value), default, default);

    private static ListInvoicesError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static ListInvoicesError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetListInvoicesValidationError([NotNullWhen(true)] out ListInvoicesValidationError? value) =>
        _listInvoicesValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListInvoicesValidationError, TResult> onListInvoicesValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListInvoicesValidationError(
                out var listInvoicesValidationErrorValue) => onListInvoicesValidationError(
                listInvoicesValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListInvoicesError)} holds no value.")
        };

    public void Match(Action<ListInvoicesValidationError> onListInvoicesValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetListInvoicesValidationError(out var listInvoicesValidationErrorValue)) onListInvoicesValidationError(
            listInvoicesValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListInvoicesError)} holds no value.");
    }

    private static Task<ListInvoicesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ListInvoicesValidationError>().As(AsListInvoicesValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListInvoicesError> Response { get; } = new(Create);
}
