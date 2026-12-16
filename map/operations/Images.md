<!-- Generated file — do not edit; regenerated with the SDK. -->

# Images — operations

Accessor: `client.Images` · Source: `src/TremvikPaymentsApi/Api/Images.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteImage

- **Auth**: `options.OAuth2Auth`
- **Signature**: `DeleteImage(DeleteImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ImageId`, `AccountId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteImageError>> DeleteImageAsResult(DeleteImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteImageRequest` | `src/TremvikPaymentsApi/Requests/Images/DeleteImageRequest.cs` |
| `DeleteImageError` | `src/TremvikPaymentsApi/Errors/DeleteImageError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |

### GetImageMetadata

- **Auth**: `options.OAuth2Auth`
- **Signature**: `GetImageMetadata(GetImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ImageId`, `AccountId`
- **Returns**: `ImageMetadata`
- **Result**: `Task<ApiResult<ImageMetadata, GetImageMetadataError>> GetImageMetadataAsResult(GetImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetImageMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImageMetadataRequest` | `src/TremvikPaymentsApi/Requests/Images/GetImageMetadataRequest.cs` |
| `ImageMetadata` | `src/TremvikPaymentsApi/Models/ImageMetadata.cs` |
| `GetImageMetadataError` | `src/TremvikPaymentsApi/Errors/GetImageMetadataError.cs` |

### GetPublicImage

- **Signature**: `GetPublicImage(GetPublicImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `PublicId`
- **Query params (wire ← C#)**: `size` ← `Size`
- **Returns**: `BinaryContent`
- **Result**: `Task<ApiResult<BinaryContent, GetPublicImageError>> GetPublicImageAsResult(GetPublicImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPublicImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 429, 500, 502, 503, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPublicImageRequest` | `src/TremvikPaymentsApi/Requests/Images/GetPublicImageRequest.cs` |
| `GetPublicImageError` | `src/TremvikPaymentsApi/Errors/GetPublicImageError.cs` |

### ListImageMetadata

- **Auth**: `options.OAuth2Auth`
- **Signature**: `ListImageMetadata(ListImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Query params (wire ← C#)**: `skip` ← `Skip`, `count` ← `Count`
- **Returns**: `IReadOnlyList<ImageMetadata>`
- **Result**: `Task<ApiResult<IReadOnlyList<ImageMetadata>, ListImageMetadataError>> ListImageMetadataAsResult(ListImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListImageMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImageMetadataRequest` | `src/TremvikPaymentsApi/Requests/Images/ListImageMetadataRequest.cs` |
| `ImageMetadata` | `src/TremvikPaymentsApi/Models/ImageMetadata.cs` |
| `ListImageMetadataError` | `src/TremvikPaymentsApi/Errors/ListImageMetadataError.cs` |

### UpdateImage

- **Auth**: `options.OAuth2Auth`
- **Signature**: `UpdateImage(UpdateImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ImageId`, `AccountId`, `Image`
- **Returns**: `ImageMetadata`
- **Result**: `Task<ApiResult<ImageMetadata, UpdateImageError>> UpdateImageAsResult(UpdateImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetImageRequestValidationError([NotNullWhen(true)] out ImageRequestValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateImageRequest` | `src/TremvikPaymentsApi/Requests/Images/UpdateImageRequest.cs` |
| `ImageMetadataRequest` | `src/TremvikPaymentsApi/Models/ImageMetadataRequest.cs` |
| `ImageMetadata` | `src/TremvikPaymentsApi/Models/ImageMetadata.cs` |
| `UpdateImageError` | `src/TremvikPaymentsApi/Errors/UpdateImageError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ImageRequestValidationError` | `src/TremvikPaymentsApi/Models/ImageRequestValidationError.cs` |

### UpdateImageMetadata

- **Auth**: `options.OAuth2Auth`
- **Signature**: `UpdateImageMetadata(UpdateImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ImageId`, `AccountId`, `Body`
- **Returns**: `ImageMetadata`
- **Result**: `Task<ApiResult<ImageMetadata, UpdateImageMetadataError>> UpdateImageMetadataAsResult(UpdateImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateImageMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetImageMetadataValidationError([NotNullWhen(true)] out ImageMetadataValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateImageMetadataRequest` | `src/TremvikPaymentsApi/Requests/Images/UpdateImageMetadataRequest.cs` |
| `ImageMetadataRequest` | `src/TremvikPaymentsApi/Models/ImageMetadataRequest.cs` |
| `ImageMetadata` | `src/TremvikPaymentsApi/Models/ImageMetadata.cs` |
| `UpdateImageMetadataError` | `src/TremvikPaymentsApi/Errors/UpdateImageMetadataError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ImageMetadataValidationError` | `src/TremvikPaymentsApi/Models/ImageMetadataValidationError.cs` |

### UploadImage

- **Auth**: `options.OAuth2Auth`
- **Signature**: `UploadImage(UploadImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `Image`
- **Returns**: `ImageMetadata`
- **Result**: `Task<ApiResult<ImageMetadata, UploadImageError>> UploadImageAsResult(UploadImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetImageMetadata([NotNullWhen(true)] out ImageMetadata? value)` [409] · `TryGetImageRequestValidationError([NotNullWhen(true)] out ImageRequestValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadImageRequest` | `src/TremvikPaymentsApi/Requests/Images/UploadImageRequest.cs` |
| `ImageMetadataRequest` | `src/TremvikPaymentsApi/Models/ImageMetadataRequest.cs` |
| `ImageMetadata` | `src/TremvikPaymentsApi/Models/ImageMetadata.cs` |
| `UploadImageError` | `src/TremvikPaymentsApi/Errors/UploadImageError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `ImageRequestValidationError` | `src/TremvikPaymentsApi/Models/ImageRequestValidationError.cs` |

