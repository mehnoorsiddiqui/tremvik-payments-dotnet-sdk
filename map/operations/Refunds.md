<!-- Generated file — do not edit; regenerated with the SDK. -->

# Refunds — operations

Accessor: `client.Refunds` · Source: `src/TremvikPaymentsApi/Api/Refunds.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRefund

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetRefund(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `RefundId`, `AccountId`
- **Returns**: `CardAcquiringRefund`
- **Result**: `Task<ApiResult<CardAcquiringRefund, GetRefundError>> GetRefundAsResult(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRefundError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRefundRequest` | `src/TremvikPaymentsApi/Requests/Refunds/GetRefundRequest.cs` |
| `CardAcquiringRefund` | `src/TremvikPaymentsApi/Models/CardAcquiringRefund.cs` |
| `GetRefundError` | `src/TremvikPaymentsApi/Errors/GetRefundError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### InitiateRefund

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `InitiateRefund(InitiateRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `XIdempotencyKey`, `AccountId`
- **Returns**: `CreateRefundResponse`
- **Result**: `Task<ApiResult<CreateRefundResponse, InitiateRefundError>> InitiateRefundAsResult(InitiateRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<InitiateRefundError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiateRefundRequest` | `src/TremvikPaymentsApi/Requests/Refunds/InitiateRefundRequest.cs` |
| `PaymentResponseMode` | `src/TremvikPaymentsApi/Models/Enums/PaymentResponseMode.cs` |
| `AmountDecimal` | `src/TremvikPaymentsApi/Models/AmountDecimal.cs` |
| `RefundAmountDetails` | `src/TremvikPaymentsApi/Models/RefundAmountDetails.cs` |
| `CreateRefundResponse` | `src/TremvikPaymentsApi/Models/AnyOf/CreateRefundResponse.cs` |
| `InitiateRefundError` | `src/TremvikPaymentsApi/Errors/InitiateRefundError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### ListRefunds

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListRefunds(ListRefundsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `AccountId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `Pageable<RefundPage, CardAcquiringRefund>`
- **Result**: `Pageable<ApiResult<RefundPage, ListRefundsError>, CardAcquiringRefund> ListRefundsAsResult(ListRefundsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRefundsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]
- **Pagination**: cursor-based via `Pageable` — `Cursor`

| Type | Source |
| --- | --- |
| `ListRefundsRequest` | `src/TremvikPaymentsApi/Requests/Refunds/ListRefundsRequest.cs` |
| `RefundPage` | `src/TremvikPaymentsApi/Models/RefundPage.cs` |
| `ListRefundsError` | `src/TremvikPaymentsApi/Errors/ListRefundsError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

