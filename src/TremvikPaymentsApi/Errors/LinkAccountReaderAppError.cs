using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using TremvikPaymentsApi.Core.ErrorResponse;
using TremvikPaymentsApi.Core.Models;
using TremvikPaymentsApi.Models;

namespace TremvikPaymentsApi.Errors;

public sealed class LinkAccountReaderAppError : ApiError
{
    private readonly Optional<AccountReaderAppError> _accountReaderAppErrorValue;

    private readonly Optional<GenericError> _genericErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private LinkAccountReaderAppError(Optional<AccountReaderAppError> accountReaderAppErrorValue,
        Optional<GenericError> genericErrorValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accountReaderAppErrorValue = accountReaderAppErrorValue;
        _genericErrorValue = genericErrorValue;
        _noContentValue = noContentValue;
    }

    private static LinkAccountReaderAppError AsAccountReaderAppError(AccountReaderAppError value) =>
        new(Optional<AccountReaderAppError>.Some(value), default, default, default);

    private static LinkAccountReaderAppError AsGenericError(GenericError value) =>
        new(default, Optional<GenericError>.Some(value), default, default);

    private static LinkAccountReaderAppError AsNoContent(RawError value) =>
        new(default, default, Optional<RawError>.Some(value), default);

    private static LinkAccountReaderAppError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccountReaderAppError([NotNullWhen(true)] out AccountReaderAppError? value) =>
        _accountReaderAppErrorValue.TryGetValue(out value);

    public bool TryGetGenericError([NotNullWhen(true)] out GenericError? value) =>
        _genericErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccountReaderAppError, TResult> onAccountReaderAppError,
        Func<GenericError, TResult> onGenericError,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccountReaderAppError(out var accountReaderAppErrorValue) => onAccountReaderAppError(
                accountReaderAppErrorValue),
            _ when TryGetGenericError(out var genericErrorValue) => onGenericError(genericErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(LinkAccountReaderAppError)} holds no value.")
        };

    public void Match(Action<AccountReaderAppError> onAccountReaderAppError,
        Action<GenericError> onGenericError,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetAccountReaderAppError(out var accountReaderAppErrorValue)) onAccountReaderAppError(
            accountReaderAppErrorValue);
        else if (TryGetGenericError(out var genericErrorValue)) onGenericError(genericErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(LinkAccountReaderAppError)} holds no value.");
    }

    private static Task<LinkAccountReaderAppError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 409 => response.Json<GenericError>().As(AsGenericError),
            401 or 403 or 404 or 429 or 500 or 504 => response.RawBody().As(AsNoContent),
            422 => response.Json<AccountReaderAppError>().As(AsAccountReaderAppError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<LinkAccountReaderAppError> Response { get; } = new(Create);
}
