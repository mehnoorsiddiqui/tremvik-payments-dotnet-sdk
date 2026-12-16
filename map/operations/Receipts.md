<!-- Generated file — do not edit; regenerated with the SDK. -->

# Receipts — operations

Accessor: `client.Receipts` · Source: `src/TremvikPaymentsApi/Api/Receipts.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReceipts

- **Auth**: `options.OAuth2Auth` (scopes: `write:payments`)
- **Signature**: `CreateReceipts(CreateReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<ReceiptResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<ReceiptResponse>, CreateReceiptsError>> CreateReceiptsAsResult(CreateReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReceiptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetMapOfReceiptValidationError([NotNullWhen(true)] out IReadOnlyDictionary<string, ReceiptValidationError>? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReceiptsRequest` | `src/TremvikPaymentsApi/Requests/Receipts/CreateReceiptsRequest.cs` |
| `ReceiptRequest` | `src/TremvikPaymentsApi/Models/ReceiptRequest.cs` |
| `ReceiptResponse` | `src/TremvikPaymentsApi/Models/ReceiptResponse.cs` |
| `CreateReceiptsError` | `src/TremvikPaymentsApi/Errors/CreateReceiptsError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ReceiptValidationError` | `src/TremvikPaymentsApi/Models/ReceiptValidationError.cs` |

### ListReceipts

- **Auth**: `options.OAuth2Auth` (scopes: `read:payments`)
- **Signature**: `ListReceipts(ListReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `id` ← `Id`
- **Returns**: `IReadOnlyList<ReceiptResponse>`
- **Result**: `Task<ApiResult<IReadOnlyList<ReceiptResponse>, ListReceiptsError>> ListReceiptsAsResult(ListReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReceiptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReceiptsRequest` | `src/TremvikPaymentsApi/Requests/Receipts/ListReceiptsRequest.cs` |
| `ReceiptResponse` | `src/TremvikPaymentsApi/Models/ReceiptResponse.cs` |
| `ListReceiptsError` | `src/TremvikPaymentsApi/Errors/ListReceiptsError.cs` |

