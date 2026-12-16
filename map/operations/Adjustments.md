<!-- Generated file — do not edit; regenerated with the SDK. -->

# Adjustments — operations

Accessor: `client.Adjustments` · Source: `src/TremvikPaymentsApi/Api/Adjustments.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAdjustment

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `GetAdjustment(GetAdjustmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AdjustmentId`, `AccountId`
- **Returns**: `Adjustment`
- **Result**: `Task<ApiResult<Adjustment, GetAdjustmentError>> GetAdjustmentAsResult(GetAdjustmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAdjustmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdjustmentRequest` | `src/TremvikPaymentsApi/Requests/Adjustments/GetAdjustmentRequest.cs` |
| `Adjustment` | `src/TremvikPaymentsApi/Models/Adjustment.cs` |
| `GetAdjustmentError` | `src/TremvikPaymentsApi/Errors/GetAdjustmentError.cs` |

### ListAdjustments

- **Auth**: `options.OAuth2Auth` (scopes: `read:purses`)
- **Signature**: `ListAdjustments(ListAdjustmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `purseId` ← `PurseId`
- **Returns**: `IReadOnlyList<Adjustment>`
- **Result**: `Task<ApiResult<IReadOnlyList<Adjustment>, ListAdjustmentsError>> ListAdjustmentsAsResult(ListAdjustmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAdjustmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAdjustmentsRequest` | `src/TremvikPaymentsApi/Requests/Adjustments/ListAdjustmentsRequest.cs` |
| `Adjustment` | `src/TremvikPaymentsApi/Models/Adjustment.cs` |
| `ListAdjustmentsError` | `src/TremvikPaymentsApi/Errors/ListAdjustmentsError.cs` |

