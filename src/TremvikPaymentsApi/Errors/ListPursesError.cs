using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class ListPursesError : ApiError
{
    private readonly Optional<ListPursesValidationError> _listPursesValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private ListPursesError(Optional<ListPursesValidationError> listPursesValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _listPursesValidationErrorValue = listPursesValidationErrorValue;
        _noContentValue = noContentValue;
    }

    private static ListPursesError AsListPursesValidationError(ListPursesValidationError value) =>
        new(Optional<ListPursesValidationError>.Some(value), default, default);

    private static ListPursesError AsNoContent(RawError value) => new(default, Optional<RawError>.Some(value), default);

    private static ListPursesError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetListPursesValidationError([NotNullWhen(true)] out ListPursesValidationError? value) =>
        _listPursesValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ListPursesValidationError, TResult> onListPursesValidationError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListPursesValidationError(
                out var listPursesValidationErrorValue) => onListPursesValidationError(listPursesValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListPursesError)} holds no value.")
        };

    public void Match(Action<ListPursesValidationError> onListPursesValidationError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetListPursesValidationError(out var listPursesValidationErrorValue)) onListPursesValidationError(
            listPursesValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListPursesError)} holds no value.");
    }

    private static Task<ListPursesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 403 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<ListPursesValidationError>().As(AsListPursesValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListPursesError> Response { get; } = new(Create);
}
