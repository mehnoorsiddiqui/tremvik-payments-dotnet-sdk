<!-- Generated file — do not edit; regenerated with the SDK. -->

# EndToEndEncryption — operations

Accessor: `client.EndToEndEncryption` · Source: `src/TremvikPaymentsApi/Api/EndToEndEncryption.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GenerateEndToEndKey

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GenerateEndToEndKey(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `JsonWebKey`
- **Result**: `Task<ApiResult<JsonWebKey, GenerateEndToEndKeyError>> GenerateEndToEndKeyAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GenerateEndToEndKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `JsonWebKey` | `src/TremvikPaymentsApi/Models/JsonWebKey.cs` |
| `GenerateEndToEndKeyError` | `src/TremvikPaymentsApi/Errors/GenerateEndToEndKeyError.cs` |

### TestEndToEndToken

- **Auth**: `options.OAuth2Auth` (scopes: `read:ping`)
- **Signature**: `TestEndToEndToken(TestEndToEndTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TestEndToEndTokenError>> TestEndToEndTokenAsResult(TestEndToEndTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestEndToEndTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestEndToEndTokenRequest` | `src/TremvikPaymentsApi/Requests/EndToEndEncryption/TestEndToEndTokenRequest.cs` |
| `E2EeToken` | `src/TremvikPaymentsApi/Models/E2EeToken.cs` |
| `TestEndToEndTokenError` | `src/TremvikPaymentsApi/Errors/TestEndToEndTokenError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

