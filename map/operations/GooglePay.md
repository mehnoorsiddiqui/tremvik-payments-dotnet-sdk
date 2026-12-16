<!-- Generated file — do not edit; regenerated with the SDK. -->

# GooglePay — operations

Accessor: `client.GooglePay` · Source: `src/TremvikPaymentsApi/Api/GooglePay.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### LinkGooglePayToken

- **Auth**: `options.OAuth2Auth` (scopes: `write:cards`)
- **Signature**: `LinkGooglePayToken(LinkGooglePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `IReadOnlyList<LinkedGooglePayPaymentMethod>`
- **Result**: `Task<ApiResult<IReadOnlyList<LinkedGooglePayPaymentMethod>, LinkGooglePayTokenError>> LinkGooglePayTokenAsResult(LinkGooglePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LinkGooglePayTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetLinkGooglePayError([NotNullWhen(true)] out LinkGooglePayError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkGooglePayTokenRequest` | `src/TremvikPaymentsApi/Requests/GooglePay/LinkGooglePayTokenRequest.cs` |
| `LinkGooglePay` | `src/TremvikPaymentsApi/Models/LinkGooglePay.cs` |
| `LinkedGooglePayPaymentMethod` | `src/TremvikPaymentsApi/Models/LinkedGooglePayPaymentMethod.cs` |
| `LinkGooglePayTokenError` | `src/TremvikPaymentsApi/Errors/LinkGooglePayTokenError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `LinkGooglePayError` | `src/TremvikPaymentsApi/Models/LinkGooglePayError.cs` |

