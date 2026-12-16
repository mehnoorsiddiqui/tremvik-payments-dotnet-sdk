<!-- Generated file — do not edit; regenerated with the SDK. -->

# Disputes — operations

Accessor: `client.Disputes` · Source: `src/TremvikPaymentsApi/Api/Disputes.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptDispute

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `AcceptDispute(AcceptDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `AccountId`
- **Returns**: `Dispute`
- **Result**: `Task<ApiResult<Dispute, AcceptDisputeError>> AcceptDisputeAsResult(AcceptDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptDisputeError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptDisputeRequest` | `src/TremvikPaymentsApi/Requests/Disputes/AcceptDisputeRequest.cs` |
| `Dispute` | `src/TremvikPaymentsApi/Models/Dispute.cs` |
| `AcceptDisputeError` | `src/TremvikPaymentsApi/Errors/AcceptDisputeError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### DeleteDisputeEvidenceFile

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `DeleteDisputeEvidenceFile(DeleteDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `EvidenceId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDisputeEvidenceFileError>> DeleteDisputeEvidenceFileAsResult(DeleteDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDisputeEvidenceFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDisputeEvidenceFileRequest` | `src/TremvikPaymentsApi/Requests/Disputes/DeleteDisputeEvidenceFileRequest.cs` |
| `DeleteDisputeEvidenceFileError` | `src/TremvikPaymentsApi/Errors/DeleteDisputeEvidenceFileError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetDispute

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetDispute(GetDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `AccountId`
- **Returns**: `Dispute`
- **Result**: `Task<ApiResult<Dispute, GetDisputeError>> GetDisputeAsResult(GetDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDisputeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDisputeRequest` | `src/TremvikPaymentsApi/Requests/Disputes/GetDisputeRequest.cs` |
| `Dispute` | `src/TremvikPaymentsApi/Models/Dispute.cs` |
| `GetDisputeError` | `src/TremvikPaymentsApi/Errors/GetDisputeError.cs` |

### GetDisputeEvidence

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetDisputeEvidence(GetDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `EvidenceId`, `AccountId`
- **Returns**: `DisputeEvidenceResponse`
- **Result**: `Task<ApiResult<DisputeEvidenceResponse, GetDisputeEvidenceError>> GetDisputeEvidenceAsResult(GetDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDisputeEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDisputeEvidenceRequest` | `src/TremvikPaymentsApi/Requests/Disputes/GetDisputeEvidenceRequest.cs` |
| `DisputeEvidenceResponse` | `src/TremvikPaymentsApi/Models/DisputeEvidenceResponse.cs` |
| `GetDisputeEvidenceError` | `src/TremvikPaymentsApi/Errors/GetDisputeEvidenceError.cs` |

### GetDisputeEvidenceData

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `GetDisputeEvidenceData(GetDisputeEvidenceDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `EvidenceId`, `AccountId`
- **Returns**: `BinaryContent`
- **Result**: `Task<ApiResult<BinaryContent, GetDisputeEvidenceDataError>> GetDisputeEvidenceDataAsResult(GetDisputeEvidenceDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDisputeEvidenceDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDisputeEvidenceDataRequest` | `src/TremvikPaymentsApi/Requests/Disputes/GetDisputeEvidenceDataRequest.cs` |
| `GetDisputeEvidenceDataError` | `src/TremvikPaymentsApi/Errors/GetDisputeEvidenceDataError.cs` |

### ListDisputeEvidence

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListDisputeEvidence(ListDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `AccountId`
- **Returns**: `IReadOnlyList<DisputeEvidenceResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<DisputeEvidenceResponse>, ListDisputeEvidenceError>> ListDisputeEvidenceAsResult(ListDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDisputeEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDisputeEvidenceRequest` | `src/TremvikPaymentsApi/Requests/Disputes/ListDisputeEvidenceRequest.cs` |
| `DisputeEvidenceResponse` | `src/TremvikPaymentsApi/Models/DisputeEvidenceResponse.cs` |
| `ListDisputeEvidenceError` | `src/TremvikPaymentsApi/Errors/ListDisputeEvidenceError.cs` |

### ListDisputes

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListDisputes(ListDisputesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `startDateTime` ← `StartDateTime`, `endDateTime` ← `EndDateTime`, `respondStartDateTime` ← `RespondStartDateTime`, `respondEndDateTime` ← `RespondEndDateTime`, `status` ← `Status`, `merchantAccountId` ← `MerchantAccountId`, `cardholderAccountId` ← `CardholderAccountId`, `disputeIds` ← `DisputeIds` (comma-separated), `paymentIds` ← `PaymentIds` (comma-separated), `orderBy` ← `OrderBy`, `cursor` ← `Cursor`, `limit` ← `Limit`
- **Returns**: `Pageable<DisputePage, Dispute>`
- **Result**: `Pageable<ApiResult<DisputePage, ListDisputesError>, Dispute> ListDisputesAsResult(ListDisputesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDisputesError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]
- **Pagination**: cursor-based via `Pageable` — `Cursor`

| Type | Source |
| --- | --- |
| `ListDisputesRequest` | `src/TremvikPaymentsApi/Requests/Disputes/ListDisputesRequest.cs` |
| `DisputeStatus` | `src/TremvikPaymentsApi/Models/Enums/DisputeStatus.cs` |
| `DisputePage` | `src/TremvikPaymentsApi/Models/DisputePage.cs` |
| `ListDisputesError` | `src/TremvikPaymentsApi/Errors/ListDisputesError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### SubmitDisputeEvidence

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `SubmitDisputeEvidence(SubmitDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `AccountId`
- **Returns**: `Dispute`
- **Result**: `Task<ApiResult<Dispute, SubmitDisputeEvidenceError>> SubmitDisputeEvidenceAsResult(SubmitDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitDisputeEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitDisputeEvidenceRequest` | `src/TremvikPaymentsApi/Requests/Disputes/SubmitDisputeEvidenceRequest.cs` |
| `Dispute` | `src/TremvikPaymentsApi/Models/Dispute.cs` |
| `SubmitDisputeEvidenceError` | `src/TremvikPaymentsApi/Errors/SubmitDisputeEvidenceError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### UpdateDisputeEvidence

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `UpdateDisputeEvidence(UpdateDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `EvidenceId`, `AccountId`, `Body`
- **Returns**: `DisputeEvidenceResponse`
- **Result**: `Task<ApiResult<DisputeEvidenceResponse, UpdateDisputeEvidenceError>> UpdateDisputeEvidenceAsResult(UpdateDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDisputeEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDisputeEvidenceRequest` | `src/TremvikPaymentsApi/Requests/Disputes/UpdateDisputeEvidenceRequest.cs` |
| `UpdateEvidence` | `src/TremvikPaymentsApi/Models/UpdateEvidence.cs` |
| `DisputeEvidenceResponse` | `src/TremvikPaymentsApi/Models/DisputeEvidenceResponse.cs` |
| `UpdateDisputeEvidenceError` | `src/TremvikPaymentsApi/Errors/UpdateDisputeEvidenceError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### UploadDisputeEvidenceFile

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `UploadDisputeEvidenceFile(UploadDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `AccountId`, `File`, `EvidenceType`
- **Returns**: `EvidenceUploadResponse`
- **Result**: `Task<ApiResult<EvidenceUploadResponse, UploadDisputeEvidenceFileError>> UploadDisputeEvidenceFileAsResult(UploadDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadDisputeEvidenceFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetFileUploadValidationError([NotNullWhen(true)] out FileUploadValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadDisputeEvidenceFileRequest` | `src/TremvikPaymentsApi/Requests/Disputes/UploadDisputeEvidenceFileRequest.cs` |
| `EvidenceType` | `src/TremvikPaymentsApi/Models/Enums/EvidenceType.cs` |
| `EvidenceUploadResponse` | `src/TremvikPaymentsApi/Models/EvidenceUploadResponse.cs` |
| `UploadDisputeEvidenceFileError` | `src/TremvikPaymentsApi/Errors/UploadDisputeEvidenceFileError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `FileUploadValidationError` | `src/TremvikPaymentsApi/Models/FileUploadValidationError.cs` |

### UploadDisputeEvidenceText

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `UploadDisputeEvidenceText(UploadDisputeEvidenceTextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DisputeId`, `AccountId`, `Body`
- **Returns**: `EvidenceTextResponse`
- **Result**: `Task<ApiResult<EvidenceTextResponse, UploadDisputeEvidenceTextError>> UploadDisputeEvidenceTextAsResult(UploadDisputeEvidenceTextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadDisputeEvidenceTextError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadDisputeEvidenceTextRequest` | `src/TremvikPaymentsApi/Requests/Disputes/UploadDisputeEvidenceTextRequest.cs` |
| `CreateEvidenceText` | `src/TremvikPaymentsApi/Models/CreateEvidenceText.cs` |
| `EvidenceTextResponse` | `src/TremvikPaymentsApi/Models/EvidenceTextResponse.cs` |
| `UploadDisputeEvidenceTextError` | `src/TremvikPaymentsApi/Errors/UploadDisputeEvidenceTextError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

