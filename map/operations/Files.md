<!-- Generated file — do not edit; regenerated with the SDK. -->

# Files — operations

Accessor: `client.Files` · Source: `src/TremvikPaymentsApi/Api/Files.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DownloadFile

- **Auth**: `options.OAuth2Auth` (scopes: `download:files`)
- **Signature**: `DownloadFile(DownloadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileId`, `AccountId`
- **Returns**: `BinaryContent`
- **Result**: `Task<ApiResult<BinaryContent, DownloadFileError>> DownloadFileAsResult(DownloadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DownloadFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DownloadFileRequest` | `src/TremvikPaymentsApi/Requests/Files/DownloadFileRequest.cs` |
| `DownloadFileError` | `src/TremvikPaymentsApi/Errors/DownloadFileError.cs` |

### GetFileDetails

- **Auth**: `options.OAuth2Auth` (scopes: `read:files`)
- **Signature**: `GetFileDetails(GetFileDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileId`, `AccountId`
- **Returns**: `FileDetails`
- **Result**: `Task<ApiResult<FileDetails, GetFileDetailsError>> GetFileDetailsAsResult(GetFileDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFileDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFileDetailsRequest` | `src/TremvikPaymentsApi/Requests/Files/GetFileDetailsRequest.cs` |
| `FileDetails` | `src/TremvikPaymentsApi/Models/FileDetails.cs` |
| `GetFileDetailsError` | `src/TremvikPaymentsApi/Errors/GetFileDetailsError.cs` |

### ListFiles

- **Auth**: `options.OAuth2Auth` (scopes: `read:files`)
- **Signature**: `ListFiles(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`
- **Returns**: `IReadOnlyList<FileDetails>`
- **Result**: `Task<ApiResult<IReadOnlyList<FileDetails>, ListFilesError>> ListFilesAsResult(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 429, 500, 504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFilesRequest` | `src/TremvikPaymentsApi/Requests/Files/ListFilesRequest.cs` |
| `FileDetails` | `src/TremvikPaymentsApi/Models/FileDetails.cs` |
| `ListFilesError` | `src/TremvikPaymentsApi/Errors/ListFilesError.cs` |

### UploadFile

- **Auth**: `options.OAuth2Auth` (scopes: `write:files`)
- **Signature**: `UploadFile(UploadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccountId`, `File`, `FilePurpose`
- **Returns**: `FileDetails`
- **Result**: `Task<ApiResult<FileDetails, UploadFileError>> UploadFileAsResult(UploadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UploadFileError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericError([NotNullWhen(true)] out GenericError? value)` [400, 409] · `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 403, 404, 429, 500, 504] · `TryGetFileValidationError([NotNullWhen(true)] out FileValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadFileRequest` | `src/TremvikPaymentsApi/Requests/Files/UploadFileRequest.cs` |
| `FilePurpose` | `src/TremvikPaymentsApi/Models/Enums/FilePurpose.cs` |
| `FileUploadMetadata` | `src/TremvikPaymentsApi/Models/FileUploadMetadata.cs` |
| `FileDetails` | `src/TremvikPaymentsApi/Models/FileDetails.cs` |
| `UploadFileError` | `src/TremvikPaymentsApi/Errors/UploadFileError.cs` |
| `GenericError` | `src/TremvikPaymentsApi/Models/GenericError.cs` |
| `FileValidationError` | `src/TremvikPaymentsApi/Models/FileValidationError.cs` |

