<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ping — operations

Accessor: `client.Ping` · Source: `src/TremvikPaymentsApi/Api/Ping.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PingInvoke

- **Auth**: `options.OAuth2Auth` (scopes: `read:ping`)
- **Signature**: `PingInvoke(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PingError>> PingInvokeAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PingError` | `src/TremvikPaymentsApi/Errors/PingError.cs` |

