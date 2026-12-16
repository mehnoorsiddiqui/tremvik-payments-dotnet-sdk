<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApplePay — operations

Accessor: `client.ApplePay` · Source: `src/TremvikPaymentsApi/Api/ApplePay.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplePaySession

- **Auth**: `options.OAuth2Auth` (scopes: `write:apple-pay`)
- **Signature**: `CreateApplePaySession(CreateApplePaySessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CreateApplePaySessionError>> CreateApplePaySessionAsResult(CreateApplePaySessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplePaySessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplePaySessionRequest` | `src/TremvikPaymentsApi/Requests/ApplePay/CreateApplePaySessionRequest.cs` |
| `CreateApplePaySession` | `src/TremvikPaymentsApi/Models/CreateApplePaySession.cs` |
| `CreateApplePaySessionError` | `src/TremvikPaymentsApi/Errors/CreateApplePaySessionError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetApplePayMerchantDomains

- **Auth**: `options.OAuth2Auth` (scopes: `read:apple-pay`)
- **Signature**: `GetApplePayMerchantDomains(GetApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `ApplePayMerchantDomains`
- **Result**: `Task<ApiResult<ApplePayMerchantDomains, GetApplePayMerchantDomainsError>> GetApplePayMerchantDomainsAsResult(GetApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplePayMerchantDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplePayMerchantDomainsRequest` | `src/TremvikPaymentsApi/Requests/ApplePay/GetApplePayMerchantDomainsRequest.cs` |
| `ApplePayMerchantDomains` | `src/TremvikPaymentsApi/Models/ApplePayMerchantDomains.cs` |
| `GetApplePayMerchantDomainsError` | `src/TremvikPaymentsApi/Errors/GetApplePayMerchantDomainsError.cs` |

### LinkApplePayToken

- **Auth**: `options.OAuth2Auth` (scopes: `write:cards`)
- **Signature**: `LinkApplePayToken(LinkApplePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `IReadOnlyList<LinkedApplePayPaymentMethod>`
- **Result**: `Task<ApiResult<IReadOnlyList<LinkedApplePayPaymentMethod>, LinkApplePayTokenError>> LinkApplePayTokenAsResult(LinkApplePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<LinkApplePayTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetLinkApplePayError([NotNullWhen(true)] out LinkApplePayError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LinkApplePayTokenRequest` | `src/TremvikPaymentsApi/Requests/ApplePay/LinkApplePayTokenRequest.cs` |
| `LinkApplePay` | `src/TremvikPaymentsApi/Models/LinkApplePay.cs` |
| `LinkedApplePayPaymentMethod` | `src/TremvikPaymentsApi/Models/LinkedApplePayPaymentMethod.cs` |
| `LinkApplePayTokenError` | `src/TremvikPaymentsApi/Errors/LinkApplePayTokenError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `LinkApplePayError` | `src/TremvikPaymentsApi/Models/LinkApplePayError.cs` |

### RegisterApplePayMerchantDomains

- **Auth**: `options.OAuth2Auth` (scopes: `write:apple-pay`)
- **Signature**: `RegisterApplePayMerchantDomains(RegisterApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `ApplePayMerchantDomains`
- **Result**: `Task<ApiResult<ApplePayMerchantDomains, RegisterApplePayMerchantDomainsError>> RegisterApplePayMerchantDomainsAsResult(RegisterApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterApplePayMerchantDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 409, 417, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterApplePayMerchantDomainsRequest` | `src/TremvikPaymentsApi/Requests/ApplePay/RegisterApplePayMerchantDomainsRequest.cs` |
| `RegisterApplePayMerchantDomains` | `src/TremvikPaymentsApi/Models/RegisterApplePayMerchantDomains.cs` |
| `ApplePayMerchantDomains` | `src/TremvikPaymentsApi/Models/ApplePayMerchantDomains.cs` |
| `RegisterApplePayMerchantDomainsError` | `src/TremvikPaymentsApi/Errors/RegisterApplePayMerchantDomainsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### UpdateApplePayMerchantDomains

- **Auth**: `options.OAuth2Auth` (scopes: `write:apple-pay`)
- **Signature**: `UpdateApplePayMerchantDomains(UpdateApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApplePayMerchantDomainsError>> UpdateApplePayMerchantDomainsAsResult(UpdateApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplePayMerchantDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 409, 417, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplePayMerchantDomainsRequest` | `src/TremvikPaymentsApi/Requests/ApplePay/UpdateApplePayMerchantDomainsRequest.cs` |
| `UpdateApplePayMerchantDomains` | `src/TremvikPaymentsApi/Models/UpdateApplePayMerchantDomains.cs` |
| `UpdateApplePayMerchantDomainsError` | `src/TremvikPaymentsApi/Errors/UpdateApplePayMerchantDomainsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

