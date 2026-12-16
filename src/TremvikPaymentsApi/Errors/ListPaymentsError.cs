using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class ListPaymentsError : ApiError
{
    private readonly Optional<ListPaymentsValidationError> _listPaymentsValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private ListPaymentsError(Optional<ListPaymentsValidationError> listPaymentsValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listPaymentsValidationErrorValue = listPaymentsValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static ListPaymentsError AsListPaymentsValidationError(ListPaymentsValidationError value) =>
        new(Optional<ListPaymentsValidationError>.Some(value), default, default);

    private static ListPaymentsError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default);

    private static ListPaymentsError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetListPaymentsValidationError([NotNullWhen(true)] out ListPaymentsValidationError? value) =>
        _listPaymentsValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListPaymentsValidationError, TResult> onListPaymentsValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListPaymentsValidationError(
                out var listPaymentsValidationErrorValue) => onListPaymentsValidationError(
                listPaymentsValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListPaymentsError)} holds no value.")
        };

    public void Match(Action<ListPaymentsValidationError> onListPaymentsValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetListPaymentsValidationError(out var listPaymentsValidationErrorValue)) onListPaymentsValidationError(
            listPaymentsValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListPaymentsError)} holds no value.");
    }

    private static Task<ListPaymentsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ListPaymentsValidationError>().As(AsListPaymentsValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListPaymentsError> Response { get; } = new(Create);
}
