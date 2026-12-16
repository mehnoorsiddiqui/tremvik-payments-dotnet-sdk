<!-- Generated file — do not edit; regenerated with the SDK. -->

# Avatars — operations

Accessor: `client.Avatars` · Source: `src/TremvikPaymentsApi/Api/Avatars.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAvatar

- **Auth**: `options.OAuth2Auth` (scopes: `write:accounts`)
- **Signature**: `DeleteAvatar(DeleteAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UniqueId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAvatarError>> DeleteAvatarAsResult(DeleteAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAvatarError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAvatarRequest` | `src/TremvikPaymentsApi/Requests/Avatars/DeleteAvatarRequest.cs` |
| `DeleteAvatarError` | `src/TremvikPaymentsApi/Errors/DeleteAvatarError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetAvatar

- **Auth**: `options.OAuth2Auth` (scopes: `read:profile-augmentation`)
- **Signature**: `GetAvatar(GetAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UniqueId`
- **Returns**: `BinaryContent`
- **Result**: `Task<ApiResult<BinaryContent, GetAvatarError>> GetAvatarAsResult(GetAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAvatarError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAvatarRequest` | `src/TremvikPaymentsApi/Requests/Avatars/GetAvatarRequest.cs` |
| `GetAvatarError` | `src/TremvikPaymentsApi/Errors/GetAvatarError.cs` |

### UploadAvatar

- **Auth**: `options.OAuth2Auth` (scopes: `write:accounts`)
- **Signature**: `UploadAvatar(UploadAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UniqueId`, `File`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UploadAvatarError>> UploadAvatarAsResult(UploadAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadAvatarError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 413, 415, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadAvatarRequest` | `src/TremvikPaymentsApi/Requests/Avatars/UploadAvatarRequest.cs` |
| `UploadAvatarError` | `src/TremvikPaymentsApi/Errors/UploadAvatarError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

