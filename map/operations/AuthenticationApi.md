<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuthenticationApi — operations

Accessor: `client.AuthenticationApi` · Source: `src/TremvikPaymentsApi/Api/AuthenticationApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessToken

- **Signature**: `CreateAccessToken(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GrantType`
- **Returns**: `AuthToken`
- **Result**: `Task<ApiResult<AuthToken, CreateAccessTokenError>> CreateAccessTokenAsResult(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetAuthTokenRequestError([NotNullWhen(true)] out AuthTokenRequestError? value)` [422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessTokenRequest` | `src/TremvikPaymentsApi/Requests/AuthenticationApi/CreateAccessTokenRequest.cs` |
| `GrantType` | `src/TremvikPaymentsApi/Models/Enums/GrantType.cs` |
| `OAuth2ClientType` | `src/TremvikPaymentsApi/Models/Enums/OAuth2ClientType.cs` |
| `AuthToken` | `src/TremvikPaymentsApi/Models/AuthToken.cs` |
| `CreateAccessTokenError` | `src/TremvikPaymentsApi/Errors/CreateAccessTokenError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `AuthTokenRequestError` | `src/TremvikPaymentsApi/Models/AuthTokenRequestError.cs` |

### RevokeAccessToken

- **Auth**: `options.OAuth2Auth`
- **Signature**: `RevokeAccessToken(RevokeAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Token`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RevokeAccessTokenError>> RevokeAccessTokenAsResult(RevokeAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetRevokeTokenRequestError([NotNullWhen(true)] out RevokeTokenRequestError? value)` [422] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeAccessTokenRequest` | `src/TremvikPaymentsApi/Requests/AuthenticationApi/RevokeAccessTokenRequest.cs` |
| `TokenTypeHint` | `src/TremvikPaymentsApi/Models/Enums/TokenTypeHint.cs` |
| `RevokeAccessTokenError` | `src/TremvikPaymentsApi/Errors/RevokeAccessTokenError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `RevokeTokenRequestError` | `src/TremvikPaymentsApi/Models/RevokeTokenRequestError.cs` |

