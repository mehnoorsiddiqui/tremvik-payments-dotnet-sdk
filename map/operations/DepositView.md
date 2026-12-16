<!-- Generated file — do not edit; regenerated with the SDK. -->

# DepositView — operations

Accessor: `client.DepositView` · Source: `src/TremvikPaymentsApi/Api/DepositView.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDepositAccount

- **Auth**: `options.OAuth2Auth` (scopes: `write:profile`)
- **Signature**: `CreateDepositAccount(CreateDepositAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `XSourceSystem`, `Body`
- **Returns**: `DepositAccountIngestedResponse`
- **Result**: `Task<ApiResult<DepositAccountIngestedResponse, CreateDepositAccountError>> CreateDepositAccountAsResult(CreateDepositAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDepositAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetDepositAccountValidationError([NotNullWhen(true)] out DepositAccountValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDepositAccountRequest` | `src/TremvikPaymentsApi/Requests/DepositView/CreateDepositAccountRequest.cs` |
| `SourceSystem` | `src/TremvikPaymentsApi/Models/Enums/SourceSystem.cs` |
| `DepositAccountIngestedResponse` | `src/TremvikPaymentsApi/Models/DepositAccountIngestedResponse.cs` |
| `CreateDepositAccountError` | `src/TremvikPaymentsApi/Errors/CreateDepositAccountError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `DepositAccountValidationError` | `src/TremvikPaymentsApi/Models/DepositAccountValidationError.cs` |

