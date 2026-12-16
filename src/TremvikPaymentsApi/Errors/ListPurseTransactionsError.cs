using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class ListPurseTransactionsError : ApiError
{
    private readonly Optional<ListPurseTransactionsValidationError> _listPurseTransactionsValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private ListPurseTransactionsError(Optional<ListPurseTransactionsValidationError> listPurseTransactionsValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listPurseTransactionsValidationErrorValue = listPurseTransactionsValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static ListPurseTransactionsError AsListPurseTransactionsValidationError(ListPurseTransactionsValidationError value) =>
        new(Optional<ListPurseTransactionsValidationError>.Some(value), default, default);

    private static ListPurseTransactionsError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static ListPurseTransactionsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetListPurseTransactionsValidationError([NotNullWhen(true)] out ListPurseTransactionsValidationError? value) =>
        _listPurseTransactionsValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListPurseTransactionsValidationError, TResult> onListPurseTransactionsValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListPurseTransactionsValidationError(
                out var listPurseTransactionsValidationErrorValue) => onListPurseTransactionsValidationError(
                listPurseTransactionsValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListPurseTransactionsError)} holds no value.")
        };

    public void Match(Action<ListPurseTransactionsValidationError> onListPurseTransactionsValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetListPurseTransactionsValidationError(
            out var listPurseTransactionsValidationErrorValue)) onListPurseTransactionsValidationError(
            listPurseTransactionsValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListPurseTransactionsError)} holds no value.");
    }

    private static Task<ListPurseTransactionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ListPurseTransactionsValidationError>().As(AsListPurseTransactionsValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListPurseTransactionsError> Response { get; } = new(Create);
}
