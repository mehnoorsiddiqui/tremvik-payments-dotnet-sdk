<!-- Generated file — do not edit; regenerated with the SDK. -->

# Invoices — operations

Accessor: `client.Invoices` · Source: `src/TremvikPaymentsApi/Api/Invoices.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateInvoice

- **Auth**: `options.OAuth2Auth` (scopes: `write:invoices`)
- **Signature**: `CreateInvoice(CreateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, CreateInvoiceApiError>> CreateInvoiceAsResult(CreateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInvoiceApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreateInvoiceError([NotNullWhen(true)] out CreateInvoiceError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInvoiceRequest` | `src/TremvikPaymentsApi/Requests/Invoices/CreateInvoiceRequest.cs` |
| `CreateInvoice` | `src/TremvikPaymentsApi/Models/CreateInvoice.cs` |
| `Invoice` | `src/TremvikPaymentsApi/Models/Invoice.cs` |
| `CreateInvoiceApiError` | `src/TremvikPaymentsApi/Errors/CreateInvoiceApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreateInvoiceError` | `src/TremvikPaymentsApi/Models/CreateInvoiceError.cs` |

### CreateInvoiceNotification

- **Auth**: `options.OAuth2Auth` (scopes: `write:invoices`)
- **Signature**: `CreateInvoiceNotification(CreateInvoiceNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceId`, `AccountId`, `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateInvoiceNotificationError>> CreateInvoiceNotificationAsResult(CreateInvoiceNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInvoiceNotificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 500, 504] · `TryGetInvoiceNotificationError([NotNullWhen(true)] out InvoiceNotificationError? value)` [422] · `TryGetInvoiceNotificationRateLimitedError([NotNullWhen(true)] out InvoiceNotificationRateLimitedError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInvoiceNotificationRequest` | `src/TremvikPaymentsApi/Requests/Invoices/CreateInvoiceNotificationRequest.cs` |
| `CreateInvoiceNotification` | `src/TremvikPaymentsApi/Models/CreateInvoiceNotification.cs` |
| `CreateInvoiceNotificationError` | `src/TremvikPaymentsApi/Errors/CreateInvoiceNotificationError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `InvoiceNotificationError` | `src/TremvikPaymentsApi/Models/InvoiceNotificationError.cs` |
| `InvoiceNotificationRateLimitedError` | `src/TremvikPaymentsApi/Models/InvoiceNotificationRateLimitedError.cs` |

### CreateInvoicePayment

- **Auth**: `options.OAuth2Auth` (scopes: `write:invoices`)
- **Signature**: `CreateInvoicePayment(CreateInvoicePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceId`, `AccountId`, `Body`
- **Returns**: `InvoicePayment`
- **Result**: `Task<ApiResult<InvoicePayment, CreateInvoicePaymentApiError>> CreateInvoicePaymentAsResult(CreateInvoicePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInvoicePaymentApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCreateInvoicePaymentError([NotNullWhen(true)] out CreateInvoicePaymentError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInvoicePaymentRequest` | `src/TremvikPaymentsApi/Requests/Invoices/CreateInvoicePaymentRequest.cs` |
| `CreateInvoicePayment` | `src/TremvikPaymentsApi/Models/CreateInvoicePayment.cs` |
| `InvoicePayment` | `src/TremvikPaymentsApi/Models/InvoicePayment.cs` |
| `CreateInvoicePaymentApiError` | `src/TremvikPaymentsApi/Errors/CreateInvoicePaymentApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CreateInvoicePaymentError` | `src/TremvikPaymentsApi/Models/CreateInvoicePaymentError.cs` |

### DeleteInvoice

- **Auth**: `options.OAuth2Auth` (scopes: `write:invoices`)
- **Signature**: `DeleteInvoice(DeleteInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteInvoiceError>> DeleteInvoiceAsResult(DeleteInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInvoiceRequest` | `src/TremvikPaymentsApi/Requests/Invoices/DeleteInvoiceRequest.cs` |
| `DeleteInvoiceError` | `src/TremvikPaymentsApi/Errors/DeleteInvoiceError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetInvoice

- **Auth**: `options.OAuth2Auth` (scopes: `read:invoices`)
- **Signature**: `GetInvoice(GetInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceId`, `AccountId`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, GetInvoiceError>> GetInvoiceAsResult(GetInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInvoiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInvoiceRequest` | `src/TremvikPaymentsApi/Requests/Invoices/GetInvoiceRequest.cs` |
| `Invoice` | `src/TremvikPaymentsApi/Models/Invoice.cs` |
| `GetInvoiceError` | `src/TremvikPaymentsApi/Errors/GetInvoiceError.cs` |

### ListInvoicePayments

- **Auth**: `options.OAuth2Auth` (scopes: `read:invoices`)
- **Signature**: `ListInvoicePayments(ListInvoicePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceId`, `AccountId`
- **Returns**: `IReadOnlyList<InvoicePayment>`
- **Result**: `Task<ApiResult<IReadOnlyList<InvoicePayment>, ListInvoicePaymentsError>> ListInvoicePaymentsAsResult(ListInvoicePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInvoicePaymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvoicePaymentsRequest` | `src/TremvikPaymentsApi/Requests/Invoices/ListInvoicePaymentsRequest.cs` |
| `InvoicePayment` | `src/TremvikPaymentsApi/Models/InvoicePayment.cs` |
| `ListInvoicePaymentsError` | `src/TremvikPaymentsApi/Errors/ListInvoicePaymentsError.cs` |

### ListInvoices

- **Auth**: `options.OAuth2Auth` (scopes: `read:invoices`)
- **Signature**: `ListInvoices(ListInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`, `status` ← `Status`, `customerAccountId` ← `CustomerAccountId`, `createdStartDateTime` ← `CreatedStartDateTime`, `createdEndDateTime` ← `CreatedEndDateTime`, `dueStartDateTime` ← `DueStartDateTime`, `dueEndDateTime` ← `DueEndDateTime`
- **Returns**: `IReadOnlyList<Invoice>`
- **Result**: `Task<ApiResult<IReadOnlyList<Invoice>, ListInvoicesError>> ListInvoicesAsResult(ListInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInvoicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetListInvoicesValidationError([NotNullWhen(true)] out ListInvoicesValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInvoicesRequest` | `src/TremvikPaymentsApi/Requests/Invoices/ListInvoicesRequest.cs` |
| `InvoiceStatus` | `src/TremvikPaymentsApi/Models/Enums/InvoiceStatus.cs` |
| `Invoice` | `src/TremvikPaymentsApi/Models/Invoice.cs` |
| `ListInvoicesError` | `src/TremvikPaymentsApi/Errors/ListInvoicesError.cs` |
| `ListInvoicesValidationError` | `src/TremvikPaymentsApi/Models/ListInvoicesValidationError.cs` |

### UpdateInvoice

- **Auth**: `options.OAuth2Auth` (scopes: `write:invoices`)
- **Signature**: `UpdateInvoice(UpdateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `InvoiceId`, `AccountId`, `Body`
- **Returns**: `Invoice`
- **Result**: `Task<ApiResult<Invoice, UpdateInvoiceApiError>> UpdateInvoiceAsResult(UpdateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateInvoiceApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetUpdateInvoiceError([NotNullWhen(true)] out UpdateInvoiceError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateInvoiceRequest` | `src/TremvikPaymentsApi/Requests/Invoices/UpdateInvoiceRequest.cs` |
| `UpdateInvoice` | `src/TremvikPaymentsApi/Models/UpdateInvoice.cs` |
| `Invoice` | `src/TremvikPaymentsApi/Models/Invoice.cs` |
| `UpdateInvoiceApiError` | `src/TremvikPaymentsApi/Errors/UpdateInvoiceApiError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `UpdateInvoiceError` | `src/TremvikPaymentsApi/Models/UpdateInvoiceError.cs` |

