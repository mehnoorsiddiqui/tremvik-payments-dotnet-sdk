<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payments — operations

Accessor: `client.Payments` · Source: `src/TremvikPaymentsApi/Api/Payments.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetPayments

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `BatchGetPayments(BatchGetPaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `IReadOnlyDictionary<string, Payment>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, Payment>, BatchGetPaymentsError>> BatchGetPaymentsAsResult(BatchGetPaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetPaymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetPaymentsOperationRequest` | `src/TremvikPaymentsApi/Requests/Payments/BatchGetPaymentsOperationRequest.cs` |
| `BatchGetPaymentsRequest` | `src/TremvikPaymentsApi/Models/BatchGetPaymentsRequest.cs` |
| `Payment` | `src/TremvikPaymentsApi/Models/Payment.cs` |
| `BatchGetPaymentsError` | `src/TremvikPaymentsApi/Errors/BatchGetPaymentsError.cs` |

### CreateCapture

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreateCapture(CreateCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `XIdempotencyKey`, `AccountId`, `Body`
- **Returns**: `Capture`
- **Result**: `Task<ApiResult<Capture, CreateCaptureError>> CreateCaptureAsResult(CreateCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCaptureError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetCaptureValidationError([NotNullWhen(true)] out CaptureValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCaptureRequest` | `src/TremvikPaymentsApi/Requests/Payments/CreateCaptureRequest.cs` |
| `CreateCapture` | `src/TremvikPaymentsApi/Models/CreateCapture.cs` |
| `Capture` | `src/TremvikPaymentsApi/Models/Capture.cs` |
| `CreateCaptureError` | `src/TremvikPaymentsApi/Errors/CreateCaptureError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `CaptureValidationError` | `src/TremvikPaymentsApi/Models/CaptureValidationError.cs` |

### CreatePayment

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreatePayment(CreatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XIdempotencyKey`, `AccountId`, `Body`
- **Returns**: `CreatePaymentResponse`
- **Result**: `Task<ApiResult<CreatePaymentResponse, CreatePaymentError>> CreatePaymentAsResult(CreatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 429, 500, 504] · `TryGetPaymentValidationError([NotNullWhen(true)] out PaymentValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentRequest` | `src/TremvikPaymentsApi/Requests/Payments/CreatePaymentRequest.cs` |
| `PaymentResponseMode` | `src/TremvikPaymentsApi/Models/Enums/PaymentResponseMode.cs` |
| `CreatePayment` | `src/TremvikPaymentsApi/Models/CreatePayment.cs` |
| `CreatePaymentResponse` | `src/TremvikPaymentsApi/Models/AnyOf/CreatePaymentResponse.cs` |
| `CreatePaymentError` | `src/TremvikPaymentsApi/Errors/CreatePaymentError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PaymentValidationError` | `src/TremvikPaymentsApi/Models/PaymentValidationError.cs` |

### CreatePaymentRoutes

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreatePaymentRoutes(CreatePaymentRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Body`
- **Returns**: `PaymentRoutes`
- **Result**: `Task<ApiResult<PaymentRoutes, CreatePaymentRoutesError>> CreatePaymentRoutesAsResult(CreatePaymentRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePaymentRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetPaymentRoutesValidationError([NotNullWhen(true)] out PaymentRoutesValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePaymentRoutesRequest` | `src/TremvikPaymentsApi/Requests/Payments/CreatePaymentRoutesRequest.cs` |
| `CreatePaymentRoutes` | `src/TremvikPaymentsApi/Models/CreatePaymentRoutes.cs` |
| `PaymentRoutes` | `src/TremvikPaymentsApi/Models/PaymentRoutes.cs` |
| `CreatePaymentRoutesError` | `src/TremvikPaymentsApi/Errors/CreatePaymentRoutesError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `PaymentRoutesValidationError` | `src/TremvikPaymentsApi/Models/PaymentRoutesValidationError.cs` |

### CreateReversal

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreateReversal(CreateReversalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `XIdempotencyKey`, `AccountId`, `Body`
- **Returns**: `Reversal`
- **Result**: `Task<ApiResult<Reversal, CreateReversalError>> CreateReversalAsResult(CreateReversalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReversalError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetReversalValidationError([NotNullWhen(true)] out ReversalValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReversalRequest` | `src/TremvikPaymentsApi/Requests/Payments/CreateReversalRequest.cs` |
| `CreateReversal` | `src/TremvikPaymentsApi/Models/CreateReversal.cs` |
| `Reversal` | `src/TremvikPaymentsApi/Models/AnyOf/Reversal.cs` |
| `CreateReversalError` | `src/TremvikPaymentsApi/Errors/CreateReversalError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ReversalValidationError` | `src/TremvikPaymentsApi/Models/ReversalValidationError.cs` |

### CreateVoid

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreateVoid(CreateVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `XIdempotencyKey`, `AccountId`, `Body`
- **Returns**: `VoidModel`
- **Result**: `Task<ApiResult<VoidModel, CreateVoidError>> CreateVoidAsResult(CreateVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVoidError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVoidRequest` | `src/TremvikPaymentsApi/Requests/Payments/CreateVoidRequest.cs` |
| `CreateVoid` | `src/TremvikPaymentsApi/Models/CreateVoid.cs` |
| `VoidModel` | `src/TremvikPaymentsApi/Models/VoidModel.cs` |
| `CreateVoidError` | `src/TremvikPaymentsApi/Errors/CreateVoidError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### GetCapture

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetCapture(GetCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `CaptureId`, `AccountId`
- **Returns**: `Capture`
- **Result**: `Task<ApiResult<Capture, GetCaptureError>> GetCaptureAsResult(GetCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCaptureError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCaptureRequest` | `src/TremvikPaymentsApi/Requests/Payments/GetCaptureRequest.cs` |
| `Capture` | `src/TremvikPaymentsApi/Models/Capture.cs` |
| `GetCaptureError` | `src/TremvikPaymentsApi/Errors/GetCaptureError.cs` |

### GetPayment

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetPayment(GetPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `AccountId`
- **Returns**: `Payment`
- **Result**: `Task<ApiResult<Payment, GetPaymentError>> GetPaymentAsResult(GetPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentRequest` | `src/TremvikPaymentsApi/Requests/Payments/GetPaymentRequest.cs` |
| `Payment` | `src/TremvikPaymentsApi/Models/Payment.cs` |
| `GetPaymentError` | `src/TremvikPaymentsApi/Errors/GetPaymentError.cs` |

### GetPaymentRiskOutcomes

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetPaymentRiskOutcomes(GetPaymentRiskOutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`
- **Returns**: `PartnerRiskOutcomesResponse`
- **Result**: `Task<ApiResult<PartnerRiskOutcomesResponse, GetPaymentRiskOutcomesError>> GetPaymentRiskOutcomesAsResult(GetPaymentRiskOutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPaymentRiskOutcomesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPaymentRiskOutcomesRequest` | `src/TremvikPaymentsApi/Requests/Payments/GetPaymentRiskOutcomesRequest.cs` |
| `PartnerRiskOutcomesResponse` | `src/TremvikPaymentsApi/Models/PartnerRiskOutcomesResponse.cs` |
| `GetPaymentRiskOutcomesError` | `src/TremvikPaymentsApi/Errors/GetPaymentRiskOutcomesError.cs` |

### GetVoid

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetVoid(GetVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `VoidId`, `AccountId`
- **Returns**: `VoidModel`
- **Result**: `Task<ApiResult<VoidModel, GetVoidError>> GetVoidAsResult(GetVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetVoidError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVoidRequest` | `src/TremvikPaymentsApi/Requests/Payments/GetVoidRequest.cs` |
| `VoidModel` | `src/TremvikPaymentsApi/Models/VoidModel.cs` |
| `GetVoidError` | `src/TremvikPaymentsApi/Errors/GetVoidError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### ListCaptures

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListCaptures(ListCapturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `AccountId`
- **Returns**: `IReadOnlyList<Capture>`
- **Result**: `Task<ApiResult<IReadOnlyList<Capture>, ListCapturesError>> ListCapturesAsResult(ListCapturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCapturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCapturesRequest` | `src/TremvikPaymentsApi/Requests/Payments/ListCapturesRequest.cs` |
| `Capture` | `src/TremvikPaymentsApi/Models/Capture.cs` |
| `ListCapturesError` | `src/TremvikPaymentsApi/Errors/ListCapturesError.cs` |

### ListPaymentEvents

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListPaymentEvents(ListPaymentEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `AccountId`
- **Returns**: `IReadOnlyList<PaymentEvent>`
- **Result**: `Task<ApiResult<IReadOnlyList<PaymentEvent>, ListPaymentEventsError>> ListPaymentEventsAsResult(ListPaymentEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPaymentEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentEventsRequest` | `src/TremvikPaymentsApi/Requests/Payments/ListPaymentEventsRequest.cs` |
| `PaymentEvent` | `src/TremvikPaymentsApi/Models/PaymentEvent.cs` |
| `ListPaymentEventsError` | `src/TremvikPaymentsApi/Errors/ListPaymentEventsError.cs` |

### ListPayments

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListPayments(ListPaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `accountIds` ← `AccountIds` (comma-separated), `status` ← `Status`, `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`, `groupId` ← `GroupId`, `scheduleId` ← `ScheduleId`, `paymentLinkCode` ← `PaymentLinkCode`, `refunded` ← `Refunded`, `disputed` ← `Disputed`, `foreignId` ← `ForeignId`, `authorizationIds` ← `AuthorizationIds` (comma-separated), `invoiceIds` ← `InvoiceIds` (comma-separated), `paymentTypes` ← `PaymentTypes` (comma-separated), `skip` ← `Skip`, `count` ← `Count`, `cursor` ← `Cursor`
- **Returns**: `IReadOnlyList<Payment>`
- **Result**: `Task<ApiResult<IReadOnlyList<Payment>, ListPaymentsError>> ListPaymentsAsResult(ListPaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPaymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetListPaymentsValidationError([NotNullWhen(true)] out ListPaymentsValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPaymentsRequest` | `src/TremvikPaymentsApi/Requests/Payments/ListPaymentsRequest.cs` |
| `PaymentStatus` | `src/TremvikPaymentsApi/Models/Enums/PaymentStatus.cs` |
| `PaymentType` | `src/TremvikPaymentsApi/Models/Enums/PaymentType.cs` |
| `Payment` | `src/TremvikPaymentsApi/Models/Payment.cs` |
| `ListPaymentsError` | `src/TremvikPaymentsApi/Errors/ListPaymentsError.cs` |
| `ListPaymentsValidationError` | `src/TremvikPaymentsApi/Models/ListPaymentsValidationError.cs` |

### ListVoids

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListVoids(ListVoidsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `AccountId`
- **Query params (wire ← C#)**: `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `Pageable<VoidPage, VoidModel>`
- **Result**: `Pageable<ApiResult<VoidPage, ListVoidsError>, VoidModel> ListVoidsAsResult(ListVoidsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVoidsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorDetails([NotNullWhen(true)] out ErrorDetails? value)` [400, 404, 409, 422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]
- **Pagination**: cursor-based via `Pageable` — `Cursor`

| Type | Source |
| --- | --- |
| `ListVoidsRequest` | `src/TremvikPaymentsApi/Requests/Payments/ListVoidsRequest.cs` |
| `VoidPage` | `src/TremvikPaymentsApi/Models/VoidPage.cs` |
| `ListVoidsError` | `src/TremvikPaymentsApi/Errors/ListVoidsError.cs` |
| `ErrorDetails` | `src/TremvikPaymentsApi/Models/ErrorDetails.cs` |

### UpdatePayment

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `UpdatePayment(UpdatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PaymentId`, `AccountId`, `Body`
- **Returns**: `Payment`
- **Result**: `Task<ApiResult<Payment, UpdatePaymentError>> UpdatePaymentAsResult(UpdatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePaymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetPatchPaymentValidationError([NotNullWhen(true)] out PatchPaymentValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePaymentRequest` | `src/TremvikPaymentsApi/Requests/Payments/UpdatePaymentRequest.cs` |
| `PatchPayment` | `src/TremvikPaymentsApi/Models/PatchPayment.cs` |
| `Payment` | `src/TremvikPaymentsApi/Models/Payment.cs` |
| `UpdatePaymentError` | `src/TremvikPaymentsApi/Errors/UpdatePaymentError.cs` |
| `PatchPaymentValidationError` | `src/TremvikPaymentsApi/Models/PatchPaymentValidationError.cs` |

