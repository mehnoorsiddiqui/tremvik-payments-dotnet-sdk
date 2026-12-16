<!-- Generated file — do not edit; regenerated with the SDK. -->

# PaymentLinks — operations

Accessor: `client.PaymentLinks` · Source: `src/TremvikPaymentsApi/Api/PaymentLinks.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePaymentLink

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreatePaymentLink(CreatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `PaymentLink`
- **Result**: `Task<ApiResult<PaymentLink, CreatePaymentLinkApiError>> CreatePaymentLinkAsResult(CreatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePaymentLinkApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreatePaymentLinkError([NotNullWhen(true)] out CreatePaymentLinkError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentLinkRequest` | `src/TremvikPaymentsApi/Requests/PaymentLinks/CreatePaymentLinkRequest.cs` |
| `CreatePaymentLink` | `src/TremvikPaymentsApi/Models/CreatePaymentLink.cs` |
| `PaymentLink` | `src/TremvikPaymentsApi/Models/PaymentLink.cs` |
| `CreatePaymentLinkApiError` | `src/TremvikPaymentsApi/Errors/CreatePaymentLinkApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreatePaymentLinkError` | `src/TremvikPaymentsApi/Models/CreatePaymentLinkError.cs` |

### DisablePaymentLink

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `DisablePaymentLink(DisablePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentLinkCode`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisablePaymentLinkError>> DisablePaymentLinkAsResult(DisablePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisablePaymentLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisablePaymentLinkRequest` | `src/TremvikPaymentsApi/Requests/PaymentLinks/DisablePaymentLinkRequest.cs` |
| `DisablePaymentLinkError` | `src/TremvikPaymentsApi/Errors/DisablePaymentLinkError.cs` |

### GetPaymentLink

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetPaymentLink(GetPaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentLinkCode`, `AccountId`
- **Returns**: `PaymentLink`
- **Result**: `Task<ApiResult<PaymentLink, GetPaymentLinkError>> GetPaymentLinkAsResult(GetPaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentLinkRequest` | `src/TremvikPaymentsApi/Requests/PaymentLinks/GetPaymentLinkRequest.cs` |
| `PaymentLink` | `src/TremvikPaymentsApi/Models/PaymentLink.cs` |
| `GetPaymentLinkError` | `src/TremvikPaymentsApi/Errors/GetPaymentLinkError.cs` |

### GetPaymentLinkQrCode

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `GetPaymentLinkQrCode(GetPaymentLinkQrCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentLinkCode`, `AccountId`
- **Returns**: `QrCode`
- **Result**: `Task<ApiResult<QrCode, GetPaymentLinkQrCodeError>> GetPaymentLinkQrCodeAsResult(GetPaymentLinkQrCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentLinkQrCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentLinkQrCodeRequest` | `src/TremvikPaymentsApi/Requests/PaymentLinks/GetPaymentLinkQrCodeRequest.cs` |
| `QrCode` | `src/TremvikPaymentsApi/Models/QrCode.cs` |
| `GetPaymentLinkQrCodeError` | `src/TremvikPaymentsApi/Errors/GetPaymentLinkQrCodeError.cs` |

### ListPaymentLinks

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListPaymentLinks(ListPaymentLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `types` ← `Types` (comma-separated)
- **Returns**: `IReadOnlyList<PaymentLink>`
- **Result**: `Task<ApiResult<IReadOnlyList<PaymentLink>, ListPaymentLinksError>> ListPaymentLinksAsResult(ListPaymentLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPaymentLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentLinksRequest` | `src/TremvikPaymentsApi/Requests/PaymentLinks/ListPaymentLinksRequest.cs` |
| `PaymentLinkType` | `src/TremvikPaymentsApi/Models/Enums/PaymentLinkType.cs` |
| `PaymentLink` | `src/TremvikPaymentsApi/Models/PaymentLink.cs` |
| `ListPaymentLinksError` | `src/TremvikPaymentsApi/Errors/ListPaymentLinksError.cs` |

### UpdatePaymentLink

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `UpdatePaymentLink(UpdatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentLinkCode`, `AccountId`, `Body`
- **Returns**: `PaymentLink`
- **Result**: `Task<ApiResult<PaymentLink, UpdatePaymentLinkApiError>> UpdatePaymentLinkAsResult(UpdatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePaymentLinkApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdatePaymentLinkError([NotNullWhen(true)] out UpdatePaymentLinkError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePaymentLinkRequest` | `src/TremvikPaymentsApi/Requests/PaymentLinks/UpdatePaymentLinkRequest.cs` |
| `UpdatePaymentLink` | `src/TremvikPaymentsApi/Models/UpdatePaymentLink.cs` |
| `PaymentLink` | `src/TremvikPaymentsApi/Models/PaymentLink.cs` |
| `UpdatePaymentLinkApiError` | `src/TremvikPaymentsApi/Errors/UpdatePaymentLinkApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdatePaymentLinkError` | `src/TremvikPaymentsApi/Models/UpdatePaymentLinkError.cs` |

