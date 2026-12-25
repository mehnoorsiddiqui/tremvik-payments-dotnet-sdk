# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [TremvikPaymentsApiClient](src/TremvikPaymentsApi/TremvikPaymentsApiClient.cs)

## AccountReaderApps

> Source: [AccountReaderApps](src/TremvikPaymentsApi/Api/AccountReaderApps.cs)

<details>
<summary><code>Task&lt;AccountReaderApp&gt; GetAccountReaderApp(GetAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verifies if a specific Reader App is linked to an Account. This endpoint acts as a validation check for the link's existence.

Token scopes needed: `read:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountReaderApps.GetAccountReaderApp(new GetAccountReaderAppRequest
    {
        AccountId = "2088de6f-e910-2a3c-901e-ba93a5a96969",
        ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
    });
    // TODO: Handle 'response' of type AccountReaderApp
}
catch (ApiException<GetAccountReaderAppError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountReaderApps.GetAccountReaderAppAsResult(new GetAccountReaderAppRequest
{
    AccountId = "2088de6f-e910-2a3c-901e-ba93a5a96969",
    ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AccountReaderApp
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountReaderAppRequest](src/TremvikPaymentsApi/Requests/AccountReaderApps/GetAccountReaderAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountReaderApp](src/TremvikPaymentsApi/Models/AccountReaderApp.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAccountReaderAppError](src/TremvikPaymentsApi/Errors/GetAccountReaderAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AccountReaderApp, GetAccountReaderAppError&gt;&gt; GetAccountReaderAppAsResult(GetAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TerminalConfiguration&gt; GetTerminalConfiguration(GetTerminalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch the configuration for a given Reader App linked to a specific Account.

Token scopes needed: `read:terminal-configuration`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountReaderApps.GetTerminalConfiguration(new GetTerminalConfigurationRequest
    {
        ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type TerminalConfiguration
}
catch (ApiException<GetTerminalConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountReaderApps.GetTerminalConfigurationAsResult(new GetTerminalConfigurationRequest
{
    ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TerminalConfiguration
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTerminalConfigurationRequest](src/TremvikPaymentsApi/Requests/AccountReaderApps/GetTerminalConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TerminalConfiguration](src/TremvikPaymentsApi/Models/TerminalConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetTerminalConfigurationError](src/TremvikPaymentsApi/Errors/GetTerminalConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TerminalConfiguration, GetTerminalConfigurationError&gt;&gt; GetTerminalConfigurationAsResult(GetTerminalConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountReaderApp&gt; LinkAccountReaderApp(LinkAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Link an account with a reader app.

Token scopes needed: `write:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountReaderApps.LinkAccountReaderApp(new LinkAccountReaderAppRequest
    {
        AccountId = "2088de6f-e910-2a3c-901e-ba93a5a96969",
        Body = new LinkAccountReaderApp { ReaderAppId = "some example string" },
    });
    // TODO: Handle 'response' of type AccountReaderApp
}
catch (ApiException<LinkAccountReaderAppError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountReaderApps.LinkAccountReaderAppAsResult(new LinkAccountReaderAppRequest
{
    AccountId = "2088de6f-e910-2a3c-901e-ba93a5a96969",
    Body = new LinkAccountReaderApp { ReaderAppId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AccountReaderApp
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LinkAccountReaderAppRequest](src/TremvikPaymentsApi/Requests/AccountReaderApps/LinkAccountReaderAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountReaderApp](src/TremvikPaymentsApi/Models/AccountReaderApp.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[LinkAccountReaderAppError](src/TremvikPaymentsApi/Errors/LinkAccountReaderAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AccountReaderApp, LinkAccountReaderAppError&gt;&gt; LinkAccountReaderAppAsResult(LinkAccountReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;AccountReaderApp&gt;&gt; ListAccountReaderApps(ListAccountReaderAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all reader apps linked to a specific account.

Token scopes needed: `read:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccountReaderApps.ListAccountReaderApps(new ListAccountReaderAppsRequest
    {
        AccountId = "2088de6f-e910-2a3c-901e-ba93a5a96969",
    });
    // TODO: Handle 'response' of type IReadOnlyList<AccountReaderApp>
}
catch (ApiException<ListAccountReaderAppsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountReaderApps.ListAccountReaderAppsAsResult(new ListAccountReaderAppsRequest
{
    AccountId = "2088de6f-e910-2a3c-901e-ba93a5a96969",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<AccountReaderApp>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountReaderAppsRequest](src/TremvikPaymentsApi/Requests/AccountReaderApps/ListAccountReaderAppsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[AccountReaderApp](src/TremvikPaymentsApi/Models/AccountReaderApp.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListAccountReaderAppsError](src/TremvikPaymentsApi/Errors/ListAccountReaderAppsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;AccountReaderApp&gt;, ListAccountReaderAppsError&gt;&gt; ListAccountReaderAppsAsResult(ListAccountReaderAppsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Accounts

> Source: [Accounts](src/TremvikPaymentsApi/Api/Accounts.cs)

<details>
<summary><code>Task&lt;AccountCountries&gt; AssignAccountCountries(AssignAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assign the countries of operation for an account.

This endpoint will always overwrite the previously assigned values. 

Token scopes needed: `write:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.AssignAccountCountries(new AssignAccountCountriesRequest
    {
        AccountId = "some example string",
        Body = new AccountCountries { Countries = ["some example string"] },
    });
    // TODO: Handle 'response' of type AccountCountries
}
catch (ApiException<AssignAccountCountriesError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.AssignAccountCountriesAsResult(new AssignAccountCountriesRequest
{
    AccountId = "some example string",
    Body = new AccountCountries { Countries = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AccountCountries
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssignAccountCountriesRequest](src/TremvikPaymentsApi/Requests/Accounts/AssignAccountCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCountries](src/TremvikPaymentsApi/Models/AccountCountries.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[AssignAccountCountriesError](src/TremvikPaymentsApi/Errors/AssignAccountCountriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AccountCountries, AssignAccountCountriesError&gt;&gt; AssignAccountCountriesAsResult(AssignAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConnectAccount(ConnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shares access scopes from the account specified to the caller, establishing a connection 
between the two accounts with the specified permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Accounts.ConnectAccount(new ConnectAccountRequest
    {
        AccountId = "some example string",
        Body = new ShareScopes { PrincipalAccountId = "some example string" },
    });
}
catch (ApiException<ConnectAccountError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.ConnectAccountAsResult(new ConnectAccountRequest
{
    AccountId = "some example string",
    Body = new ShareScopes { PrincipalAccountId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConnectAccountRequest](src/TremvikPaymentsApi/Requests/Accounts/ConnectAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ConnectAccountError](src/TremvikPaymentsApi/Errors/ConnectAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ConnectAccountError&gt;&gt; ConnectAccountAsResult(ConnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; CreateAccount(CreateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can create business or individual accounts for your users (i.e., customers, merchants) by passing the required information to Tremvik. Requirements differ per account type and requested features.

The `payments` feature is automatically requested for every account. If you request any feature beyond `payments` (for example, `disburse:ach`, `receive:card`), you'll need to:
  + Send Tremvik the user's platform service agreement agreement acceptance. This can be done at account creation, or by patching the account using the `serviceAgreement` field.
  + Fulfill the verification and vetting requirements for each requested feature. A feature isn't enabled until its requirements pass — check the feature's status to see what's still outstanding.

If you're creating a business account, depending on the business type, you'll also need to:
  + Provide business principals after creating the account.
  + Patch the account to indicate that business principal ownership information is complete.

tremvik.example/guides/accounts/requirements/identity-verification/). Note that the `mode` field (for production or sandbox) is only required when creating a Partner account. All other account requests will ignore the mode field and be set to the calling Partner account's mode.

Token scopes needed: `write:accounts`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.CreateAccount(new CreateAccountRequest
    {
        Body = new CreateAccount { AccountType = CreateAccountType.Individual, Profile = new CreateProfile() },
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<CreateAccountError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.CreateAccountAsResult(new CreateAccountRequest
{
    Body = new CreateAccount { AccountType = CreateAccountType.Individual, Profile = new CreateProfile() },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Account
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccountRequest](src/TremvikPaymentsApi/Requests/Accounts/CreateAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/TremvikPaymentsApi/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateAccountError](src/TremvikPaymentsApi/Errors/CreateAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Account, CreateAccountError&gt;&gt; CreateAccountAsResult(CreateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisconnectAccount(DisconnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This will sever the connection between you and the account specified and it will no longer be listed as 
active in the list of accounts. This also means you'll only have read-only access to the account going 
forward for reporting purposes.

Token scopes needed: `disconnect:profile`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Accounts.DisconnectAccount(new DisconnectAccountRequest { AccountId = "some example string" });
}
catch (ApiException<DisconnectAccountError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.DisconnectAccountAsResult(new DisconnectAccountRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisconnectAccountRequest](src/TremvikPaymentsApi/Requests/Accounts/DisconnectAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisconnectAccountError](src/TremvikPaymentsApi/Errors/DisconnectAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisconnectAccountError&gt;&gt; DisconnectAccountAsResult(DisconnectAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; GetAccount(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details for the account with the specified ID.

Token scopes needed: `read:profile`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetAccount(new GetAccountRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<GetAccountError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.GetAccountAsResult(new GetAccountRequest { AccountId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Account
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountRequest](src/TremvikPaymentsApi/Requests/Accounts/GetAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/TremvikPaymentsApi/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAccountError](src/TremvikPaymentsApi/Errors/GetAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Account, GetAccountError&gt;&gt; GetAccountAsResult(GetAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;AccountCountries&gt; GetAccountCountries(GetAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the specified countries of operation for an account. 

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetAccountCountries(new GetAccountCountriesRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type AccountCountries
}
catch (ApiException<GetAccountCountriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.GetAccountCountriesAsResult(new GetAccountCountriesRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AccountCountries
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountCountriesRequest](src/TremvikPaymentsApi/Requests/Accounts/GetAccountCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccountCountries](src/TremvikPaymentsApi/Models/AccountCountries.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAccountCountriesError](src/TremvikPaymentsApi/Errors/GetAccountCountriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AccountCountries, GetAccountCountriesError&gt;&gt; GetAccountCountriesAsResult(GetAccountCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BinaryContent&gt; GetMerchantProcessingAgreement(GetMerchantProcessingAgreementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a merchant account's processing agreement.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetMerchantProcessingAgreement(new GetMerchantProcessingAgreementRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<GetMerchantProcessingAgreementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.GetMerchantProcessingAgreementAsResult(new GetMerchantProcessingAgreementRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BinaryContent
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMerchantProcessingAgreementRequest](src/TremvikPaymentsApi/Requests/Accounts/GetMerchantProcessingAgreementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetMerchantProcessingAgreementError](src/TremvikPaymentsApi/Errors/GetMerchantProcessingAgreementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BinaryContent, GetMerchantProcessingAgreementError&gt;&gt; GetMerchantProcessingAgreementAsResult(GetMerchantProcessingAgreementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ServiceAgreementToken&gt; GetServiceAgreementToken(GetServiceAgreementTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a non-expiring token that can then be used to accept Tremvik's service agreement. 

This token can only be generated via API. Any Tremvik account requesting the receive, disburse, purse, 
or card program features must accept Tremvik's service agreement, then have the generated service agreement 
token patched to the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.GetServiceAgreementToken(new GetServiceAgreementTokenRequest());
    // TODO: Handle 'response' of type ServiceAgreementToken
}
catch (ApiException<GetServiceAgreementTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.GetServiceAgreementTokenAsResult(new GetServiceAgreementTokenRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ServiceAgreementToken
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceAgreementTokenRequest](src/TremvikPaymentsApi/Requests/Accounts/GetServiceAgreementTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ServiceAgreementToken](src/TremvikPaymentsApi/Models/ServiceAgreementToken.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetServiceAgreementTokenError](src/TremvikPaymentsApi/Errors/GetServiceAgreementTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ServiceAgreementToken, GetServiceAgreementTokenError&gt;&gt; GetServiceAgreementTokenAsResult(GetServiceAgreementTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Account&gt;&gt; ListAccounts(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List or search accounts to which the caller is connected.

All supported query parameters are optional. If none are provided the response will include all connected accounts.
Pagination is supported via the `skip` and `count` query parameters. Searching by name and email will overlap and 
return results based on relevance. Accounts with AccountType `guest` will not be included in the response.

Token scopes needed: `read:accounts`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.ListAccounts(new ListAccountsRequest { Skip = 60L, Count = 20L });
    // TODO: Handle 'response' of type IReadOnlyList<Account>
}
catch (ApiException<ListAccountsError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.ListAccountsAsResult(new ListAccountsRequest { Skip = 60L, Count = 20L });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Account>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountsRequest](src/TremvikPaymentsApi/Requests/Accounts/ListAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Account](src/TremvikPaymentsApi/Models/Account.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListAccountsError](src/TremvikPaymentsApi/Errors/ListAccountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Account&gt;, ListAccountsError&gt;&gt; ListAccountsAsResult(ListAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Account&gt;&gt; ListConnectedAccountsForAccount(ListConnectedAccountsForAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List or search accounts to which the caller is connected.

All supported query parameters are optional. If none are provided the response will include all connected accounts.
Pagination is supported via the `skip` and `count` query parameters. Searching by name and email will overlap and 
return results based on relevance. Accounts with AccountType `guest` will not be included in the response.

Token scopes needed: `read:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.ListConnectedAccountsForAccount(new ListConnectedAccountsForAccountRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Account>
}
catch (ApiException<ListConnectedAccountsForAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.ListConnectedAccountsForAccountAsResult(new ListConnectedAccountsForAccountRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Account>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectedAccountsForAccountRequest](src/TremvikPaymentsApi/Requests/Accounts/ListConnectedAccountsForAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Account](src/TremvikPaymentsApi/Models/Account.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListConnectedAccountsForAccountError](src/TremvikPaymentsApi/Errors/ListConnectedAccountsForAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Account&gt;, ListConnectedAccountsForAccountError&gt;&gt; ListConnectedAccountsForAccountAsResult(ListConnectedAccountsForAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Account&gt; UpdateAccount(UpdateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When **can** profile data be updated:
  + For unverified accounts, all profile data can be edited.
  + During the verification process, missing or incomplete profile data can be edited.
  + Verified accounts can only add missing profile data.

  When **can't** profile data be updated:
  + Verified accounts cannot change any existing profile data.

If you need to update information in a locked state, please contact Tremvik support.

Token scopes needed: `write:profile`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Accounts.UpdateAccount(new UpdateAccountRequest
    {
        AccountId = "some example string",
        Body = new PatchAccount(),
    });
    // TODO: Handle 'response' of type Account
}
catch (ApiException<UpdateAccountError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Accounts.UpdateAccountAsResult(new UpdateAccountRequest
{
    AccountId = "some example string",
    Body = new PatchAccount(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Account
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAccountRequest](src/TremvikPaymentsApi/Requests/Accounts/UpdateAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Account](src/TremvikPaymentsApi/Models/Account.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateAccountError](src/TremvikPaymentsApi/Errors/UpdateAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Account, UpdateAccountError&gt;&gt; UpdateAccountAsResult(UpdateAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Adjustments

> Source: [Adjustments](src/TremvikPaymentsApi/Api/Adjustments.cs)

<details>
<summary><code>Task&lt;Adjustment&gt; GetAdjustment(GetAdjustmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a specific adjustment associated with a Tremvik account.

Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Adjustments.GetAdjustment(new GetAdjustmentRequest
    {
        AdjustmentId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Adjustment
}
catch (ApiException<GetAdjustmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Adjustments.GetAdjustmentAsResult(new GetAdjustmentRequest
{
    AdjustmentId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Adjustment
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdjustmentRequest](src/TremvikPaymentsApi/Requests/Adjustments/GetAdjustmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Adjustment](src/TremvikPaymentsApi/Models/Adjustment.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAdjustmentError](src/TremvikPaymentsApi/Errors/GetAdjustmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Adjustment, GetAdjustmentError&gt;&gt; GetAdjustmentAsResult(GetAdjustmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Adjustment&gt;&gt; ListAdjustments(ListAdjustmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List adjustments associated with a Tremvik account.

Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Adjustments.ListAdjustments(new ListAdjustmentsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Adjustment>
}
catch (ApiException<ListAdjustmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Adjustments.ListAdjustmentsAsResult(new ListAdjustmentsRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Adjustment>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAdjustmentsRequest](src/TremvikPaymentsApi/Requests/Adjustments/ListAdjustmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Adjustment](src/TremvikPaymentsApi/Models/Adjustment.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListAdjustmentsError](src/TremvikPaymentsApi/Errors/ListAdjustmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Adjustment&gt;, ListAdjustmentsError&gt;&gt; ListAdjustmentsAsResult(ListAdjustmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ApplePay

> Source: [ApplePay](src/TremvikPaymentsApi/Api/ApplePay.cs)

<details>
<summary><code>Task&lt;string&gt; CreateApplePaySession(CreateApplePaySessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a session with Apple Pay to facilitate a payment. 

 
A successful response from this endpoint should be passed through to Apple Pay unchanged. 

Token scopes needed: `write:apple-pay`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApplePay.CreateApplePaySession(new CreateApplePaySessionRequest
    {
        AccountId = "some example string",
        Body = new CreateApplePaySession { Domain = "some example string", DisplayName = "some example string" },
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CreateApplePaySessionError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApplePay.CreateApplePaySessionAsResult(new CreateApplePaySessionRequest
{
    AccountId = "some example string",
    Body = new CreateApplePaySession { Domain = "some example string", DisplayName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplePaySessionRequest](src/TremvikPaymentsApi/Requests/ApplePay/CreateApplePaySessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateApplePaySessionError](src/TremvikPaymentsApi/Errors/CreateApplePaySessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, CreateApplePaySessionError&gt;&gt; CreateApplePaySessionAsResult(CreateApplePaySessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApplePayMerchantDomains&gt; GetApplePayMerchantDomains(GetApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get domains registered with Apple Pay. 

 

Token scopes needed: `read:apple-pay`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApplePay.GetApplePayMerchantDomains(new GetApplePayMerchantDomainsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type ApplePayMerchantDomains
}
catch (ApiException<GetApplePayMerchantDomainsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApplePay.GetApplePayMerchantDomainsAsResult(new GetApplePayMerchantDomainsRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApplePayMerchantDomains
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplePayMerchantDomainsRequest](src/TremvikPaymentsApi/Requests/ApplePay/GetApplePayMerchantDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApplePayMerchantDomains](src/TremvikPaymentsApi/Models/ApplePayMerchantDomains.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetApplePayMerchantDomainsError](src/TremvikPaymentsApi/Errors/GetApplePayMerchantDomainsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApplePayMerchantDomains, GetApplePayMerchantDomainsError&gt;&gt; GetApplePayMerchantDomainsAsResult(GetApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;LinkedApplePayPaymentMethod&gt;&gt; LinkApplePayToken(LinkApplePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Connect an Apple Pay token to the specified account.


The `token` data is defined by Apple Pay and should be passed through from Apple Pay's response unmodified.

Token scopes needed: `write:cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApplePay.LinkApplePayToken(new LinkApplePayTokenRequest
    {
        AccountId = "some example string",
        Body = new LinkApplePay
        {
            Token = new LinkApplePayToken
            {
                PaymentData = new LinkApplePaymentData
                {
                    Version = "some example string",
                    Data = "some example string",
                    Signature = "some example string",
                    Header = new ApplePayHeader
                    {
                        PublicKeyHash = "some example string",
                        TransactionId = "some example string",
                    },
                },
                PaymentMethod = new LinkApplePaymentMethod
                {
                    DisplayName = "some example string",
                    Network = "some example string",
                    Type = "some example string",
                },
                TransactionIdentifier = "some example string",
            },
        },
    });
    // TODO: Handle 'response' of type IReadOnlyList<LinkedApplePayPaymentMethod>
}
catch (ApiException<LinkApplePayTokenError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApplePay.LinkApplePayTokenAsResult(new LinkApplePayTokenRequest
{
    AccountId = "some example string",
    Body = new LinkApplePay
    {
        Token = new LinkApplePayToken
        {
            PaymentData = new LinkApplePaymentData
            {
                Version = "some example string",
                Data = "some example string",
                Signature = "some example string",
                Header = new ApplePayHeader
                {
                    PublicKeyHash = "some example string",
                    TransactionId = "some example string",
                },
            },
            PaymentMethod = new LinkApplePaymentMethod
            {
                DisplayName = "some example string",
                Network = "some example string",
                Type = "some example string",
            },
            TransactionIdentifier = "some example string",
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<LinkedApplePayPaymentMethod>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LinkApplePayTokenRequest](src/TremvikPaymentsApi/Requests/ApplePay/LinkApplePayTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[LinkedApplePayPaymentMethod](src/TremvikPaymentsApi/Models/LinkedApplePayPaymentMethod.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[LinkApplePayTokenError](src/TremvikPaymentsApi/Errors/LinkApplePayTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;LinkedApplePayPaymentMethod&gt;, LinkApplePayTokenError&gt;&gt; LinkApplePayTokenAsResult(LinkApplePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApplePayMerchantDomains&gt; RegisterApplePayMerchantDomains(RegisterApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add domains to be registered with Apple Pay.

Any domains that will be used to accept payments must first be verified 
with Apple.

Token scopes needed: `write:apple-pay`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApplePay.RegisterApplePayMerchantDomains(new RegisterApplePayMerchantDomainsRequest
    {
        AccountId = "some example string",
        Body = new RegisterApplePayMerchantDomains(),
    });
    // TODO: Handle 'response' of type ApplePayMerchantDomains
}
catch (ApiException<RegisterApplePayMerchantDomainsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApplePay.RegisterApplePayMerchantDomainsAsResult(new RegisterApplePayMerchantDomainsRequest
{
    AccountId = "some example string",
    Body = new RegisterApplePayMerchantDomains(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApplePayMerchantDomains
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterApplePayMerchantDomainsRequest](src/TremvikPaymentsApi/Requests/ApplePay/RegisterApplePayMerchantDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApplePayMerchantDomains](src/TremvikPaymentsApi/Models/ApplePayMerchantDomains.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[RegisterApplePayMerchantDomainsError](src/TremvikPaymentsApi/Errors/RegisterApplePayMerchantDomainsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApplePayMerchantDomains, RegisterApplePayMerchantDomainsError&gt;&gt; RegisterApplePayMerchantDomainsAsResult(RegisterApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplePayMerchantDomains(UpdateApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add or remove domains to be registered with Apple Pay.

Any domains that will be used to accept payments must first be verified
with Apple.

Token scopes needed: `write:apple-pay`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApplePay.UpdateApplePayMerchantDomains(new UpdateApplePayMerchantDomainsRequest
    {
        AccountId = "some example string",
        Body = new UpdateApplePayMerchantDomains(),
    });
}
catch (ApiException<UpdateApplePayMerchantDomainsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApplePay.UpdateApplePayMerchantDomainsAsResult(new UpdateApplePayMerchantDomainsRequest
{
    AccountId = "some example string",
    Body = new UpdateApplePayMerchantDomains(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplePayMerchantDomainsRequest](src/TremvikPaymentsApi/Requests/ApplePay/UpdateApplePayMerchantDomainsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateApplePayMerchantDomainsError](src/TremvikPaymentsApi/Errors/UpdateApplePayMerchantDomainsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApplePayMerchantDomainsError&gt;&gt; UpdateApplePayMerchantDomainsAsResult(UpdateApplePayMerchantDomainsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AugmentedAddress

> Source: [AugmentedAddress](src/TremvikPaymentsApi/Api/AugmentedAddress.cs)

<details>
<summary><code>Task&lt;AugmentedAddressResponse&gt; GetAugmentationAddress(GetAugmentationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch augmented address suggestions. Requires a partial address. 
  
Token scopes needed: `read:profile-augmentation`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AugmentedAddress.GetAugmentationAddress(new GetAugmentationAddressRequest
    {
        Search = "some example string",
    });
    // TODO: Handle 'response' of type AugmentedAddressResponse
}
catch (ApiException<GetAugmentationAddressError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AugmentedAddress.GetAugmentationAddressAsResult(new GetAugmentationAddressRequest
{
    Search = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AugmentedAddressResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAugmentationAddressRequest](src/TremvikPaymentsApi/Requests/AugmentedAddress/GetAugmentationAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AugmentedAddressResponse](src/TremvikPaymentsApi/Models/AugmentedAddressResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAugmentationAddressError](src/TremvikPaymentsApi/Errors/GetAugmentationAddressError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AugmentedAddressResponse, GetAugmentationAddressError&gt;&gt; GetAugmentationAddressAsResult(GetAugmentationAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AugmentedProfile

> Source: [AugmentedProfile](src/TremvikPaymentsApi/Api/AugmentedProfile.cs)

<details>
<summary><code>Task&lt;AugmentedBusinessResponse&gt; GetAugmentationProfile(GetAugmentationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch augmented profile data. Requires a valid email address. This service uses an external data partner. 

Token scopes needed: `read:profile-augmentation`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AugmentedProfile.GetAugmentationProfile(new GetAugmentationProfileRequest
    {
        Email = "some example string",
    });
    // TODO: Handle 'response' of type AugmentedBusinessResponse
}
catch (ApiException<GetAugmentationProfileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AugmentedProfile.GetAugmentationProfileAsResult(new GetAugmentationProfileRequest
{
    Email = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AugmentedBusinessResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAugmentationProfileRequest](src/TremvikPaymentsApi/Requests/AugmentedProfile/GetAugmentationProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AugmentedBusinessResponse](src/TremvikPaymentsApi/Models/AugmentedBusinessResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAugmentationProfileError](src/TremvikPaymentsApi/Errors/GetAugmentationProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AugmentedBusinessResponse, GetAugmentationProfileError&gt;&gt; GetAugmentationProfileAsResult(GetAugmentationProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AuthenticationApi

> Source: [AuthenticationApi](src/TremvikPaymentsApi/Api/AuthenticationApi.cs)

<details>
<summary><code>Task&lt;AuthToken&gt; CreateAccessToken(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create or refresh an access token.

Uses the client credentials grant: send your client id, client secret and the scopes you need; the token carries those scopes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AuthenticationApi.CreateAccessToken(new CreateAccessTokenRequest
    {
        GrantType = GrantType.ClientCredentials,
        ClientId = "5maple_Birch2",
        ClientSecret = "delta-hg7dune22jc3g_Ember0_1Onyx_4-",
        Scope = "/quartz.basalt /quartz.delta",
        RefreshToken = "glacier0onyx6Ember0dune6Onyx0a...",
    });
    // TODO: Handle 'response' of type AuthToken
}
catch (ApiException<CreateAccessTokenError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AuthenticationApi.CreateAccessTokenAsResult(new CreateAccessTokenRequest
{
    GrantType = GrantType.ClientCredentials,
    ClientId = "5maple_Birch2",
    ClientSecret = "delta-hg7dune22jc3g_Ember0_1Onyx_4-",
    Scope = "/quartz.basalt /quartz.delta",
    RefreshToken = "glacier0onyx6Ember0dune6Onyx0a...",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AuthToken
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessTokenRequest](src/TremvikPaymentsApi/Requests/AuthenticationApi/CreateAccessTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AuthToken](src/TremvikPaymentsApi/Models/AuthToken.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateAccessTokenError](src/TremvikPaymentsApi/Errors/CreateAccessTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AuthToken, CreateAccessTokenError&gt;&gt; CreateAccessTokenAsResult(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RevokeAccessToken(RevokeAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revoke an auth token.

Allows clients to notify the authorization server that a previously obtained refresh or access token is no longer needed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AuthenticationApi.RevokeAccessToken(new RevokeAccessTokenRequest
    {
        Token = "some example string",
        ClientId = "5maple_Birch2",
        ClientSecret = "delta-hg7dune22jc3g_Ember0_1Onyx_4-",
    });
}
catch (ApiException<RevokeAccessTokenError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AuthenticationApi.RevokeAccessTokenAsResult(new RevokeAccessTokenRequest
{
    Token = "some example string",
    ClientId = "5maple_Birch2",
    ClientSecret = "delta-hg7dune22jc3g_Ember0_1Onyx_4-",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeAccessTokenRequest](src/TremvikPaymentsApi/Requests/AuthenticationApi/RevokeAccessTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[RevokeAccessTokenError](src/TremvikPaymentsApi/Errors/RevokeAccessTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RevokeAccessTokenError&gt;&gt; RevokeAccessTokenAsResult(RevokeAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Avatars

> Source: [Avatars](src/TremvikPaymentsApi/Api/Avatars.cs)

<details>
<summary><code>Task DeleteAvatar(DeleteAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a user-uploaded avatar for an account.

After deletion, the avatar endpoint will fall back to the augmented avatar
or an account-type-aware fallback icon.

This endpoint only accepts accountId values for the uniqueId parameter.

Token scopes needed: `write:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Avatars.DeleteAvatar(new DeleteAvatarRequest { UniqueId = "some example string" });
}
catch (ApiException<DeleteAvatarError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Avatars.DeleteAvatarAsResult(new DeleteAvatarRequest { UniqueId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAvatarRequest](src/TremvikPaymentsApi/Requests/Avatars/DeleteAvatarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DeleteAvatarError](src/TremvikPaymentsApi/Errors/DeleteAvatarError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAvatarError&gt;&gt; DeleteAvatarAsResult(DeleteAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BinaryContent&gt; GetAvatar(GetAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get avatar image for an account using a unique ID.    

Token scopes needed: `read:profile-augmentation`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Avatars.GetAvatar(new GetAvatarRequest { UniqueId = "some example string" });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<GetAvatarError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Avatars.GetAvatarAsResult(new GetAvatarRequest { UniqueId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BinaryContent
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAvatarRequest](src/TremvikPaymentsApi/Requests/Avatars/GetAvatarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetAvatarError](src/TremvikPaymentsApi/Errors/GetAvatarError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BinaryContent, GetAvatarError&gt;&gt; GetAvatarAsResult(GetAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UploadAvatar(UploadAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Upload a user avatar image for an account.

The image will be normalized to 512x512 PNG format and stored separately from
automatically discovered logos. User-uploaded avatars take precedence over augmented avatars at read time.

This endpoint only accepts accountId values for the uniqueId parameter.

Token scopes needed: `write:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Avatars.UploadAvatar(new UploadAvatarRequest
    {
        UniqueId = "some example string",
        File = Array.Empty<byte>(),
    });
}
catch (ApiException<UploadAvatarError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Avatars.UploadAvatarAsResult(new UploadAvatarRequest
{
    UniqueId = "some example string",
    File = Array.Empty<byte>(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadAvatarRequest](src/TremvikPaymentsApi/Requests/Avatars/UploadAvatarRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UploadAvatarError](src/TremvikPaymentsApi/Errors/UploadAvatarError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UploadAvatarError&gt;&gt; UploadAvatarAsResult(UploadAvatarRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BankAccounts

> Source: [BankAccounts](src/TremvikPaymentsApi/Api/BankAccounts.cs)

<details>
<summary><code>Task&lt;BankAccountVerification&gt; CompleteBankAccountVerification(CompleteBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Finalize the instant trial-deposit verification by submitting the verification code displayed in the user's bank account. 

Upon successful verification, the bank account status will be updated to `verified` and eligible for ACH debit transactions.

The following formats are accepted:
- `MV0000`
- `mv0000`
- `0000`

Token scopes needed: `write:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.CompleteBankAccountVerification(new CompleteBankAccountVerificationRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
        Body = new CompleteBankAccountVerification { Code = "some example string" },
    });
    // TODO: Handle 'response' of type BankAccountVerification
}
catch (ApiException<CompleteBankAccountVerificationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.CompleteBankAccountVerificationAsResult(
    new CompleteBankAccountVerificationRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
        Body = new CompleteBankAccountVerification { Code = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccountVerification
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteBankAccountVerificationRequest](src/TremvikPaymentsApi/Requests/BankAccounts/CompleteBankAccountVerificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccountVerification](src/TremvikPaymentsApi/Models/BankAccountVerification.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CompleteBankAccountVerificationError](src/TremvikPaymentsApi/Errors/CompleteBankAccountVerificationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccountVerification, CompleteBankAccountVerificationError&gt;&gt; CompleteBankAccountVerificationAsResult(CompleteBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CompletedTrialDeposits&gt; CompleteTrialDeposits(CompleteTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Complete the trial-deposit validation process by passing the amounts of the two payments within three tries.

Token scopes needed: `write:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.CompleteTrialDeposits(new CompleteTrialDepositsRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
        Body = new CompleteTrialDeposits { Amounts = [1] },
    });
    // TODO: Handle 'response' of type CompletedTrialDeposits
}
catch (ApiException<CompleteTrialDepositsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.CompleteTrialDepositsAsResult(new CompleteTrialDepositsRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
    Body = new CompleteTrialDeposits { Amounts = [1] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CompletedTrialDeposits
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteTrialDepositsRequest](src/TremvikPaymentsApi/Requests/BankAccounts/CompleteTrialDepositsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CompletedTrialDeposits](src/TremvikPaymentsApi/Models/CompletedTrialDeposits.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CompleteTrialDepositsError](src/TremvikPaymentsApi/Errors/CompleteTrialDepositsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CompletedTrialDeposits, CompleteTrialDepositsError&gt;&gt; CompleteTrialDepositsAsResult(CompleteTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BankAccountAttestation&gt; CreateBankAccountAttestation(CreateBankAccountAttestationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submit a new authorization attestation for a bank account in an `errored` status due to an R29 ACH return (`Corporate Customer Advises Not Authorized`).

  After obtaining new authorization from the receiver, submit an attestation with the date the authorization was obtained and a brief description of how the authorization was obtained. If the attestation is accepted, the bank account transitions from `errored` to `verified`.

  Constraints

  - The bank account's current errored status must be the result of an R29 return.
  - `attestedAt` must be on or after the date of the bank account's most recent R29 return and cannot be a future date.
  - Only one attestation may be submitted for a bank account. Use the Get attestation eligibility endpoint to confirm eligibility before submitting an attestation.

  This endpoint is available only to allowlisted partners. Contact Tremvik Support for more information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.CreateBankAccountAttestation(new CreateBankAccountAttestationRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
        Body = new CreateBankAccountAttestation
        {
            AttestedAt = DateTimeOffset.Parse("2024-01-15T00:00:00Z"),
            Description = "some example string",
        },
    });
    // TODO: Handle 'response' of type BankAccountAttestation
}
catch (ApiException<CreateBankAccountAttestationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.CreateBankAccountAttestationAsResult(new CreateBankAccountAttestationRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
    Body = new CreateBankAccountAttestation
    {
        AttestedAt = DateTimeOffset.Parse("2024-01-15T00:00:00Z"),
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccountAttestation
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBankAccountAttestationRequest](src/TremvikPaymentsApi/Requests/BankAccounts/CreateBankAccountAttestationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccountAttestation](src/TremvikPaymentsApi/Models/BankAccountAttestation.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateBankAccountAttestationError](src/TremvikPaymentsApi/Errors/CreateBankAccountAttestationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccountAttestation, CreateBankAccountAttestationError&gt;&gt; CreateBankAccountAttestationAsResult(CreateBankAccountAttestationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableBankAccount(DisableBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discontinue using a specified bank account linked to a Tremvik account. 

Token scopes needed: `write:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BankAccounts.DisableBankAccount(new DisableBankAccountRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DisableBankAccountError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.DisableBankAccountAsResult(new DisableBankAccountRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableBankAccountRequest](src/TremvikPaymentsApi/Requests/BankAccounts/DisableBankAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisableBankAccountError](src/TremvikPaymentsApi/Errors/DisableBankAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableBankAccountError&gt;&gt; DisableBankAccountAsResult(DisableBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BankAccount&gt; GetBankAccount(GetBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve bank account details (i.e. routing number or account type) associated with a specific Tremvik account. 

 

Token scopes needed: `read:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.GetBankAccount(new GetBankAccountRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type BankAccount
}
catch (ApiException<GetBankAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.GetBankAccountAsResult(new GetBankAccountRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBankAccountRequest](src/TremvikPaymentsApi/Requests/BankAccounts/GetBankAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccount](src/TremvikPaymentsApi/Models/BankAccount.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetBankAccountError](src/TremvikPaymentsApi/Errors/GetBankAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccount, GetBankAccountError&gt;&gt; GetBankAccountAsResult(GetBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BankAccountAttestationEligibility&gt; GetBankAccountAttestationEligibility(GetBankAccountAttestationEligibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check whether a bank account is currently eligible for a new authorization attestation without submitting one.

- `enabled` indicates whether the calling account has access to the attestations feature. If `enabled` is `false`, `eligible` is always `false`.
- When `enabled` is `true`, `eligible` indicates whether the bank account currently meets the eligibility requirements for a new attestation: the bank account must be `errored` due to an R29 return, with no prior attestations.

This endpoint always returns `200`, including when the bank account is not eligible. Check the `eligible` field to determine eligibility.

Token scopes needed: `read:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.GetBankAccountAttestationEligibility(
        new GetBankAccountAttestationEligibilityRequest
        {
            BankAccountId = "some example string",
            AccountId = "some example string",
        });
    // TODO: Handle 'response' of type BankAccountAttestationEligibility
}
catch (ApiException<GetBankAccountAttestationEligibilityError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.GetBankAccountAttestationEligibilityAsResult(
    new GetBankAccountAttestationEligibilityRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccountAttestationEligibility
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBankAccountAttestationEligibilityRequest](src/TremvikPaymentsApi/Requests/BankAccounts/GetBankAccountAttestationEligibilityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccountAttestationEligibility](src/TremvikPaymentsApi/Models/BankAccountAttestationEligibility.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetBankAccountAttestationEligibilityError](src/TremvikPaymentsApi/Errors/GetBankAccountAttestationEligibilityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccountAttestationEligibility, GetBankAccountAttestationEligibilityError&gt;&gt; GetBankAccountAttestationEligibilityAsResult(GetBankAccountAttestationEligibilityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BankAccountVerification&gt; GetBankAccountVerification(GetBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the current status and details of an instant verification, including whether the verification method was instant (Realtime or FedNow) or same-day
ACH. This helps track the verification process in real-time and provides details in case of exceptions.

The status will indicate the following:

- `new`: Verification initiated, credit pending to the payment network
- `sent-credit`: Credit sent, available for verification
- `failed`: Verification failed, description provided, user needs to add a new bank account
- `expired`: Verification expired after 14 days, initiate another verification
- `max-attempts-exceeded`: Five incorrect code attempts exhausted, initiate another verification

Token scopes needed: `read:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.GetBankAccountVerification(new GetBankAccountVerificationRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type BankAccountVerification
}
catch (ApiException<GetBankAccountVerificationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.GetBankAccountVerificationAsResult(new GetBankAccountVerificationRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccountVerification
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBankAccountVerificationRequest](src/TremvikPaymentsApi/Requests/BankAccounts/GetBankAccountVerificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccountVerification](src/TremvikPaymentsApi/Models/BankAccountVerification.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetBankAccountVerificationError](src/TremvikPaymentsApi/Errors/GetBankAccountVerificationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccountVerification, GetBankAccountVerificationError&gt;&gt; GetBankAccountVerificationAsResult(GetBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BankAccountVerificationCreated&gt; InitiateBankAccountVerification(InitiateBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Instant trial-deposit verification offers a quick and efficient way to verify bank account ownership. 

Send a $0.01 credit with a unique verification code via Realtime, FedNow, or same-day ACH, depending on the receiving bank's features. This
feature provides a faster alternative to traditional methods, allowing verification in a single session.

It is recommended to use the `X-Response-Mode: network-response` header to synchronously receive the outcome of the instant credit in the
  response payload.

Possible verification methods:
  - `instant`: Real-time verification credit sent via Realtime or FedNow
  - `ach`: Verification credit sent via same-day ACH

Possible statuses:
  - `new`: Verification initiated, credit pending
  - `sent-credit`: Credit sent, available for verification in the external bank account
  - `failed`: Verification failed due to credit rejection/return, details in `exceptionDetails`

Token scopes needed: `write:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.InitiateBankAccountVerification(new InitiateBankAccountVerificationRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type BankAccountVerificationCreated
}
catch (ApiException<InitiateBankAccountVerificationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.InitiateBankAccountVerificationAsResult(
    new InitiateBankAccountVerificationRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccountVerificationCreated
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateBankAccountVerificationRequest](src/TremvikPaymentsApi/Requests/BankAccounts/InitiateBankAccountVerificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccountVerificationCreated](src/TremvikPaymentsApi/Models/BankAccountVerificationCreated.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[InitiateBankAccountVerificationError](src/TremvikPaymentsApi/Errors/InitiateBankAccountVerificationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccountVerificationCreated, InitiateBankAccountVerificationError&gt;&gt; InitiateBankAccountVerificationAsResult(InitiateBankAccountVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task InitiateTrialDeposits(InitiateTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Trial-deposits help confirm bank account ownership, helping reduce fraud and the risk of unauthorized activity. 
Use this method to initiate the trial-deposit verification, sending two small credit payments to the bank account 
you want to confirm.

If you request trial-deposits before 4:15PM ET, they will appear that same day. If you request trial-deposits any 
time after 4:15PM ET, they will appear the next banking day. When the two credits are initiated, Tremvik simultaneously
initiates a debit to recoup the trial-deposits. 

Trial-deposits initiated for a `sandbox` bank account will always be `$0.00` / `$0.00` and instantly verifiable once initiated.

You can simulate trial-deposit verification in test mode. 

Token scopes needed: `write:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BankAccounts.InitiateTrialDeposits(new InitiateTrialDepositsRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<InitiateTrialDepositsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.InitiateTrialDepositsAsResult(new InitiateTrialDepositsRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateTrialDepositsRequest](src/TremvikPaymentsApi/Requests/BankAccounts/InitiateTrialDepositsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[InitiateTrialDepositsError](src/TremvikPaymentsApi/Errors/InitiateTrialDepositsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, InitiateTrialDepositsError&gt;&gt; InitiateTrialDepositsAsResult(InitiateTrialDepositsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BankAccount&gt; LinkBankAccount(LinkBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Link a bank account to an existing Tremvik account. 

It is strongly recommended that callers include the `X-Response-Mode` header, set to `payment-method`, if the newly linked
bank account is intended to be used right away. If this header is not included, the caller will need to poll the List Payment
Methods
endpoint to wait for the new payment methods to be available for use.

Token scopes needed: `write:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.LinkBankAccount(new LinkBankAccountRequest
    {
        AccountId = "some example string",
        Body = new BankAccountPayload
        {
            Account = new BankAccountIntegration
            {
                HolderName = "some example string",
                HolderType = BankAccountHolderType.Individual,
                AccountNumber = "some example string",
                BankAccountType = BankAccountType.Checking,
                RoutingNumber = "some example string",
            },
        },
    });
    // TODO: Handle 'response' of type BankAccount
}
catch (ApiException<LinkBankAccountError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.LinkBankAccountAsResult(new LinkBankAccountRequest
{
    AccountId = "some example string",
    Body = new BankAccountPayload
    {
        Account = new BankAccountIntegration
        {
            HolderName = "some example string",
            HolderType = BankAccountHolderType.Individual,
            AccountNumber = "some example string",
            BankAccountType = BankAccountType.Checking,
            RoutingNumber = "some example string",
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BankAccount
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LinkBankAccountRequest](src/TremvikPaymentsApi/Requests/BankAccounts/LinkBankAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BankAccount](src/TremvikPaymentsApi/Models/BankAccount.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[LinkBankAccountError](src/TremvikPaymentsApi/Errors/LinkBankAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BankAccount, LinkBankAccountError&gt;&gt; LinkBankAccountAsResult(LinkBankAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;BankAccountAttestationSummary&gt;&gt; ListBankAccountAttestations(ListBankAccountAttestationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the attestations submitted for a bank account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.ListBankAccountAttestations(new ListBankAccountAttestationsRequest
    {
        BankAccountId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<BankAccountAttestationSummary>
}
catch (ApiException<ListBankAccountAttestationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.ListBankAccountAttestationsAsResult(new ListBankAccountAttestationsRequest
{
    BankAccountId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<BankAccountAttestationSummary>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBankAccountAttestationsRequest](src/TremvikPaymentsApi/Requests/BankAccounts/ListBankAccountAttestationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[BankAccountAttestationSummary](src/TremvikPaymentsApi/Models/BankAccountAttestationSummary.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListBankAccountAttestationsError](src/TremvikPaymentsApi/Errors/ListBankAccountAttestationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;BankAccountAttestationSummary&gt;, ListBankAccountAttestationsError&gt;&gt; ListBankAccountAttestationsAsResult(ListBankAccountAttestationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;BankAccount&gt;&gt; ListBankAccounts(ListBankAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the bank accounts associated with a particular Tremvik account. 

 

Token scopes needed: `read:bank-accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.BankAccounts.ListBankAccounts(new ListBankAccountsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<BankAccount>
}
catch (ApiException<ListBankAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.BankAccounts.ListBankAccountsAsResult(new ListBankAccountsRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<BankAccount>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBankAccountsRequest](src/TremvikPaymentsApi/Requests/BankAccounts/ListBankAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[BankAccount](src/TremvikPaymentsApi/Models/BankAccount.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListBankAccountsError](src/TremvikPaymentsApi/Errors/ListBankAccountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;BankAccount&gt;, ListBankAccountsError&gt;&gt; ListBankAccountsAsResult(ListBankAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Branding

> Source: [Branding](src/TremvikPaymentsApi/Api/Branding.cs)

<details>
<summary><code>Task&lt;BrandProperties&gt; CreateBrand(CreateBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create brand properties for the specified account.

Token scopes needed: `write:branding`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branding.CreateBrand(new CreateBrandRequest
    {
        AccountId = "some example string",
        Body = new BrandProperties
        {
            Colors = new BrandColors
            {
                Dark = new BrandColor { Accent = "some example string" },
                Light = new BrandColor { Accent = "some example string" },
            },
        },
    });
    // TODO: Handle 'response' of type BrandProperties
}
catch (ApiException<CreateBrandError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branding.CreateBrandAsResult(new CreateBrandRequest
{
    AccountId = "some example string",
    Body = new BrandProperties
    {
        Colors = new BrandColors
        {
            Dark = new BrandColor { Accent = "some example string" },
            Light = new BrandColor { Accent = "some example string" },
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BrandProperties
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBrandRequest](src/TremvikPaymentsApi/Requests/Branding/CreateBrandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BrandProperties](src/TremvikPaymentsApi/Models/BrandProperties.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateBrandError](src/TremvikPaymentsApi/Errors/CreateBrandError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BrandProperties, CreateBrandError&gt;&gt; CreateBrandAsResult(CreateBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BrandProperties&gt; GetBrand(GetBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get brand properties for the specified account.

Token scopes needed: `read:branding`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branding.GetBrand(new GetBrandRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type BrandProperties
}
catch (ApiException<GetBrandError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branding.GetBrandAsResult(new GetBrandRequest { AccountId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BrandProperties
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBrandRequest](src/TremvikPaymentsApi/Requests/Branding/GetBrandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BrandProperties](src/TremvikPaymentsApi/Models/BrandProperties.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetBrandError](src/TremvikPaymentsApi/Errors/GetBrandError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BrandProperties, GetBrandError&gt;&gt; GetBrandAsResult(GetBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BrandProperties&gt; UpsertBrand(UpsertBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create or replace brand properties for the specified account.

Token scopes needed: `write:branding`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Branding.UpsertBrand(new UpsertBrandRequest
    {
        AccountId = "some example string",
        Body = new BrandProperties
        {
            Colors = new BrandColors
            {
                Dark = new BrandColor { Accent = "some example string" },
                Light = new BrandColor { Accent = "some example string" },
            },
        },
    });
    // TODO: Handle 'response' of type BrandProperties
}
catch (ApiException<UpsertBrandError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Branding.UpsertBrandAsResult(new UpsertBrandRequest
{
    AccountId = "some example string",
    Body = new BrandProperties
    {
        Colors = new BrandColors
        {
            Dark = new BrandColor { Accent = "some example string" },
            Light = new BrandColor { Accent = "some example string" },
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BrandProperties
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpsertBrandRequest](src/TremvikPaymentsApi/Requests/Branding/UpsertBrandRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BrandProperties](src/TremvikPaymentsApi/Models/BrandProperties.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpsertBrandError](src/TremvikPaymentsApi/Errors/UpsertBrandError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BrandProperties, UpsertBrandError&gt;&gt; UpsertBrandAsResult(UpsertBrandRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CardProgramApi

> Source: [CardProgramApi](src/TremvikPaymentsApi/Api/CardProgramApi.cs)

<details>
<summary><code>Task&lt;SpendCardAuthorization&gt; CreateAuthorizationSimulation(CreateAuthorizationSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a simulated authorization for an spend card in test mode. 

Token scopes needed: `write:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.CreateAuthorizationSimulation(new CreateAuthorizationSimulationRequest
    {
        AccountId = "some example string",
        Body = new CreateAuthorizationSimulation
        {
            SpendCardId = "some example string",
            Amount = "some example string",
        },
    });
    // TODO: Handle 'response' of type SpendCardAuthorization
}
catch (ApiException<CreateAuthorizationSimulationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.CreateAuthorizationSimulationAsResult(new CreateAuthorizationSimulationRequest
{
    AccountId = "some example string",
    Body = new CreateAuthorizationSimulation { SpendCardId = "some example string", Amount = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCardAuthorization
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAuthorizationSimulationRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/CreateAuthorizationSimulationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCardAuthorization](src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateAuthorizationSimulationError](src/TremvikPaymentsApi/Errors/CreateAuthorizationSimulationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCardAuthorization, CreateAuthorizationSimulationError&gt;&gt; CreateAuthorizationSimulationAsResult(CreateAuthorizationSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCardAuthorization&gt; CreateClearingSimulation(CreateClearingSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a simulated clearing for an authorization on an spend card in test mode. 

Token scopes needed: `write:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.CreateClearingSimulation(new CreateClearingSimulationRequest
    {
        AccountId = "some example string",
        AuthorizationId = "some example string",
        Body = new CreateClearingSimulation(),
    });
    // TODO: Handle 'response' of type SpendCardAuthorization
}
catch (ApiException<CreateClearingSimulationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.CreateClearingSimulationAsResult(new CreateClearingSimulationRequest
{
    AccountId = "some example string",
    AuthorizationId = "some example string",
    Body = new CreateClearingSimulation(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCardAuthorization
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClearingSimulationRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/CreateClearingSimulationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCardAuthorization](src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateClearingSimulationError](src/TremvikPaymentsApi/Errors/CreateClearingSimulationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCardAuthorization, CreateClearingSimulationError&gt;&gt; CreateClearingSimulationAsResult(CreateClearingSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCardAuthorization&gt; CreateReversalSimulation(CreateReversalSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a simulated reversal for an authorization on an spend card in test mode. 

Token scopes needed: `write:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.CreateReversalSimulation(new CreateReversalSimulationRequest
    {
        AccountId = "some example string",
        AuthorizationId = "some example string",
    });
    // TODO: Handle 'response' of type SpendCardAuthorization
}
catch (ApiException<CreateReversalSimulationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.CreateReversalSimulationAsResult(new CreateReversalSimulationRequest
{
    AccountId = "some example string",
    AuthorizationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCardAuthorization
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReversalSimulationRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/CreateReversalSimulationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCardAuthorization](src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateReversalSimulationError](src/TremvikPaymentsApi/Errors/CreateReversalSimulationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCardAuthorization, CreateReversalSimulationError&gt;&gt; CreateReversalSimulationAsResult(CreateReversalSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FullSpendCard&gt; GetFullSpendCard(GetFullSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get spend card with PAN, CVV, and expiration. 

Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.

Token scopes needed: `read-private:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.GetFullSpendCard(new GetFullSpendCardRequest
    {
        AccountId = "some example string",
        SpendCardId = "some example string",
    });
    // TODO: Handle 'response' of type FullSpendCard
}
catch (ApiException<GetFullSpendCardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.GetFullSpendCardAsResult(new GetFullSpendCardRequest
{
    AccountId = "some example string",
    SpendCardId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FullSpendCard
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFullSpendCardRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/GetFullSpendCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FullSpendCard](src/TremvikPaymentsApi/Models/FullSpendCard.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetFullSpendCardError](src/TremvikPaymentsApi/Errors/GetFullSpendCardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FullSpendCard, GetFullSpendCardError&gt;&gt; GetFullSpendCardAsResult(GetFullSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCard&gt; GetSpendCard(GetSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a single spend card associated with a Tremvik account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.GetSpendCard(new GetSpendCardRequest
    {
        AccountId = "some example string",
        SpendCardId = "some example string",
    });
    // TODO: Handle 'response' of type SpendCard
}
catch (ApiException<GetSpendCardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.GetSpendCardAsResult(new GetSpendCardRequest
{
    AccountId = "some example string",
    SpendCardId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCard
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpendCardRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/GetSpendCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCard](src/TremvikPaymentsApi/Models/SpendCard.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetSpendCardError](src/TremvikPaymentsApi/Errors/GetSpendCardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCard, GetSpendCardError&gt;&gt; GetSpendCardAsResult(GetSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SpendCard&gt;&gt; ListSpendCards(ListSpendCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List Tremvik spend cards existing for the account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.ListSpendCards(new ListSpendCardsRequest
    {
        AccountId = "some example string",
        Skip = 60L,
        Count = 20L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<SpendCard>
}
catch (ApiException<ListSpendCardsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.ListSpendCardsAsResult(new ListSpendCardsRequest
{
    AccountId = "some example string",
    Skip = 60L,
    Count = 20L,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<SpendCard>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSpendCardsRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/ListSpendCardsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SpendCard](src/TremvikPaymentsApi/Models/SpendCard.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSpendCardsError](src/TremvikPaymentsApi/Errors/ListSpendCardsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;SpendCard&gt;, ListSpendCardsError&gt;&gt; ListSpendCardsAsResult(ListSpendCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MerchantCategories&gt; ListSpendMerchantCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the predefined merchant category groups available for spend card spend controls, along with
the merchant category codes (MCCs) each group covers. Use these category names in an spend card's
`merchantCategoryRestrictions`.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.ListSpendMerchantCategories();
    // TODO: Handle 'response' of type MerchantCategories
}
catch (ApiException<ListSpendMerchantCategoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.ListSpendMerchantCategoriesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MerchantCategories
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MerchantCategories](src/TremvikPaymentsApi/Models/MerchantCategories.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSpendMerchantCategoriesError](src/TremvikPaymentsApi/Errors/ListSpendMerchantCategoriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MerchantCategories, ListSpendMerchantCategoriesError&gt;&gt; ListSpendMerchantCategoriesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCard&gt; RequestCard(RequestCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Request a virtual card be issued.

Token scopes needed: `write:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.RequestCard(new RequestCardRequest
    {
        AccountId = "some example string",
        Body = new RequestCard(),
    });
    // TODO: Handle 'response' of type SpendCard
}
catch (ApiException<RequestCardApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.RequestCardAsResult(new RequestCardRequest
{
    AccountId = "some example string",
    Body = new RequestCard(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCard
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RequestCardRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/RequestCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCard](src/TremvikPaymentsApi/Models/SpendCard.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[RequestCardApiError](src/TremvikPaymentsApi/Errors/RequestCardApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCard, RequestCardApiError&gt;&gt; RequestCardAsResult(RequestCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCard&gt; UpdateSpendCard(UpdateSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a Tremvik spend card.

Token scopes needed: `write:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CardProgramApi.UpdateSpendCard(new UpdateSpendCardRequest
    {
        AccountId = "some example string",
        SpendCardId = "some example string",
        Body = new UpdateSpendCard(),
    });
    // TODO: Handle 'response' of type SpendCard
}
catch (ApiException<UpdateSpendCardApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CardProgramApi.UpdateSpendCardAsResult(new UpdateSpendCardRequest
{
    AccountId = "some example string",
    SpendCardId = "some example string",
    Body = new UpdateSpendCard(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCard
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSpendCardRequest](src/TremvikPaymentsApi/Requests/CardProgramApi/UpdateSpendCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCard](src/TremvikPaymentsApi/Models/SpendCard.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateSpendCardApiError](src/TremvikPaymentsApi/Errors/UpdateSpendCardApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCard, UpdateSpendCardApiError&gt;&gt; UpdateSpendCardAsResult(UpdateSpendCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cards

> Source: [Cards](src/TremvikPaymentsApi/Api/Cards.cs)

<details>
<summary><code>Task DisableCard(DisableCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables a card associated with a Tremvik account.

Token scopes needed: `write:cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Cards.DisableCard(new DisableCardRequest
    {
        CardId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
        AccountId = "some example string",
    });
}
catch (ApiException<DisableCardError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Cards.DisableCardAsResult(new DisableCardRequest
{
    CardId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableCardRequest](src/TremvikPaymentsApi/Requests/Cards/DisableCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisableCardError](src/TremvikPaymentsApi/Errors/DisableCardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableCardError&gt;&gt; DisableCardAsResult(DisableCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Card&gt; GetCard(GetCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch a specific card associated with a Tremvik account. 



Token scopes needed: `read:cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cards.GetCard(new GetCardRequest
    {
        CardId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Card
}
catch (ApiException<GetCardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Cards.GetCardAsResult(new GetCardRequest
{
    CardId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Card
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCardRequest](src/TremvikPaymentsApi/Requests/Cards/GetCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Card](src/TremvikPaymentsApi/Models/Card.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetCardError](src/TremvikPaymentsApi/Errors/GetCardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Card, GetCardError&gt;&gt; GetCardAsResult(GetCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CardMetadata&gt; GetCardMetadata(GetCardMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Look up metadata for a card without linking it to a Tremvik account.
  
Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.

Token scopes needed: `read:card-metadata`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cards.GetCardMetadata(new GetCardMetadataRequest
    {
        Body = new CardMetadataRequest { CardNumber = "6951835491877944" },
    });
    // TODO: Handle 'response' of type CardMetadata
}
catch (ApiException<GetCardMetadataError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Cards.GetCardMetadataAsResult(new GetCardMetadataRequest
{
    Body = new CardMetadataRequest { CardNumber = "6951835491877944" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CardMetadata
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCardMetadataRequest](src/TremvikPaymentsApi/Requests/Cards/GetCardMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CardMetadata](src/TremvikPaymentsApi/Models/CardMetadata.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetCardMetadataError](src/TremvikPaymentsApi/Errors/GetCardMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CardMetadata, GetCardMetadataError&gt;&gt; GetCardMetadataAsResult(GetCardMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Card&gt; LinkCard(LinkCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Link a card to an existing Tremvik account. 



Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance. 

During card linking, the provided data will be verified by submitting a $0 authorization (account verification) request. 
If `merchantAccountId` is provided, the authorization request will contain that account's statement descriptor and address. 
Otherwise, the platform account's profile will be used. If no statement descriptor has been set, the authorization will 
use the account's name instead.

It is strongly recommended that callers include the `X-Response-Mode` header, set to `payment-method`, if the newly linked 
card is intended to be used right away. If this header is not included, the caller will need to poll the List Payment 
Methods
endpoint to wait for the new payment methods to be available for use.

Token scopes needed: `write:cards`.

Limits: `holderName` is at most 26 characters (what card networks carry) and `billingAddress.city` at most 24. A longer value is refused with a `422` naming the field; shorten it before sending.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cards.LinkCard(new LinkCardRequest
    {
        AccountId = "some example string",
        XResponseMode = LinkCardResponseMode.PaymentMethod,
        Body = new LinkCard
        {
            CardNumber = "6951835491877944",
            CardCvv = "123",
            Expiration = new CardExpiration { Month = "01", Year = "21" },
            HolderName = "Garnet Basalt",
            BillingAddress = new CardAddress { PostalCode = "80301" },
        },
    });
    // TODO: Handle 'response' of type Card
}
catch (ApiException<LinkCardApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Cards.LinkCardAsResult(new LinkCardRequest
{
    AccountId = "some example string",
    XResponseMode = LinkCardResponseMode.PaymentMethod,
    Body = new LinkCard
    {
        CardNumber = "6951835491877944",
        CardCvv = "123",
        Expiration = new CardExpiration { Month = "01", Year = "21" },
        HolderName = "Garnet Basalt",
        BillingAddress = new CardAddress { PostalCode = "80301" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Card
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LinkCardRequest](src/TremvikPaymentsApi/Requests/Cards/LinkCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Card](src/TremvikPaymentsApi/Models/Card.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[LinkCardApiError](src/TremvikPaymentsApi/Errors/LinkCardApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Card, LinkCardApiError&gt;&gt; LinkCardAsResult(LinkCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Pageable&lt;CardPage, Card&gt; ListCards(ListCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the active cards associated with a Tremvik account. 



Token scopes needed: `read:cards`.

Returns one page at a time. The next page's URL is in the answer's `Link` header, as `<url>; rel="next"`; there is no `Link` header after the last page. The page body has no cursor: follow the link as it is.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await foreach (var item in client.Cards.ListCards(new ListCardsRequest { AccountId = "some example string" }))
        // TODO: Handle 'item' of type Card
}
catch (ApiException<ListCardsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
await foreach (var result in client.Cards.ListCardsAsResult(new ListCardsRequest
{
    AccountId = "some example string",
}).AsPages())
    if (result.TryGetResponse(out var page))
    {
        // TODO: Handle 'page' of type CardPage
    }
    else if (result.TryGetError(out var error))
    {
        if (error.TryGetNoContent(out var payload))
        {
            // TODO: Handle 'payload' of type RawError
        }
    }
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCardsRequest](src/TremvikPaymentsApi/Requests/Cards/ListCardsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CardPage](src/TremvikPaymentsApi/Models/CardPage.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListCardsError](src/TremvikPaymentsApi/Errors/ListCardsError.cs)&gt;</code>

**AsResult**: <code>Pageable&lt;ApiResult&lt;CardPage, ListCardsError&gt;, Card&gt; ListCardsAsResult(ListCardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Card&gt; UpdateCard(UpdateCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a linked card and/or resubmit it for verification.

If a value is provided for CVV, a new verification ($0 authorization) will be submitted for the card. Updating the expiration
date or
address will update the information stored on file for the card but will not be verified.



Only use this endpoint if you have provided Tremvik with a copy of your PCI attestation of compliance.

Token scopes needed: `write:cards`.

Limits: `holderName` is at most 26 characters (what card networks carry) and `billingAddress.city` at most 24. A longer value is refused with a `422` naming the field; shorten it before sending.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cards.UpdateCard(new UpdateCardRequest
    {
        CardId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
        AccountId = "some example string",
        Body = new UpdateCard(),
    });
    // TODO: Handle 'response' of type Card
}
catch (ApiException<UpdateCardApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Cards.UpdateCardAsResult(new UpdateCardRequest
{
    CardId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
    AccountId = "some example string",
    Body = new UpdateCard(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Card
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCardRequest](src/TremvikPaymentsApi/Requests/Cards/UpdateCardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Card](src/TremvikPaymentsApi/Models/Card.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateCardApiError](src/TremvikPaymentsApi/Errors/UpdateCardApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Card, UpdateCardApiError&gt;&gt; UpdateCardAsResult(UpdateCardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DepositView

> Source: [DepositView](src/TremvikPaymentsApi/Api/DepositView.cs)

<details>
<summary><code>Task&lt;DepositAccountIngestedResponse&gt; CreateDepositAccount(CreateDepositAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ingest a deposit account into the deposit view from a core banking source system.

The request body is a raw byte payload whose format depends on the core banking
system that produced it. Set the `X-Source-System` header to identify that system
so the payload can be parsed correctly.

Token scopes needed: `write:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DepositView.CreateDepositAccount(new CreateDepositAccountRequest
    {
        AccountId = "some example string",
        XSourceSystem = SourceSystem.BankCoreA,
        Body = Array.Empty<byte>(),
    });
    // TODO: Handle 'response' of type DepositAccountIngestedResponse
}
catch (ApiException<CreateDepositAccountError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DepositView.CreateDepositAccountAsResult(new CreateDepositAccountRequest
{
    AccountId = "some example string",
    XSourceSystem = SourceSystem.BankCoreA,
    Body = Array.Empty<byte>(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DepositAccountIngestedResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDepositAccountRequest](src/TremvikPaymentsApi/Requests/DepositView/CreateDepositAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DepositAccountIngestedResponse](src/TremvikPaymentsApi/Models/DepositAccountIngestedResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateDepositAccountError](src/TremvikPaymentsApi/Errors/CreateDepositAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DepositAccountIngestedResponse, CreateDepositAccountError&gt;&gt; CreateDepositAccountAsResult(CreateDepositAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Disputes

> Source: [Disputes](src/TremvikPaymentsApi/Api/Disputes.cs)

<details>
<summary><code>Task&lt;Dispute&gt; AcceptDispute(AcceptDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Accepts liability for a dispute. 



Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.AcceptDispute(new AcceptDisputeRequest
    {
        DisputeId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Dispute
}
catch (ApiException<AcceptDisputeError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.AcceptDisputeAsResult(new AcceptDisputeRequest
{
    DisputeId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Dispute
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptDisputeRequest](src/TremvikPaymentsApi/Requests/Disputes/AcceptDisputeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Dispute](src/TremvikPaymentsApi/Models/Dispute.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[AcceptDisputeError](src/TremvikPaymentsApi/Errors/AcceptDisputeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Dispute, AcceptDisputeError&gt;&gt; AcceptDisputeAsResult(AcceptDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDisputeEvidenceFile(DeleteDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes dispute evidence by ID. 



Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Disputes.DeleteDisputeEvidenceFile(new DeleteDisputeEvidenceFileRequest
    {
        DisputeId = "some example string",
        EvidenceId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DeleteDisputeEvidenceFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.DeleteDisputeEvidenceFileAsResult(new DeleteDisputeEvidenceFileRequest
{
    DisputeId = "some example string",
    EvidenceId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDisputeEvidenceFileRequest](src/TremvikPaymentsApi/Requests/Disputes/DeleteDisputeEvidenceFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DeleteDisputeEvidenceFileError](src/TremvikPaymentsApi/Errors/DeleteDisputeEvidenceFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDisputeEvidenceFileError&gt;&gt; DeleteDisputeEvidenceFileAsResult(DeleteDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Dispute&gt; GetDispute(GetDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a dispute by ID. 



Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.GetDispute(new GetDisputeRequest
    {
        DisputeId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Dispute
}
catch (ApiException<GetDisputeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.GetDisputeAsResult(new GetDisputeRequest
{
    DisputeId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Dispute
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDisputeRequest](src/TremvikPaymentsApi/Requests/Disputes/GetDisputeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Dispute](src/TremvikPaymentsApi/Models/Dispute.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetDisputeError](src/TremvikPaymentsApi/Errors/GetDisputeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Dispute, GetDisputeError&gt;&gt; GetDisputeAsResult(GetDisputeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisputeEvidenceResponse&gt; GetDisputeEvidence(GetDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get dispute evidence by ID.



Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.GetDisputeEvidence(new GetDisputeEvidenceRequest
    {
        DisputeId = "some example string",
        EvidenceId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type DisputeEvidenceResponse
}
catch (ApiException<GetDisputeEvidenceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.GetDisputeEvidenceAsResult(new GetDisputeEvidenceRequest
{
    DisputeId = "some example string",
    EvidenceId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisputeEvidenceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDisputeEvidenceRequest](src/TremvikPaymentsApi/Requests/Disputes/GetDisputeEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisputeEvidenceResponse](src/TremvikPaymentsApi/Models/DisputeEvidenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetDisputeEvidenceError](src/TremvikPaymentsApi/Errors/GetDisputeEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisputeEvidenceResponse, GetDisputeEvidenceError&gt;&gt; GetDisputeEvidenceAsResult(GetDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BinaryContent&gt; GetDisputeEvidenceData(GetDisputeEvidenceDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Downloads dispute evidence data by ID.



Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.GetDisputeEvidenceData(new GetDisputeEvidenceDataRequest
    {
        DisputeId = "some example string",
        EvidenceId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<GetDisputeEvidenceDataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.GetDisputeEvidenceDataAsResult(new GetDisputeEvidenceDataRequest
{
    DisputeId = "some example string",
    EvidenceId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BinaryContent
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDisputeEvidenceDataRequest](src/TremvikPaymentsApi/Requests/Disputes/GetDisputeEvidenceDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetDisputeEvidenceDataError](src/TremvikPaymentsApi/Errors/GetDisputeEvidenceDataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BinaryContent, GetDisputeEvidenceDataError&gt;&gt; GetDisputeEvidenceDataAsResult(GetDisputeEvidenceDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;DisputeEvidenceResponse&gt;&gt; ListDisputeEvidence(ListDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a dispute's public evidence by its ID. 



Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.ListDisputeEvidence(new ListDisputeEvidenceRequest
    {
        DisputeId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<DisputeEvidenceResponse>
}
catch (ApiException<ListDisputeEvidenceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.ListDisputeEvidenceAsResult(new ListDisputeEvidenceRequest
{
    DisputeId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<DisputeEvidenceResponse>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDisputeEvidenceRequest](src/TremvikPaymentsApi/Requests/Disputes/ListDisputeEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[DisputeEvidenceResponse](src/TremvikPaymentsApi/Models/DisputeEvidenceResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListDisputeEvidenceError](src/TremvikPaymentsApi/Errors/ListDisputeEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;DisputeEvidenceResponse&gt;, ListDisputeEvidenceError&gt;&gt; ListDisputeEvidenceAsResult(ListDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Pageable&lt;DisputePage, Dispute&gt; ListDisputes(ListDisputesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of disputes. 



Token scopes needed: `read:payments`.

Returns one page at a time. The next page's URL is in the answer's `Link` header, as `<url>; rel="next"`; there is no `Link` header after the last page. The page body has no cursor: follow the link as it is.

Filters go in one `filter` object, sent as bracketed query keys: `filter[paymentIds]=<payment ID>&filter[status]=response-needed`. For several values, repeat the key or separate the values with commas. A filter sent under its bare name (`paymentIds=`) is refused with a `400`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await foreach (var item in client.Disputes.ListDisputes(new ListDisputesRequest
    {
        AccountId = "some example string",
    }))
        // TODO: Handle 'item' of type Dispute
}
catch (ApiException<ListDisputesError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
await foreach (var result in client.Disputes.ListDisputesAsResult(new ListDisputesRequest
{
    AccountId = "some example string",
}).AsPages())
    if (result.TryGetResponse(out var page))
    {
        // TODO: Handle 'page' of type DisputePage
    }
    else if (result.TryGetError(out var error))
    {
        if (error.TryGetGenericError(out var payload))
        {
            // TODO: Handle 'payload' of type GenericError
        }
    }
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDisputesRequest](src/TremvikPaymentsApi/Requests/Disputes/ListDisputesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisputePage](src/TremvikPaymentsApi/Models/DisputePage.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListDisputesError](src/TremvikPaymentsApi/Errors/ListDisputesError.cs)&gt;</code>

**AsResult**: <code>Pageable&lt;ApiResult&lt;DisputePage, ListDisputesError&gt;, Dispute&gt; ListDisputesAsResult(ListDisputesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Dispute&gt; SubmitDisputeEvidence(SubmitDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submit the evidence associated with a dispute.

Evidence items must be uploaded using the appropriate endpoint(s) prior to calling this endpoint to submit it. **Evidence can only
be submitted once per dispute.**



Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.SubmitDisputeEvidence(new SubmitDisputeEvidenceRequest
    {
        DisputeId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Dispute
}
catch (ApiException<SubmitDisputeEvidenceError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.SubmitDisputeEvidenceAsResult(new SubmitDisputeEvidenceRequest
{
    DisputeId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Dispute
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitDisputeEvidenceRequest](src/TremvikPaymentsApi/Requests/Disputes/SubmitDisputeEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Dispute](src/TremvikPaymentsApi/Models/Dispute.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[SubmitDisputeEvidenceError](src/TremvikPaymentsApi/Errors/SubmitDisputeEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Dispute, SubmitDisputeEvidenceError&gt;&gt; SubmitDisputeEvidenceAsResult(SubmitDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DisputeEvidenceResponse&gt; UpdateDisputeEvidence(UpdateDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates dispute evidence by ID.



Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.UpdateDisputeEvidence(new UpdateDisputeEvidenceRequest
    {
        DisputeId = "some example string",
        EvidenceId = "some example string",
        AccountId = "some example string",
        Body = new UpdateEvidence(),
    });
    // TODO: Handle 'response' of type DisputeEvidenceResponse
}
catch (ApiException<UpdateDisputeEvidenceError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.UpdateDisputeEvidenceAsResult(new UpdateDisputeEvidenceRequest
{
    DisputeId = "some example string",
    EvidenceId = "some example string",
    AccountId = "some example string",
    Body = new UpdateEvidence(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DisputeEvidenceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDisputeEvidenceRequest](src/TremvikPaymentsApi/Requests/Disputes/UpdateDisputeEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DisputeEvidenceResponse](src/TremvikPaymentsApi/Models/DisputeEvidenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateDisputeEvidenceError](src/TremvikPaymentsApi/Errors/UpdateDisputeEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DisputeEvidenceResponse, UpdateDisputeEvidenceError&gt;&gt; UpdateDisputeEvidenceAsResult(UpdateDisputeEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EvidenceUploadResponse&gt; UploadDisputeEvidenceFile(UploadDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads a file as evidence for a dispute. 



Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.UploadDisputeEvidenceFile(new UploadDisputeEvidenceFileRequest
    {
        DisputeId = "some example string",
        AccountId = "some example string",
        File = Array.Empty<byte>(),
        EvidenceType = EvidenceType.Receipt,
    });
    // TODO: Handle 'response' of type EvidenceUploadResponse
}
catch (ApiException<UploadDisputeEvidenceFileError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.UploadDisputeEvidenceFileAsResult(new UploadDisputeEvidenceFileRequest
{
    DisputeId = "some example string",
    AccountId = "some example string",
    File = Array.Empty<byte>(),
    EvidenceType = EvidenceType.Receipt,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EvidenceUploadResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadDisputeEvidenceFileRequest](src/TremvikPaymentsApi/Requests/Disputes/UploadDisputeEvidenceFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EvidenceUploadResponse](src/TremvikPaymentsApi/Models/EvidenceUploadResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UploadDisputeEvidenceFileError](src/TremvikPaymentsApi/Errors/UploadDisputeEvidenceFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EvidenceUploadResponse, UploadDisputeEvidenceFileError&gt;&gt; UploadDisputeEvidenceFileAsResult(UploadDisputeEvidenceFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EvidenceTextResponse&gt; UploadDisputeEvidenceText(UploadDisputeEvidenceTextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads text as evidence for a dispute.



Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Disputes.UploadDisputeEvidenceText(new UploadDisputeEvidenceTextRequest
    {
        DisputeId = "some example string",
        AccountId = "some example string",
        Body = new CreateEvidenceText { Text = "some example string", EvidenceType = EvidenceType.Receipt },
    });
    // TODO: Handle 'response' of type EvidenceTextResponse
}
catch (ApiException<UploadDisputeEvidenceTextError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Disputes.UploadDisputeEvidenceTextAsResult(new UploadDisputeEvidenceTextRequest
{
    DisputeId = "some example string",
    AccountId = "some example string",
    Body = new CreateEvidenceText { Text = "some example string", EvidenceType = EvidenceType.Receipt },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type EvidenceTextResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadDisputeEvidenceTextRequest](src/TremvikPaymentsApi/Requests/Disputes/UploadDisputeEvidenceTextRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EvidenceTextResponse](src/TremvikPaymentsApi/Models/EvidenceTextResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UploadDisputeEvidenceTextError](src/TremvikPaymentsApi/Errors/UploadDisputeEvidenceTextError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;EvidenceTextResponse, UploadDisputeEvidenceTextError&gt;&gt; UploadDisputeEvidenceTextAsResult(UploadDisputeEvidenceTextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EndToEndEncryption

> Source: [EndToEndEncryption](src/TremvikPaymentsApi/Api/EndToEndEncryption.cs)

<details>
<summary><code>Task&lt;JsonWebKey&gt; GenerateEndToEndKey(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a public key used to create a JWE token for passing secure authentication data through non-PCI compliant intermediaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EndToEndEncryption.GenerateEndToEndKey();
    // TODO: Handle 'response' of type JsonWebKey
}
catch (ApiException<GenerateEndToEndKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EndToEndEncryption.GenerateEndToEndKeyAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type JsonWebKey
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[JsonWebKey](src/TremvikPaymentsApi/Models/JsonWebKey.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GenerateEndToEndKeyError](src/TremvikPaymentsApi/Errors/GenerateEndToEndKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;JsonWebKey, GenerateEndToEndKeyError&gt;&gt; GenerateEndToEndKeyAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestEndToEndToken(TestEndToEndTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows for testing a JWE token to ensure it's acceptable by Tremvik. 

Token scopes needed: `read:ping`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EndToEndEncryption.TestEndToEndToken(new TestEndToEndTokenRequest
    {
        Body = new E2EeToken { Token = "some example string" },
    });
}
catch (ApiException<TestEndToEndTokenError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EndToEndEncryption.TestEndToEndTokenAsResult(new TestEndToEndTokenRequest
{
    Body = new E2EeToken { Token = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestEndToEndTokenRequest](src/TremvikPaymentsApi/Requests/EndToEndEncryption/TestEndToEndTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[TestEndToEndTokenError](src/TremvikPaymentsApi/Errors/TestEndToEndTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestEndToEndTokenError&gt;&gt; TestEndToEndTokenAsResult(TestEndToEndTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Features

> Source: [Features](src/TremvikPaymentsApi/Api/Features.cs)

<details>
<summary><code>Task DisableFeature(DisableFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable a specific feature that an account has requested. 

  Token scopes needed: `write:features`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Features.DisableFeature(new DisableFeatureRequest
    {
        FeatureId = FeatureId.Payments,
        AccountId = "some example string",
    });
}
catch (ApiException<DisableFeatureError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Features.DisableFeatureAsResult(new DisableFeatureRequest
{
    FeatureId = FeatureId.Payments,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableFeatureRequest](src/TremvikPaymentsApi/Requests/Features/DisableFeatureRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisableFeatureError](src/TremvikPaymentsApi/Errors/DisableFeatureError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableFeatureError&gt;&gt; DisableFeatureAsResult(DisableFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Feature&gt; GetFeature(GetFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a specific feature that an account has requested. 

Token scopes needed: `read:features`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Features.GetFeature(new GetFeatureRequest
    {
        FeatureId = FeatureId.Payments,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Feature
}
catch (ApiException<GetFeatureError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Features.GetFeatureAsResult(new GetFeatureRequest
{
    FeatureId = FeatureId.Payments,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Feature
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFeatureRequest](src/TremvikPaymentsApi/Requests/Features/GetFeatureRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Feature](src/TremvikPaymentsApi/Models/Feature.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetFeatureError](src/TremvikPaymentsApi/Errors/GetFeatureError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Feature, GetFeatureError&gt;&gt; GetFeatureAsResult(GetFeatureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Feature&gt;&gt; ListFeatures(ListFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all the features an account has requested.



Token scopes needed: `read:features`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Features.ListFeatures(new ListFeaturesRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<Feature>
}
catch (ApiException<ListFeaturesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Features.ListFeaturesAsResult(new ListFeaturesRequest { AccountId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Feature>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFeaturesRequest](src/TremvikPaymentsApi/Requests/Features/ListFeaturesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Feature](src/TremvikPaymentsApi/Models/Feature.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListFeaturesError](src/TremvikPaymentsApi/Errors/ListFeaturesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Feature&gt;, ListFeaturesError&gt;&gt; ListFeaturesAsResult(ListFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Feature&gt;&gt; RequestFeatures(RequestFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Request features for a specific account. 

Token scopes needed: `write:features`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Features.RequestFeatures(new RequestFeaturesRequest
    {
        AccountId = "some example string",
        Body = new AddFeatures { Features = [FeatureId.ReceiveCard] },
    });
    // TODO: Handle 'response' of type IReadOnlyList<Feature>
}
catch (ApiException<RequestFeaturesError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Features.RequestFeaturesAsResult(new RequestFeaturesRequest
{
    AccountId = "some example string",
    Body = new AddFeatures { Features = [FeatureId.ReceiveCard] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Feature>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RequestFeaturesRequest](src/TremvikPaymentsApi/Requests/Features/RequestFeaturesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Feature](src/TremvikPaymentsApi/Models/Feature.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[RequestFeaturesError](src/TremvikPaymentsApi/Errors/RequestFeaturesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Feature&gt;, RequestFeaturesError&gt;&gt; RequestFeaturesAsResult(RequestFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## FeePlans

> Source: [FeePlans](src/TremvikPaymentsApi/Api/FeePlans.cs)

<details>
<summary><code>Task&lt;FeePlanAgreement&gt; CreateFeePlanAgreements(CreateFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the subscription of a fee plan to a merchant account. Merchants are required to accept the fee plan terms prior to activation.

Token scopes needed: `write:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.CreateFeePlanAgreements(new CreateFeePlanAgreementsRequest
    {
        AccountId = "some example string",
        Body = new CreateFeePlanAgreement { PlanId = "some example string" },
    });
    // TODO: Handle 'response' of type FeePlanAgreement
}
catch (ApiException<CreateFeePlanAgreementsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.CreateFeePlanAgreementsAsResult(new CreateFeePlanAgreementsRequest
{
    AccountId = "some example string",
    Body = new CreateFeePlanAgreement { PlanId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FeePlanAgreement
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFeePlanAgreementsRequest](src/TremvikPaymentsApi/Requests/FeePlans/CreateFeePlanAgreementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FeePlanAgreement](src/TremvikPaymentsApi/Models/FeePlanAgreement.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateFeePlanAgreementsError](src/TremvikPaymentsApi/Errors/CreateFeePlanAgreementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FeePlanAgreement, CreateFeePlanAgreementsError&gt;&gt; CreateFeePlanAgreementsAsResult(CreateFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Residual&gt; GetResidual(GetResidualRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a residual associated with an account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.GetResidual(new GetResidualRequest
    {
        ResidualId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Residual
}
catch (ApiException<GetResidualError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.GetResidualAsResult(new GetResidualRequest
{
    ResidualId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Residual
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResidualRequest](src/TremvikPaymentsApi/Requests/FeePlans/GetResidualRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Residual](src/TremvikPaymentsApi/Models/Residual.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetResidualError](src/TremvikPaymentsApi/Errors/GetResidualError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Residual, GetResidualError&gt;&gt; GetResidualAsResult(GetResidualRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;FeePlanAgreement&gt;&gt; ListFeePlanAgreements(ListFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all fee plan agreements associated with an account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListFeePlanAgreements(new ListFeePlanAgreementsRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<FeePlanAgreement>
}
catch (ApiException<ListFeePlanAgreementsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListFeePlanAgreementsAsResult(new ListFeePlanAgreementsRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<FeePlanAgreement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFeePlanAgreementsRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListFeePlanAgreementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[FeePlanAgreement](src/TremvikPaymentsApi/Models/FeePlanAgreement.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListFeePlanAgreementsError](src/TremvikPaymentsApi/Errors/ListFeePlanAgreementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;FeePlanAgreement&gt;, ListFeePlanAgreementsError&gt;&gt; ListFeePlanAgreementsAsResult(ListFeePlanAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;FeePlan&gt;&gt; ListFeePlans(ListFeePlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all fee plans available for use by an account. This is intended to be used by an account when 
selecting a fee plan to apply to a connected account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListFeePlans(new ListFeePlansRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<FeePlan>
}
catch (ApiException<ListFeePlansError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListFeePlansAsResult(new ListFeePlansRequest { AccountId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<FeePlan>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFeePlansRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListFeePlansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[FeePlan](src/TremvikPaymentsApi/Models/FeePlan.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListFeePlansError](src/TremvikPaymentsApi/Errors/ListFeePlansError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;FeePlan&gt;, ListFeePlansError&gt;&gt; ListFeePlansAsResult(ListFeePlansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IncurredFee&gt;&gt; ListFeeRevenue(ListFeeRevenueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Used by a partner. Retrieve revenue generated from merchant fees.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListFeeRevenue(new ListFeeRevenueRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
catch (ApiException<ListFeeRevenueError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListFeeRevenueAsResult(new ListFeeRevenueRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFeeRevenueRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListFeeRevenueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[IncurredFee](src/TremvikPaymentsApi/Models/IncurredFee.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListFeeRevenueError](src/TremvikPaymentsApi/Errors/ListFeeRevenueError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;IncurredFee&gt;, ListFeeRevenueError&gt;&gt; ListFeeRevenueAsResult(ListFeeRevenueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IncurredFee&gt;&gt; ListFeesFetch(ListFeesFetchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List fees associated with an account.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListFeesFetch(new ListFeesFetchOperationRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
catch (ApiException<ListFeesFetchError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListFeesFetchAsResult(new ListFeesFetchOperationRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFeesFetchOperationRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListFeesFetchOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[IncurredFee](src/TremvikPaymentsApi/Models/IncurredFee.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListFeesFetchError](src/TremvikPaymentsApi/Errors/ListFeesFetchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;IncurredFee&gt;, ListFeesFetchError&gt;&gt; ListFeesFetchAsResult(ListFeesFetchOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PartnerPricingAgreement&gt;&gt; ListPartnerPricingAgreements(ListPartnerPricingAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all partner pricing agreements associated with an account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListPartnerPricingAgreements(new ListPartnerPricingAgreementsRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<PartnerPricingAgreement>
}
catch (ApiException<ListPartnerPricingAgreementsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListPartnerPricingAgreementsAsResult(new ListPartnerPricingAgreementsRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<PartnerPricingAgreement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPartnerPricingAgreementsRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListPartnerPricingAgreementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PartnerPricingAgreement](src/TremvikPaymentsApi/Models/AllOf/PartnerPricingAgreement.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPartnerPricingAgreementsError](src/TremvikPaymentsApi/Errors/ListPartnerPricingAgreementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;PartnerPricingAgreement&gt;, ListPartnerPricingAgreementsError&gt;&gt; ListPartnerPricingAgreementsAsResult(ListPartnerPricingAgreementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IncurredFee&gt;&gt; ListResidualFees(ListResidualFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all fees associated with a residual.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListResidualFees(new ListResidualFeesRequest
    {
        ResidualId = "some example string",
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
catch (ApiException<ListResidualFeesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListResidualFeesAsResult(new ListResidualFeesRequest
{
    ResidualId = "some example string",
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResidualFeesRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListResidualFeesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[IncurredFee](src/TremvikPaymentsApi/Models/IncurredFee.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListResidualFeesError](src/TremvikPaymentsApi/Errors/ListResidualFeesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;IncurredFee&gt;, ListResidualFeesError&gt;&gt; ListResidualFeesAsResult(ListResidualFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Residual&gt;&gt; ListResiduals(ListResidualsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all residuals associated with an account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.ListResiduals(new ListResidualsRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Residual>
}
catch (ApiException<ListResidualsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.ListResidualsAsResult(new ListResidualsRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Residual>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResidualsRequest](src/TremvikPaymentsApi/Requests/FeePlans/ListResidualsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Residual](src/TremvikPaymentsApi/Models/Residual.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListResidualsError](src/TremvikPaymentsApi/Errors/ListResidualsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Residual&gt;, ListResidualsError&gt;&gt; ListResidualsAsResult(ListResidualsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IncurredFee&gt;&gt; RetrieveFees(RetrieveFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve fees assessed to an account.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FeePlans.RetrieveFees(new RetrieveFeesRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
catch (ApiException<RetrieveFeesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.FeePlans.RetrieveFeesAsResult(new RetrieveFeesRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<IncurredFee>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetrieveFeesRequest](src/TremvikPaymentsApi/Requests/FeePlans/RetrieveFeesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[IncurredFee](src/TremvikPaymentsApi/Models/IncurredFee.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[RetrieveFeesError](src/TremvikPaymentsApi/Errors/RetrieveFeesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;IncurredFee&gt;, RetrieveFeesError&gt;&gt; RetrieveFeesAsResult(RetrieveFeesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Files

> Source: [Files](src/TremvikPaymentsApi/Api/Files.cs)

<details>
<summary><code>Task&lt;BinaryContent&gt; DownloadFile(DownloadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download the contents of a file associated with a specific Tremvik account. Files reserved for
internal Tremvik use are not available through this endpoint.

Token scopes needed: `download:files`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.DownloadFile(new DownloadFileRequest
    {
        FileId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<DownloadFileError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Files.DownloadFileAsResult(new DownloadFileRequest
{
    FileId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BinaryContent
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DownloadFileRequest](src/TremvikPaymentsApi/Requests/Files/DownloadFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DownloadFileError](src/TremvikPaymentsApi/Errors/DownloadFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BinaryContent, DownloadFileError&gt;&gt; DownloadFileAsResult(DownloadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FileDetails&gt; GetFileDetails(GetFileDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve file details associated with a specific Tremvik account.

Token scopes needed: `read:files`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.GetFileDetails(new GetFileDetailsRequest
    {
        FileId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type FileDetails
}
catch (ApiException<GetFileDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Files.GetFileDetailsAsResult(new GetFileDetailsRequest
{
    FileId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileDetails
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFileDetailsRequest](src/TremvikPaymentsApi/Requests/Files/GetFileDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileDetails](src/TremvikPaymentsApi/Models/FileDetails.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetFileDetailsError](src/TremvikPaymentsApi/Errors/GetFileDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileDetails, GetFileDetailsError&gt;&gt; GetFileDetailsAsResult(GetFileDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;FileDetails&gt;&gt; ListFiles(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the files associated with a particular Tremvik account.

Token scopes needed: `read:files`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.ListFiles(new ListFilesRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<FileDetails>
}
catch (ApiException<ListFilesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Files.ListFilesAsResult(new ListFilesRequest { AccountId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<FileDetails>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFilesRequest](src/TremvikPaymentsApi/Requests/Files/ListFilesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[FileDetails](src/TremvikPaymentsApi/Models/FileDetails.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListFilesError](src/TremvikPaymentsApi/Errors/ListFilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;FileDetails&gt;, ListFilesError&gt;&gt; ListFilesAsResult(ListFilesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FileDetails&gt; UploadFile(UploadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Upload a file and link it to the specified Tremvik account. 

The maximum file size is 20MB. Each account is allowed a maximum of 50 files. Acceptable file types include csv, jpg, pdf, 
and png. 

Token scopes needed: `write:files`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Files.UploadFile(new UploadFileRequest
    {
        AccountId = "some example string",
        File = Array.Empty<byte>(),
        FilePurpose = FilePurpose.BusinessVerification,
    });
    // TODO: Handle 'response' of type FileDetails
}
catch (ApiException<UploadFileError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Files.UploadFileAsResult(new UploadFileRequest
{
    AccountId = "some example string",
    File = Array.Empty<byte>(),
    FilePurpose = FilePurpose.BusinessVerification,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileDetails
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadFileRequest](src/TremvikPaymentsApi/Requests/Files/UploadFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileDetails](src/TremvikPaymentsApi/Models/FileDetails.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UploadFileError](src/TremvikPaymentsApi/Errors/UploadFileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileDetails, UploadFileError&gt;&gt; UploadFileAsResult(UploadFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GooglePay

> Source: [GooglePay](src/TremvikPaymentsApi/Api/GooglePay.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;LinkedGooglePayPaymentMethod&gt;&gt; LinkGooglePayToken(LinkGooglePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Connect a Google Pay token to the specified account.

The `paymentMethodData` field should contain the `paymentMethodData` property from Google Pay's
[PaymentData](https://developers.google.com/pay/api/web/reference/response-objects#PaymentData) response,
passed through unmodified.

Token scopes needed: `write:cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GooglePay.LinkGooglePayToken(new LinkGooglePayTokenRequest
    {
        AccountId = "some example string",
        Body = new LinkGooglePay
        {
            MerchantAccountId = "some example string",
            PaymentMethodData = new GooglePayPaymentMethodData
            {
                Info = new GooglePayCardInfo { CardNetwork = CardNetwork.Amex, CardDetails = "some example string" },
                TokenizationData = new GooglePayTokenizationData { Token = "some example string" },
            },
        },
    });
    // TODO: Handle 'response' of type IReadOnlyList<LinkedGooglePayPaymentMethod>
}
catch (ApiException<LinkGooglePayTokenError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GooglePay.LinkGooglePayTokenAsResult(new LinkGooglePayTokenRequest
{
    AccountId = "some example string",
    Body = new LinkGooglePay
    {
        MerchantAccountId = "some example string",
        PaymentMethodData = new GooglePayPaymentMethodData
        {
            Info = new GooglePayCardInfo { CardNetwork = CardNetwork.Amex, CardDetails = "some example string" },
            TokenizationData = new GooglePayTokenizationData { Token = "some example string" },
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<LinkedGooglePayPaymentMethod>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LinkGooglePayTokenRequest](src/TremvikPaymentsApi/Requests/GooglePay/LinkGooglePayTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[LinkedGooglePayPaymentMethod](src/TremvikPaymentsApi/Models/LinkedGooglePayPaymentMethod.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[LinkGooglePayTokenError](src/TremvikPaymentsApi/Errors/LinkGooglePayTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;LinkedGooglePayPaymentMethod&gt;, LinkGooglePayTokenError&gt;&gt; LinkGooglePayTokenAsResult(LinkGooglePayTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Images

> Source: [Images](src/TremvikPaymentsApi/Api/Images.cs)

<details>
<summary><code>Task DeleteImage(DeleteImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable an image by its ID.
  
  Disabled images are still be accessible via their public URL, and cannot be assigned
  to products or line-items.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Images.DeleteImage(new DeleteImageRequest
    {
        ImageId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DeleteImageError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.DeleteImageAsResult(new DeleteImageRequest
{
    ImageId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteImageRequest](src/TremvikPaymentsApi/Requests/Images/DeleteImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DeleteImageError](src/TremvikPaymentsApi/Errors/DeleteImageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteImageError&gt;&gt; DeleteImageAsResult(DeleteImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImageMetadata&gt; GetImageMetadata(GetImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve metadata for a specific image by its ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Images.GetImageMetadata(new GetImageMetadataRequest
    {
        ImageId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type ImageMetadata
}
catch (ApiException<GetImageMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.GetImageMetadataAsResult(new GetImageMetadataRequest
{
    ImageId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ImageMetadata
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImageMetadataRequest](src/TremvikPaymentsApi/Requests/Images/GetImageMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImageMetadata](src/TremvikPaymentsApi/Models/ImageMetadata.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetImageMetadataError](src/TremvikPaymentsApi/Errors/GetImageMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ImageMetadata, GetImageMetadataError&gt;&gt; GetImageMetadataAsResult(GetImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BinaryContent&gt; GetPublicImage(GetPublicImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get an image by its public ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Images.GetPublicImage(new GetPublicImageRequest { PublicId = "some example string" });
    // TODO: Handle 'response' of type BinaryContent
}
catch (ApiException<GetPublicImageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.GetPublicImageAsResult(new GetPublicImageRequest { PublicId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BinaryContent
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPublicImageRequest](src/TremvikPaymentsApi/Requests/Images/GetPublicImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>BinaryContent</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPublicImageError](src/TremvikPaymentsApi/Errors/GetPublicImageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BinaryContent, GetPublicImageError&gt;&gt; GetPublicImageAsResult(GetPublicImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ImageMetadata&gt;&gt; ListImageMetadata(ListImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List metadata for all images in the specified account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Images.ListImageMetadata(new ListImageMetadataRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ImageMetadata>
}
catch (ApiException<ListImageMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.ListImageMetadataAsResult(new ListImageMetadataRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ImageMetadata>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImageMetadataRequest](src/TremvikPaymentsApi/Requests/Images/ListImageMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ImageMetadata](src/TremvikPaymentsApi/Models/ImageMetadata.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListImageMetadataError](src/TremvikPaymentsApi/Errors/ListImageMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ImageMetadata&gt;, ListImageMetadataError&gt;&gt; ListImageMetadataAsResult(ListImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImageMetadata&gt; UpdateImage(UpdateImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replace an existing image and, optionally, its metadata.

This endpoint replaces the existing image with the new PNG, JPEG, or WebP. Omit
the metadata form section to keep existing metadata. Duplicate images, and requests larger than 16MB will be rejected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Images.UpdateImage(new UpdateImageRequest
    {
        ImageId = "some example string",
        AccountId = "some example string",
        Image = Array.Empty<byte>(),
    });
    // TODO: Handle 'response' of type ImageMetadata
}
catch (ApiException<UpdateImageError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.UpdateImageAsResult(new UpdateImageRequest
{
    ImageId = "some example string",
    AccountId = "some example string",
    Image = Array.Empty<byte>(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ImageMetadata
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateImageRequest](src/TremvikPaymentsApi/Requests/Images/UpdateImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImageMetadata](src/TremvikPaymentsApi/Models/ImageMetadata.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateImageError](src/TremvikPaymentsApi/Errors/UpdateImageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ImageMetadata, UpdateImageError&gt;&gt; UpdateImageAsResult(UpdateImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImageMetadata&gt; UpdateImageMetadata(UpdateImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replace the metadata for an existing image.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Images.UpdateImageMetadata(new UpdateImageMetadataRequest
    {
        ImageId = "some example string",
        AccountId = "some example string",
        Body = new ImageMetadataRequest(),
    });
    // TODO: Handle 'response' of type ImageMetadata
}
catch (ApiException<UpdateImageMetadataError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.UpdateImageMetadataAsResult(new UpdateImageMetadataRequest
{
    ImageId = "some example string",
    AccountId = "some example string",
    Body = new ImageMetadataRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ImageMetadata
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateImageMetadataRequest](src/TremvikPaymentsApi/Requests/Images/UpdateImageMetadataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImageMetadata](src/TremvikPaymentsApi/Models/ImageMetadata.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateImageMetadataError](src/TremvikPaymentsApi/Errors/UpdateImageMetadataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ImageMetadata, UpdateImageMetadataError&gt;&gt; UpdateImageMetadataAsResult(UpdateImageMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ImageMetadata&gt; UploadImage(UploadImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Upload a new PNG, JPEG, or WebP image with optional metadata. 
  Duplicate images return the existing image's metadata with a 409 status. Requests larger than 16MB will be rejected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Images.UploadImage(new UploadImageRequest
    {
        AccountId = "some example string",
        Image = Array.Empty<byte>(),
    });
    // TODO: Handle 'response' of type ImageMetadata
}
catch (ApiException<UploadImageError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Images.UploadImageAsResult(new UploadImageRequest
{
    AccountId = "some example string",
    Image = Array.Empty<byte>(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ImageMetadata
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadImageRequest](src/TremvikPaymentsApi/Requests/Images/UploadImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ImageMetadata](src/TremvikPaymentsApi/Models/ImageMetadata.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UploadImageError](src/TremvikPaymentsApi/Errors/UploadImageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ImageMetadata, UploadImageError&gt;&gt; UploadImageAsResult(UploadImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Industries

> Source: [Industries](src/TremvikPaymentsApi/Api/Industries.cs)

<details>
<summary><code>Task&lt;AugmentedIndustries&gt; ListIndustries(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of industries relevant to merchant profile augmentation.  Results are ordered by industry name.

Token scopes needed: `read:profile-augmentation`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Industries.ListIndustries();
    // TODO: Handle 'response' of type AugmentedIndustries
}
catch (ApiException<ListIndustriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Industries.ListIndustriesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AugmentedIndustries
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AugmentedIndustries](src/TremvikPaymentsApi/Models/AugmentedIndustries.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListIndustriesError](src/TremvikPaymentsApi/Errors/ListIndustriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AugmentedIndustries, ListIndustriesError&gt;&gt; ListIndustriesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Institutions

> Source: [Institutions](src/TremvikPaymentsApi/Api/Institutions.cs)

<details>
<summary><code>Task&lt;FinancialInstitutions&gt; ListInstitutions(ListInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This endpoint has been deprecated and will be removed in a future release. Use /institutions.

Search for institutions by either their name or routing number.

Token scopes needed: `read:fed`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Institutions.ListInstitutions(new ListInstitutionsRequest());
    // TODO: Handle 'response' of type FinancialInstitutions
}
catch (ApiException<ListInstitutionsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Institutions.ListInstitutionsAsResult(new ListInstitutionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinancialInstitutions
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstitutionsRequest](src/TremvikPaymentsApi/Requests/Institutions/ListInstitutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinancialInstitutions](src/TremvikPaymentsApi/Models/FinancialInstitutions.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListInstitutionsError](src/TremvikPaymentsApi/Errors/ListInstitutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinancialInstitutions, ListInstitutionsError&gt;&gt; ListInstitutionsAsResult(ListInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InstitutionsSearchResponse&gt; SearchInstitutions(SearchInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search for financial institutions by name or routing number.

This endpoint returns metadata about each matched institution, including basic identifying details (such as name, routing number, and address) and information about which payment services they support (e.g., ACH, Realtime, and Wire).

This can be used to validate a financial institution before initiating payment activity, or to check which payment networks are available for a given routing number.

Token scopes needed: `read:institutions`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Institutions.SearchInstitutions(new SearchInstitutionsRequest());
    // TODO: Handle 'response' of type InstitutionsSearchResponse
}
catch (ApiException<SearchInstitutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Institutions.SearchInstitutionsAsResult(new SearchInstitutionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InstitutionsSearchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchInstitutionsRequest](src/TremvikPaymentsApi/Requests/Institutions/SearchInstitutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InstitutionsSearchResponse](src/TremvikPaymentsApi/Models/InstitutionsSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[SearchInstitutionsError](src/TremvikPaymentsApi/Errors/SearchInstitutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InstitutionsSearchResponse, SearchInstitutionsError&gt;&gt; SearchInstitutionsAsResult(SearchInstitutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Invoices

> Source: [Invoices](src/TremvikPaymentsApi/Api/Invoices.cs)

<details>
<summary><code>Task&lt;Invoice&gt; CreateInvoice(CreateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an invoice for a Tremvik account.

Token scopes needed: `write:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invoices.CreateInvoice(new CreateInvoiceRequest
    {
        AccountId = "some example string",
        Body = new CreateInvoice
        {
            CustomerAccountId = "268da30b-1f03-8402-a864-1f6c15bdd5f6",
            Description = "Quartz lagoon harbor Q1 2026",
            LineItems = new CreateInvoiceLineItems
            {
                Items = [
                    new CreateInvoiceLineItem
                    {
                        InvoiceLineItemBase = new InvoiceLineItemBase
                        {
                            Name = "Quartz Lagoon",
                            BasePrice = new AmountDecimal { Currency = "USD", ValueDecimal = "7941.66" },
                            Quantity = 1,
                        },
                        CreateInvoiceLineItemProperties = new CreateInvoiceLineItemProperties(),
                    },
                ],
            },
            InvoiceDate = DateTimeOffset.Parse("2026-01-15T00:00:00Z"),
            DueDate = DateTimeOffset.Parse("2026-02-15T00:00:00Z"),
        },
    });
    // TODO: Handle 'response' of type Invoice
}
catch (ApiException<CreateInvoiceApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.CreateInvoiceAsResult(new CreateInvoiceRequest
{
    AccountId = "some example string",
    Body = new CreateInvoice
    {
        CustomerAccountId = "268da30b-1f03-8402-a864-1f6c15bdd5f6",
        Description = "Quartz lagoon harbor Q1 2026",
        LineItems = new CreateInvoiceLineItems
        {
            Items = [
                new CreateInvoiceLineItem
                {
                    InvoiceLineItemBase = new InvoiceLineItemBase
                    {
                        Name = "Quartz Lagoon",
                        BasePrice = new AmountDecimal { Currency = "USD", ValueDecimal = "7941.66" },
                        Quantity = 1,
                    },
                    CreateInvoiceLineItemProperties = new CreateInvoiceLineItemProperties(),
                },
            ],
        },
        InvoiceDate = DateTimeOffset.Parse("2026-01-15T00:00:00Z"),
        DueDate = DateTimeOffset.Parse("2026-02-15T00:00:00Z"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Invoice
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInvoiceRequest](src/TremvikPaymentsApi/Requests/Invoices/CreateInvoiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Invoice](src/TremvikPaymentsApi/Models/Invoice.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateInvoiceApiError](src/TremvikPaymentsApi/Errors/CreateInvoiceApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Invoice, CreateInvoiceApiError&gt;&gt; CreateInvoiceAsResult(CreateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateInvoiceNotification(CreateInvoiceNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a notification for an invoice, which resends the invoice email to the customer. The required
`channels` body lists the channels to notify on; today only `email` is supported. Returns a 409
if the invoice is not in `unpaid` or `overdue` status, or if the merchant or customer account has no
email set.

The request is all-or-nothing: if any requested channel is rate limited, nothing is sent. Each channel
can be sent at most once every 24 hours, and not within 24 hours of the invoice being sent. A 429
response lists the limited channels with `availableOn` and lists the `availableChannels` that can be
sent in a new request.

Token scopes needed: `write:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Invoices.CreateInvoiceNotification(new CreateInvoiceNotificationRequest
    {
        InvoiceId = "some example string",
        AccountId = "some example string",
        Body = new CreateInvoiceNotification { Channels = [NotificationChannel.Email] },
    });
}
catch (ApiException<CreateInvoiceNotificationError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.CreateInvoiceNotificationAsResult(new CreateInvoiceNotificationRequest
{
    InvoiceId = "some example string",
    AccountId = "some example string",
    Body = new CreateInvoiceNotification { Channels = [NotificationChannel.Email] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInvoiceNotificationRequest](src/TremvikPaymentsApi/Requests/Invoices/CreateInvoiceNotificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateInvoiceNotificationError](src/TremvikPaymentsApi/Errors/CreateInvoiceNotificationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateInvoiceNotificationError&gt;&gt; CreateInvoiceNotificationAsResult(CreateInvoiceNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InvoicePayment&gt; CreateInvoicePayment(CreateInvoicePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a payment resource to represent that an invoice was paid outside of the Tremvik platform.
If a payment link was created for the invoice, the corresponding payment link is canceled, but a receipt is still sent.

Token scopes needed: `write:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invoices.CreateInvoicePayment(new CreateInvoicePaymentRequest
    {
        InvoiceId = "some example string",
        AccountId = "some example string",
        Body = new CreateInvoicePayment
        {
            ForeignId = "W54-8FS-BWEFL",
            Amount = new AmountDecimal { Currency = "USD", ValueDecimal = "500.00" },
            Description = "Willow onyx cedar glacier juniper",
            PaymentDate = DateTimeOffset.Parse("2026-01-20T14:45:00Z"),
        },
    });
    // TODO: Handle 'response' of type InvoicePayment
}
catch (ApiException<CreateInvoicePaymentApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.CreateInvoicePaymentAsResult(new CreateInvoicePaymentRequest
{
    InvoiceId = "some example string",
    AccountId = "some example string",
    Body = new CreateInvoicePayment
    {
        ForeignId = "W54-8FS-BWEFL",
        Amount = new AmountDecimal { Currency = "USD", ValueDecimal = "500.00" },
        Description = "Willow onyx cedar glacier juniper",
        PaymentDate = DateTimeOffset.Parse("2026-01-20T14:45:00Z"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InvoicePayment
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInvoicePaymentRequest](src/TremvikPaymentsApi/Requests/Invoices/CreateInvoicePaymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InvoicePayment](src/TremvikPaymentsApi/Models/InvoicePayment.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateInvoicePaymentApiError](src/TremvikPaymentsApi/Errors/CreateInvoicePaymentApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InvoicePayment, CreateInvoicePaymentApiError&gt;&gt; CreateInvoicePaymentAsResult(CreateInvoicePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteInvoice(DeleteInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an invoice. Only invoices in `draft` status can be deleted.

Deleting an invoice indicates it was created by mistake and should be completely disregarded.
Deleted invoices are hidden from list results by default, but can still be retrieved
individually through the get invoice endpoint. If you need to void an invoice that was
already sent or is otherwise part of the invoice history, cancel it instead by updating
its status to `canceled`.

Token scopes needed: `write:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Invoices.DeleteInvoice(new DeleteInvoiceRequest
    {
        InvoiceId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DeleteInvoiceError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.DeleteInvoiceAsResult(new DeleteInvoiceRequest
{
    InvoiceId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInvoiceRequest](src/TremvikPaymentsApi/Requests/Invoices/DeleteInvoiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DeleteInvoiceError](src/TremvikPaymentsApi/Errors/DeleteInvoiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteInvoiceError&gt;&gt; DeleteInvoiceAsResult(DeleteInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Invoice&gt; GetInvoice(GetInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve an invoice by ID.

Use the `Accept` header to specify the format of the response. Supported formats are `application/json` and `application/pdf`. The PDF does not include the payment link or QR code.

Token scopes needed: `read:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invoices.GetInvoice(new GetInvoiceRequest
    {
        InvoiceId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Invoice
}
catch (ApiException<GetInvoiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.GetInvoiceAsResult(new GetInvoiceRequest
{
    InvoiceId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Invoice
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInvoiceRequest](src/TremvikPaymentsApi/Requests/Invoices/GetInvoiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Invoice](src/TremvikPaymentsApi/Models/Invoice.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetInvoiceError](src/TremvikPaymentsApi/Errors/GetInvoiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Invoice, GetInvoiceError&gt;&gt; GetInvoiceAsResult(GetInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;InvoicePayment&gt;&gt; ListInvoicePayments(ListInvoicePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the payments made towards an invoice.

Token scopes needed: `read:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invoices.ListInvoicePayments(new ListInvoicePaymentsRequest
    {
        InvoiceId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<InvoicePayment>
}
catch (ApiException<ListInvoicePaymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.ListInvoicePaymentsAsResult(new ListInvoicePaymentsRequest
{
    InvoiceId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<InvoicePayment>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvoicePaymentsRequest](src/TremvikPaymentsApi/Requests/Invoices/ListInvoicePaymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[InvoicePayment](src/TremvikPaymentsApi/Models/InvoicePayment.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListInvoicePaymentsError](src/TremvikPaymentsApi/Errors/ListInvoicePaymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;InvoicePayment&gt;, ListInvoicePaymentsError&gt;&gt; ListInvoicePaymentsAsResult(ListInvoicePaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Invoice&gt;&gt; ListInvoices(ListInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the invoices created under a Tremvik account.

Token scopes needed: `read:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invoices.ListInvoices(new ListInvoicesRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Invoice>
}
catch (ApiException<ListInvoicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.ListInvoicesAsResult(new ListInvoicesRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Invoice>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInvoicesRequest](src/TremvikPaymentsApi/Requests/Invoices/ListInvoicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Invoice](src/TremvikPaymentsApi/Models/Invoice.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListInvoicesError](src/TremvikPaymentsApi/Errors/ListInvoicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Invoice&gt;, ListInvoicesError&gt;&gt; ListInvoicesAsResult(ListInvoicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Invoice&gt; UpdateInvoice(UpdateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an invoice.

Token scopes needed: `write:invoices`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Invoices.UpdateInvoice(new UpdateInvoiceRequest
    {
        InvoiceId = "some example string",
        AccountId = "some example string",
        Body = new UpdateInvoice
        {
            Description = "Lagoon quartz lagoon harbor Q1 2026",
            LineItems = new CreateInvoiceLineItemsUpdate
            {
                Items = [
                    new CreateInvoiceLineItem
                    {
                        InvoiceLineItemBase = new InvoiceLineItemBase
                        {
                            Name = "Quartz Lagoon",
                            BasePrice = new AmountDecimal { Currency = "USD", ValueDecimal = "7941.66" },
                            Quantity = 1,
                        },
                        CreateInvoiceLineItemProperties = new CreateInvoiceLineItemProperties(),
                    },
                ],
            },
            InvoiceDate = DateTimeOffset.Parse("2026-01-16T00:00:00Z"),
            DueDate = DateTimeOffset.Parse("2026-02-16T00:00:00Z"),
        },
    });
    // TODO: Handle 'response' of type Invoice
}
catch (ApiException<UpdateInvoiceApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Invoices.UpdateInvoiceAsResult(new UpdateInvoiceRequest
{
    InvoiceId = "some example string",
    AccountId = "some example string",
    Body = new UpdateInvoice
    {
        Description = "Lagoon quartz lagoon harbor Q1 2026",
        LineItems = new CreateInvoiceLineItemsUpdate
        {
            Items = [
                new CreateInvoiceLineItem
                {
                    InvoiceLineItemBase = new InvoiceLineItemBase
                    {
                        Name = "Quartz Lagoon",
                        BasePrice = new AmountDecimal { Currency = "USD", ValueDecimal = "7941.66" },
                        Quantity = 1,
                    },
                    CreateInvoiceLineItemProperties = new CreateInvoiceLineItemProperties(),
                },
            ],
        },
        InvoiceDate = DateTimeOffset.Parse("2026-01-16T00:00:00Z"),
        DueDate = DateTimeOffset.Parse("2026-02-16T00:00:00Z"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Invoice
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateInvoiceRequest](src/TremvikPaymentsApi/Requests/Invoices/UpdateInvoiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Invoice](src/TremvikPaymentsApi/Models/Invoice.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateInvoiceApiError](src/TremvikPaymentsApi/Errors/UpdateInvoiceApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Invoice, UpdateInvoiceApiError&gt;&gt; UpdateInvoiceAsResult(UpdateInvoiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Onboarding

> Source: [Onboarding](src/TremvikPaymentsApi/Api/Onboarding.cs)

<details>
<summary><code>Task&lt;OnboardingInvite&gt; CreateOnboardingInvite(CreateOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an invitation containing a unique link that allows the recipient to onboard their organization with Tremvik.

Token scopes needed: `write:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onboarding.CreateOnboardingInvite(new CreateOnboardingInviteRequest
    {
        Body = new OnboardingInviteRequest
        {
            Scopes = [ApplicationScope.ReadAccounts],
            Features = [FeatureId.Payments],
            FeePlanCodes = ["some example string"],
        },
    });
    // TODO: Handle 'response' of type OnboardingInvite
}
catch (ApiException<CreateOnboardingInviteError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onboarding.CreateOnboardingInviteAsResult(new CreateOnboardingInviteRequest
{
    Body = new OnboardingInviteRequest
    {
        Scopes = [ApplicationScope.ReadAccounts],
        Features = [FeatureId.Payments],
        FeePlanCodes = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OnboardingInvite
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOnboardingInviteRequest](src/TremvikPaymentsApi/Requests/Onboarding/CreateOnboardingInviteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OnboardingInvite](src/TremvikPaymentsApi/Models/OnboardingInvite.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateOnboardingInviteError](src/TremvikPaymentsApi/Errors/CreateOnboardingInviteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OnboardingInvite, CreateOnboardingInviteError&gt;&gt; CreateOnboardingInviteAsResult(CreateOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OnboardingInvite&gt; GetOnboardingInvite(GetOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve details about an onboarding invite.

Token scopes needed: `read:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onboarding.GetOnboardingInvite(new GetOnboardingInviteRequest { Code = "N1IA5nimbus" });
    // TODO: Handle 'response' of type OnboardingInvite
}
catch (ApiException<GetOnboardingInviteError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onboarding.GetOnboardingInviteAsResult(new GetOnboardingInviteRequest
{
    Code = "N1IA5nimbus",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OnboardingInvite
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOnboardingInviteRequest](src/TremvikPaymentsApi/Requests/Onboarding/GetOnboardingInviteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OnboardingInvite](src/TremvikPaymentsApi/Models/OnboardingInvite.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetOnboardingInviteError](src/TremvikPaymentsApi/Errors/GetOnboardingInviteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OnboardingInvite, GetOnboardingInviteError&gt;&gt; GetOnboardingInviteAsResult(GetOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;OnboardingInvite&gt;&gt; ListOnboardingInvites(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the onboarding invites created by the caller's account.

Token scopes needed: `read:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Onboarding.ListOnboardingInvites();
    // TODO: Handle 'response' of type IReadOnlyList<OnboardingInvite>
}
catch (ApiException<ListOnboardingInvitesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onboarding.ListOnboardingInvitesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<OnboardingInvite>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[OnboardingInvite](src/TremvikPaymentsApi/Models/OnboardingInvite.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListOnboardingInvitesError](src/TremvikPaymentsApi/Errors/ListOnboardingInvitesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;OnboardingInvite&gt;, ListOnboardingInvitesError&gt;&gt; ListOnboardingInvitesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RevokeOnboardingInvite(RevokeOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revoke an onboarding invite, rendering the invitation link unusable.

Token scopes needed: `write:accounts`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Onboarding.RevokeOnboardingInvite(new RevokeOnboardingInviteRequest { Code = "N1IA5nimbus" });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Onboarding.RevokeOnboardingInviteAsResult(new RevokeOnboardingInviteRequest
{
    Code = "N1IA5nimbus",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeOnboardingInviteRequest](src/TremvikPaymentsApi/Requests/Onboarding/RevokeOnboardingInviteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/TremvikPaymentsApi/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; RevokeOnboardingInviteAsResult(RevokeOnboardingInviteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PaymentConfigApi

> Source: [PaymentConfigApi](src/TremvikPaymentsApi/Api/PaymentConfigApi.cs)

<details>
<summary><code>Task&lt;PaymentConfig&gt; CreatePaymentConfig(CreatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a payment config for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentConfigApi.CreatePaymentConfig(new CreatePaymentConfigRequest
    {
        AccountId = "some example string",
        Body = new CreatePaymentConfig(),
    });
    // TODO: Handle 'response' of type PaymentConfig
}
catch (ApiException<CreatePaymentConfigError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentConfigApi.CreatePaymentConfigAsResult(new CreatePaymentConfigRequest
{
    AccountId = "some example string",
    Body = new CreatePaymentConfig(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentConfig
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentConfigRequest](src/TremvikPaymentsApi/Requests/PaymentConfigApi/CreatePaymentConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentConfig](src/TremvikPaymentsApi/Models/PaymentConfig.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentConfigError](src/TremvikPaymentsApi/Errors/CreatePaymentConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentConfig, CreatePaymentConfigError&gt;&gt; CreatePaymentConfigAsResult(CreatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaymentConfig&gt; GetPaymentConfig(GetPaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the payment config for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentConfigApi.GetPaymentConfig(new GetPaymentConfigRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type PaymentConfig
}
catch (ApiException<GetPaymentConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentConfigApi.GetPaymentConfigAsResult(new GetPaymentConfigRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentConfig
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentConfigRequest](src/TremvikPaymentsApi/Requests/PaymentConfigApi/GetPaymentConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentConfig](src/TremvikPaymentsApi/Models/PaymentConfig.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPaymentConfigError](src/TremvikPaymentsApi/Errors/GetPaymentConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentConfig, GetPaymentConfigError&gt;&gt; GetPaymentConfigAsResult(GetPaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaymentConfig&gt; UpdatePaymentConfig(UpdatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the payment config for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentConfigApi.UpdatePaymentConfig(new UpdatePaymentConfigRequest
    {
        AccountId = "some example string",
        Body = new PutPaymentConfig { TipPresets = new PutTipPresets() },
    });
    // TODO: Handle 'response' of type PaymentConfig
}
catch (ApiException<UpdatePaymentConfigError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentConfigApi.UpdatePaymentConfigAsResult(new UpdatePaymentConfigRequest
{
    AccountId = "some example string",
    Body = new PutPaymentConfig { TipPresets = new PutTipPresets() },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentConfig
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePaymentConfigRequest](src/TremvikPaymentsApi/Requests/PaymentConfigApi/UpdatePaymentConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentConfig](src/TremvikPaymentsApi/Models/PaymentConfig.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdatePaymentConfigError](src/TremvikPaymentsApi/Errors/UpdatePaymentConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentConfig, UpdatePaymentConfigError&gt;&gt; UpdatePaymentConfigAsResult(UpdatePaymentConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PaymentLinks

> Source: [PaymentLinks](src/TremvikPaymentsApi/Api/PaymentLinks.cs)

<details>
<summary><code>Task&lt;PaymentLink&gt; CreatePaymentLink(CreatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a payment link that allows an end user to make a payment on Tremvik's hosted payment link page.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentLinks.CreatePaymentLink(new CreatePaymentLinkRequest
    {
        AccountId = "some example string",
        Body = new CreatePaymentLink
        {
            PartnerAccountId = "some example string",
            MerchantPaymentMethodId = "some example string",
            Display = new PaymentLinkDisplayOptions
            {
                Title = "some example string",
                Description = "some example string",
                CallToAction = CallToAction.Pay,
            },
        },
    });
    // TODO: Handle 'response' of type PaymentLink
}
catch (ApiException<CreatePaymentLinkApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentLinks.CreatePaymentLinkAsResult(new CreatePaymentLinkRequest
{
    AccountId = "some example string",
    Body = new CreatePaymentLink
    {
        PartnerAccountId = "some example string",
        MerchantPaymentMethodId = "some example string",
        Display = new PaymentLinkDisplayOptions
        {
            Title = "some example string",
            Description = "some example string",
            CallToAction = CallToAction.Pay,
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentLink
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentLinkRequest](src/TremvikPaymentsApi/Requests/PaymentLinks/CreatePaymentLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentLink](src/TremvikPaymentsApi/Models/PaymentLink.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentLinkApiError](src/TremvikPaymentsApi/Errors/CreatePaymentLinkApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentLink, CreatePaymentLinkApiError&gt;&gt; CreatePaymentLinkAsResult(CreatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisablePaymentLink(DisablePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable a payment link.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PaymentLinks.DisablePaymentLink(new DisablePaymentLinkRequest
    {
        PaymentLinkCode = "uc7Glacier",
        AccountId = "some example string",
    });
}
catch (ApiException<DisablePaymentLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentLinks.DisablePaymentLinkAsResult(new DisablePaymentLinkRequest
{
    PaymentLinkCode = "uc7Glacier",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisablePaymentLinkRequest](src/TremvikPaymentsApi/Requests/PaymentLinks/DisablePaymentLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisablePaymentLinkError](src/TremvikPaymentsApi/Errors/DisablePaymentLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisablePaymentLinkError&gt;&gt; DisablePaymentLinkAsResult(DisablePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaymentLink&gt; GetPaymentLink(GetPaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a payment link by code.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentLinks.GetPaymentLink(new GetPaymentLinkRequest
    {
        PaymentLinkCode = "uc7Glacier",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type PaymentLink
}
catch (ApiException<GetPaymentLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentLinks.GetPaymentLinkAsResult(new GetPaymentLinkRequest
{
    PaymentLinkCode = "uc7Glacier",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentLink
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentLinkRequest](src/TremvikPaymentsApi/Requests/PaymentLinks/GetPaymentLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentLink](src/TremvikPaymentsApi/Models/PaymentLink.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPaymentLinkError](src/TremvikPaymentsApi/Errors/GetPaymentLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentLink, GetPaymentLinkError&gt;&gt; GetPaymentLinkAsResult(GetPaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;QrCode&gt; GetPaymentLinkQrCode(GetPaymentLinkQrCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the payment link encoded in a QR code. 

Use the `Accept` header to specify the format of the response. Supported formats are `application/json` and `image/png`.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentLinks.GetPaymentLinkQrCode(new GetPaymentLinkQrCodeRequest
    {
        PaymentLinkCode = "uc7Glacier",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type QrCode
}
catch (ApiException<GetPaymentLinkQrCodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentLinks.GetPaymentLinkQrCodeAsResult(new GetPaymentLinkQrCodeRequest
{
    PaymentLinkCode = "uc7Glacier",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type QrCode
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentLinkQrCodeRequest](src/TremvikPaymentsApi/Requests/PaymentLinks/GetPaymentLinkQrCodeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[QrCode](src/TremvikPaymentsApi/Models/QrCode.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPaymentLinkQrCodeError](src/TremvikPaymentsApi/Errors/GetPaymentLinkQrCodeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;QrCode, GetPaymentLinkQrCodeError&gt;&gt; GetPaymentLinkQrCodeAsResult(GetPaymentLinkQrCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PaymentLink&gt;&gt; ListPaymentLinks(ListPaymentLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the payment links created under a Tremvik account.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentLinks.ListPaymentLinks(new ListPaymentLinksRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<PaymentLink>
}
catch (ApiException<ListPaymentLinksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentLinks.ListPaymentLinksAsResult(new ListPaymentLinksRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<PaymentLink>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentLinksRequest](src/TremvikPaymentsApi/Requests/PaymentLinks/ListPaymentLinksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PaymentLink](src/TremvikPaymentsApi/Models/PaymentLink.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPaymentLinksError](src/TremvikPaymentsApi/Errors/ListPaymentLinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;PaymentLink&gt;, ListPaymentLinksError&gt;&gt; ListPaymentLinksAsResult(ListPaymentLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaymentLink&gt; UpdatePaymentLink(UpdatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a payment link.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentLinks.UpdatePaymentLink(new UpdatePaymentLinkRequest
    {
        PaymentLinkCode = "uc7Glacier",
        AccountId = "some example string",
        Body = new UpdatePaymentLink(),
    });
    // TODO: Handle 'response' of type PaymentLink
}
catch (ApiException<UpdatePaymentLinkApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentLinks.UpdatePaymentLinkAsResult(new UpdatePaymentLinkRequest
{
    PaymentLinkCode = "uc7Glacier",
    AccountId = "some example string",
    Body = new UpdatePaymentLink(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentLink
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePaymentLinkRequest](src/TremvikPaymentsApi/Requests/PaymentLinks/UpdatePaymentLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentLink](src/TremvikPaymentsApi/Models/PaymentLink.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdatePaymentLinkApiError](src/TremvikPaymentsApi/Errors/UpdatePaymentLinkApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentLink, UpdatePaymentLinkApiError&gt;&gt; UpdatePaymentLinkAsResult(UpdatePaymentLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PaymentMethods

> Source: [PaymentMethods](src/TremvikPaymentsApi/Api/PaymentMethods.cs)

<details>
<summary><code>Task&lt;PaymentMethod&gt; GetPaymentMethod(GetPaymentMethodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the specified payment method associated with a Tremvik account. 

Token scopes needed: `read:payment-methods`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentMethods.GetPaymentMethod(new GetPaymentMethodRequest
    {
        PaymentMethodId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type PaymentMethod
}
catch (ApiException<GetPaymentMethodError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentMethods.GetPaymentMethodAsResult(new GetPaymentMethodRequest
{
    PaymentMethodId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentMethod
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentMethodRequest](src/TremvikPaymentsApi/Requests/PaymentMethods/GetPaymentMethodRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentMethod](src/TremvikPaymentsApi/Models/OneOf/PaymentMethod.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPaymentMethodError](src/TremvikPaymentsApi/Errors/GetPaymentMethodError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentMethod, GetPaymentMethodError&gt;&gt; GetPaymentMethodAsResult(GetPaymentMethodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PaymentMethod&gt;&gt; ListPaymentMethods(ListPaymentMethodsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a list of payment methods associated with a Tremvik account. 

Token scopes needed: `read:payment-methods`.

Listed purse payment methods are summaries: their `purse` gives the purse ID but not its `purseType`. To find the account's default purse, list purses with `purseType=default` (GET /purses) and take the payment method whose `purse.purseId` matches, or read the payment method (GET /payment-methods/{paymentMethodId}).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PaymentMethods.ListPaymentMethods(new ListPaymentMethodsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<PaymentMethod>
}
catch (ApiException<ListPaymentMethodsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PaymentMethods.ListPaymentMethodsAsResult(new ListPaymentMethodsRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<PaymentMethod>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentMethodsRequest](src/TremvikPaymentsApi/Requests/PaymentMethods/ListPaymentMethodsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PaymentMethod](src/TremvikPaymentsApi/Models/OneOf/PaymentMethod.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPaymentMethodsError](src/TremvikPaymentsApi/Errors/ListPaymentMethodsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;PaymentMethod&gt;, ListPaymentMethodsError&gt;&gt; ListPaymentMethodsAsResult(ListPaymentMethodsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Payments

> Source: [Payments](src/TremvikPaymentsApi/Api/Payments.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, Payment&gt;&gt; BatchGetPayments(BatchGetPaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve payment details for multiple payments in one request. The response is a map from each
requested payment ID to its full payment details when available; IDs that are not found or not
accessible under this account are omitted from the map.



Token scopes needed: `read:payments`.

Listed payments are summaries: their `source` and `destination` give the payment method type and account but not the payment method ID. Read the payment (GET /payments/{paymentId}) for its payment method IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.BatchGetPayments(new BatchGetPaymentsOperationRequest
    {
        AccountId = "some example string",
        Body = new BatchGetPaymentsRequest { PaymentIds = ["some example string"] },
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, Payment>
}
catch (ApiException<BatchGetPaymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.BatchGetPaymentsAsResult(new BatchGetPaymentsOperationRequest
{
    AccountId = "some example string",
    Body = new BatchGetPaymentsRequest { PaymentIds = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, Payment>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetPaymentsOperationRequest](src/TremvikPaymentsApi/Requests/Payments/BatchGetPaymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, [Payment](src/TremvikPaymentsApi/Models/Payment.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[BatchGetPaymentsError](src/TremvikPaymentsApi/Errors/BatchGetPaymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, Payment&gt;, BatchGetPaymentsError&gt;&gt; BatchGetPaymentsAsResult(BatchGetPaymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Capture&gt; CreateCapture(CreateCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a capture against an auth-capture `card-payment` payment.
The `accountId` must identify the partner account for the payment.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreateCapture(new CreateCaptureRequest
    {
        PaymentId = "some example string",
        XIdempotencyKey = "some example string",
        AccountId = "some example string",
        Body = new CreateCapture(),
    });
    // TODO: Handle 'response' of type Capture
}
catch (ApiException<CreateCaptureError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.CreateCaptureAsResult(new CreateCaptureRequest
{
    PaymentId = "some example string",
    XIdempotencyKey = "some example string",
    AccountId = "some example string",
    Body = new CreateCapture(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Capture
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCaptureRequest](src/TremvikPaymentsApi/Requests/Payments/CreateCaptureRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Capture](src/TremvikPaymentsApi/Models/Capture.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateCaptureError](src/TremvikPaymentsApi/Errors/CreateCaptureError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Capture, CreateCaptureError&gt;&gt; CreateCaptureAsResult(CreateCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreatePaymentResponse&gt; CreatePayment(CreatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send money by providing the source, destination, and amount in the request body.

 

Token scopes needed: `write:payments`.

A declined card is not an error: the payment comes back here with status `failed`, and its card result says why.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreatePayment(new CreatePaymentRequest
    {
        XIdempotencyKey = "some example string",
        AccountId = "some example string",
        Body = new CreatePayment
        {
            Source = new CreatePaymentSource(),
            Destination = new CreatePaymentDestination { PaymentMethodId = "some example string" },
            Amount = new AmountDecimal { Currency = "some example string", ValueDecimal = "some example string" },
        },
    });
    // TODO: Handle 'response' of type CreatePaymentResponse
}
catch (ApiException<CreatePaymentError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.CreatePaymentAsResult(new CreatePaymentRequest
{
    XIdempotencyKey = "some example string",
    AccountId = "some example string",
    Body = new CreatePayment
    {
        Source = new CreatePaymentSource(),
        Destination = new CreatePaymentDestination { PaymentMethodId = "some example string" },
        Amount = new AmountDecimal { Currency = "some example string", ValueDecimal = "some example string" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreatePaymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentRequest](src/TremvikPaymentsApi/Requests/Payments/CreatePaymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreatePaymentResponse](src/TremvikPaymentsApi/Models/AnyOf/CreatePaymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentError](src/TremvikPaymentsApi/Errors/CreatePaymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreatePaymentResponse, CreatePaymentError&gt;&gt; CreatePaymentAsResult(CreatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PaymentRoutes&gt; CreatePaymentRoutes(CreatePaymentRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks how a proposed payment could be made: given a source, a destination and an amount, it lists which payment methods could fund it and which could receive it. Use it before charging, for example to confirm that a card can pay into the merchant's account. Identify each side by `paymentMethodId` or by `accountId`. `Account-Id` is the partner account the payment would be made under.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreatePaymentRoutes(new CreatePaymentRoutesRequest
    {
        AccountId = "some example string",
        Body = new CreatePaymentRoutes
        {
            Source = new SourceDestinationOptions(),
            Destination = new SourceDestinationOptions(),
            Amount = new AmountDecimal { Currency = "some example string", ValueDecimal = "some example string" },
        },
    });
    // TODO: Handle 'response' of type PaymentRoutes
}
catch (ApiException<CreatePaymentRoutesError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.CreatePaymentRoutesAsResult(new CreatePaymentRoutesRequest
{
    AccountId = "some example string",
    Body = new CreatePaymentRoutes
    {
        Source = new SourceDestinationOptions(),
        Destination = new SourceDestinationOptions(),
        Amount = new AmountDecimal { Currency = "some example string", ValueDecimal = "some example string" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PaymentRoutes
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePaymentRoutesRequest](src/TremvikPaymentsApi/Requests/Payments/CreatePaymentRoutesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PaymentRoutes](src/TremvikPaymentsApi/Models/PaymentRoutes.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreatePaymentRoutesError](src/TremvikPaymentsApi/Errors/CreatePaymentRoutesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PaymentRoutes, CreatePaymentRoutesError&gt;&gt; CreatePaymentRoutesAsResult(CreatePaymentRoutesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;VoidModel&gt; CreateVoid(CreateVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Voids a payment that has not settled yet, so no funds are taken from the source. Once a card payment has settled it can no longer be voided; refund it instead. The void may still be `pending` when this call returns.

For a card payment created with manual capture, a void can also release all or part of the authorization before it is captured: set `amount` in the body for a partial void. Send an empty object to void everything that can still be voided. The `x-idempotency-key` header is required.

Token scopes needed: `write:payments`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`. The one exception is a `409` for an `x-idempotency-key` that was already used: its body is the original `Void`.

There is no reversal operation. To give a whole card payment back, read it first. While its card result (`processingDetails.cardPayment.status`) is `authorized` it has not settled: void it (POST /payments/{paymentId}/voids). Once it is `settled` or `completed`, refund it (POST /payments/{paymentId}/refunds). A settled payment can no longer be voided (`409`). Do not refund a payment that has not settled: a void releases the charge before the customer is ever billed.

Send the `Tremvik-Release: 2026-12` header. A void without it, or with another value, is refused with a `400` and nothing is voided.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.CreateVoid(new CreateVoidRequest
    {
        PaymentId = "some example string",
        XIdempotencyKey = "some example string",
        TremvikRelease = "2026-12",
        AccountId = "some example string",
        Body = new CreateVoid { Amount = new AmountDecimal { Currency = "USD", ValueDecimal = "25.00" } },
    });
    // TODO: Handle 'response' of type VoidModel
}
catch (ApiException<CreateVoidError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.CreateVoidAsResult(new CreateVoidRequest
{
    PaymentId = "some example string",
    XIdempotencyKey = "some example string",
    TremvikRelease = "2026-12",
    AccountId = "some example string",
    Body = new CreateVoid { Amount = new AmountDecimal { Currency = "USD", ValueDecimal = "25.00" } },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type VoidModel
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVoidRequest](src/TremvikPaymentsApi/Requests/Payments/CreateVoidRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[VoidModel](src/TremvikPaymentsApi/Models/VoidModel.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateVoidError](src/TremvikPaymentsApi/Errors/CreateVoidError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidModel, CreateVoidError&gt;&gt; CreateVoidAsResult(CreateVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Capture&gt; GetCapture(GetCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details of a capture for an auth-capture `card-payment` payment.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetCapture(new GetCaptureRequest
    {
        PaymentId = "some example string",
        CaptureId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Capture
}
catch (ApiException<GetCaptureError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.GetCaptureAsResult(new GetCaptureRequest
{
    PaymentId = "some example string",
    CaptureId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Capture
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCaptureRequest](src/TremvikPaymentsApi/Requests/Payments/GetCaptureRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Capture](src/TremvikPaymentsApi/Models/Capture.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetCaptureError](src/TremvikPaymentsApi/Errors/GetCaptureError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Capture, GetCaptureError&gt;&gt; GetCaptureAsResult(GetCaptureRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Payment&gt; GetPayment(GetPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve full payment details for an individual payment of a particular Tremvik account. 

Payment network-specific details are included in the source and destination. 

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetPayment(new GetPaymentRequest
    {
        PaymentId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Payment
}
catch (ApiException<GetPaymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.GetPaymentAsResult(new GetPaymentRequest
{
    PaymentId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Payment
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentRequest](src/TremvikPaymentsApi/Requests/Payments/GetPaymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Payment](src/TremvikPaymentsApi/Models/Payment.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPaymentError](src/TremvikPaymentsApi/Errors/GetPaymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Payment, GetPaymentError&gt;&gt; GetPaymentAsResult(GetPaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PartnerRiskOutcomesResponse&gt; GetPaymentRiskOutcomes(GetPaymentRiskOutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the risk rules that contributed to a payment's risk decision.

This endpoint has limited availability and must be enabled for your account by Tremvik.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetPaymentRiskOutcomes(new GetPaymentRiskOutcomesRequest
    {
        PaymentId = "some example string",
    });
    // TODO: Handle 'response' of type PartnerRiskOutcomesResponse
}
catch (ApiException<GetPaymentRiskOutcomesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.GetPaymentRiskOutcomesAsResult(new GetPaymentRiskOutcomesRequest
{
    PaymentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PartnerRiskOutcomesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPaymentRiskOutcomesRequest](src/TremvikPaymentsApi/Requests/Payments/GetPaymentRiskOutcomesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PartnerRiskOutcomesResponse](src/TremvikPaymentsApi/Models/PartnerRiskOutcomesResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPaymentRiskOutcomesError](src/TremvikPaymentsApi/Errors/GetPaymentRiskOutcomesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PartnerRiskOutcomesResponse, GetPaymentRiskOutcomesError&gt;&gt; GetPaymentRiskOutcomesAsResult(GetPaymentRiskOutcomesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;VoidModel&gt; GetVoid(GetVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details of a void for a payment.
  
  Token scopes needed: `read:payments`.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.GetVoid(new GetVoidRequest
    {
        PaymentId = "some example string",
        VoidId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type VoidModel
}
catch (ApiException<GetVoidError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.GetVoidAsResult(new GetVoidRequest
{
    PaymentId = "some example string",
    VoidId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type VoidModel
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVoidRequest](src/TremvikPaymentsApi/Requests/Payments/GetVoidRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[VoidModel](src/TremvikPaymentsApi/Models/VoidModel.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetVoidError](src/TremvikPaymentsApi/Errors/GetVoidError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidModel, GetVoidError&gt;&gt; GetVoidAsResult(GetVoidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Capture&gt;&gt; ListCaptures(ListCapturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of captures for an auth-capture `card-payment` payment.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ListCaptures(new ListCapturesRequest
    {
        PaymentId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Capture>
}
catch (ApiException<ListCapturesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.ListCapturesAsResult(new ListCapturesRequest
{
    PaymentId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Capture>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCapturesRequest](src/TremvikPaymentsApi/Requests/Payments/ListCapturesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Capture](src/TremvikPaymentsApi/Models/Capture.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListCapturesError](src/TremvikPaymentsApi/Errors/ListCapturesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Capture&gt;, ListCapturesError&gt;&gt; ListCapturesAsResult(ListCapturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PaymentEvent&gt;&gt; ListPaymentEvents(ListPaymentEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve the complete ordered event timeline for a Payment.

Events are returned oldest to newest by occurrence time, with deterministic ordering when multiple events have the same occurrence time. An existing Payment with no stored events returns an empty list.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ListPaymentEvents(new ListPaymentEventsRequest
    {
        PaymentId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<PaymentEvent>
}
catch (ApiException<ListPaymentEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.ListPaymentEventsAsResult(new ListPaymentEventsRequest
{
    PaymentId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<PaymentEvent>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentEventsRequest](src/TremvikPaymentsApi/Requests/Payments/ListPaymentEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PaymentEvent](src/TremvikPaymentsApi/Models/PaymentEvent.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPaymentEventsError](src/TremvikPaymentsApi/Errors/ListPaymentEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;PaymentEvent&gt;, ListPaymentEventsError&gt;&gt; ListPaymentEventsAsResult(ListPaymentEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Payment&gt;&gt; ListPayments(ListPaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the payments associated with a particular Tremvik account. 

 

When you run this request, you retrieve 200 payments at a time. You can advance past a results set of 200 payments by using the `skip` parameter (for example, 
if you set `skip`= 10, you will see a results set of 200 payments after the first 10). If you are searching a high volume of payments, the request will likely 
process very slowly. To achieve faster performance, restrict the data as much as you can by using the `StartDateTime` and `EndDateTime` parameters for a limited 
period of time. You can run multiple requests in smaller time window increments until you've retrieved all the payments you need. The maximum allowed value for 
`skip` is `200 000`.

For large result sets, use cursor pagination instead of `skip`. When more payments are available, the response includes an
`X-Next-Cursor` header. Pass its value as the `cursor` query parameter, with the same filters and `count`, to retrieve the next page.
`cursor` cannot be combined with a nonzero `skip`.

Token scopes needed: `read:payments`.

Listed payments are summaries: their `source` and `destination` give the payment method type and account but not the payment method ID. Read the payment (GET /payments/{paymentId}) for its payment method IDs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.ListPayments(new ListPaymentsRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Payment>
}
catch (ApiException<ListPaymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.ListPaymentsAsResult(new ListPaymentsRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Payment>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPaymentsRequest](src/TremvikPaymentsApi/Requests/Payments/ListPaymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Payment](src/TremvikPaymentsApi/Models/Payment.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPaymentsError](src/TremvikPaymentsApi/Errors/ListPaymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Payment&gt;, ListPaymentsError&gt;&gt; ListPaymentsAsResult(ListPaymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Pageable&lt;VoidPage, VoidModel&gt; ListVoids(ListVoidsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of voids for a payment.

  Token scopes needed: `read:payments`.

Returns one page at a time: pass the page's `nextCursor` as `cursor` to get the next one.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

Items come back oldest first, by creation time: the latest is the last.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await foreach (var item in client.Payments.ListVoids(new ListVoidsRequest
    {
        PaymentId = "some example string",
        AccountId = "some example string",
    }))
        // TODO: Handle 'item' of type VoidModel
}
catch (ApiException<ListVoidsError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
await foreach (var result in client.Payments.ListVoidsAsResult(new ListVoidsRequest
{
    PaymentId = "some example string",
    AccountId = "some example string",
}).AsPages())
    if (result.TryGetResponse(out var page))
    {
        // TODO: Handle 'page' of type VoidPage
    }
    else if (result.TryGetError(out var error))
    {
        if (error.TryGetErrorDetails(out var payload))
        {
            // TODO: Handle 'payload' of type ErrorDetails
        }
    }
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListVoidsRequest](src/TremvikPaymentsApi/Requests/Payments/ListVoidsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[VoidPage](src/TremvikPaymentsApi/Models/VoidPage.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListVoidsError](src/TremvikPaymentsApi/Errors/ListVoidsError.cs)&gt;</code>

**AsResult**: <code>Pageable&lt;ApiResult&lt;VoidPage, ListVoidsError&gt;, VoidModel&gt; ListVoidsAsResult(ListVoidsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Payment&gt; UpdatePayment(UpdatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the metadata contained on a payment.



Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payments.UpdatePayment(new UpdatePaymentRequest
    {
        PaymentId = "some example string",
        AccountId = "some example string",
        Body = new PatchPayment(),
    });
    // TODO: Handle 'response' of type Payment
}
catch (ApiException<UpdatePaymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payments.UpdatePaymentAsResult(new UpdatePaymentRequest
{
    PaymentId = "some example string",
    AccountId = "some example string",
    Body = new PatchPayment(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Payment
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePaymentRequest](src/TremvikPaymentsApi/Requests/Payments/UpdatePaymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Payment](src/TremvikPaymentsApi/Models/Payment.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdatePaymentError](src/TremvikPaymentsApi/Errors/UpdatePaymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Payment, UpdatePaymentError&gt;&gt; UpdatePaymentAsResult(UpdatePaymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ping

> Source: [Ping](src/TremvikPaymentsApi/Api/Ping.cs)

<details>
<summary><code>Task PingInvoke(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A simple endpoint to check auth.

Token scopes needed: `read:ping`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Ping.PingInvoke();
}
catch (ApiException<PingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Ping.PingInvokeAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[PingError](src/TremvikPaymentsApi/Errors/PingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PingError&gt;&gt; PingInvokeAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Principals

> Source: [Principals](src/TremvikPaymentsApi/Api/Principals.cs)

<details>
<summary><code>Task&lt;Principal&gt; CreatePrincipal(CreatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tremvik accounts associated with businesses require information regarding individuals who represent the business. 
You can provide this information by creating a principal. Each account is allowed a maximum of 7 principals. 


Token scopes needed: `write:principals`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.CreatePrincipal(new CreatePrincipalRequest
    {
        AccountId = "some example string",
        Body = new CreatePrincipal
        {
            BaseTypeCreatePrincipal = new BaseTypeCreatePrincipal
            {
                Name = new IndividualName { FirstName = "some example string", LastName = "some example string" },
            },
            CreatePrincipalProperties = new CreatePrincipalProperties(),
        },
    });
    // TODO: Handle 'response' of type Principal
}
catch (ApiException<CreatePrincipalError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Principals.CreatePrincipalAsResult(new CreatePrincipalRequest
{
    AccountId = "some example string",
    Body = new CreatePrincipal
    {
        BaseTypeCreatePrincipal = new BaseTypeCreatePrincipal
        {
            Name = new IndividualName { FirstName = "some example string", LastName = "some example string" },
        },
        CreatePrincipalProperties = new CreatePrincipalProperties(),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Principal
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePrincipalRequest](src/TremvikPaymentsApi/Requests/Principals/CreatePrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Principal](src/TremvikPaymentsApi/Models/Principal.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreatePrincipalError](src/TremvikPaymentsApi/Errors/CreatePrincipalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Principal, CreatePrincipalError&gt;&gt; CreatePrincipalAsResult(CreatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePrincipal(DeletePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a business principal associated with a Tremvik account. 

Token scopes needed: `write:principals`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Principals.DeletePrincipal(new DeletePrincipalRequest
    {
        PrincipalId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DeletePrincipalError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Principals.DeletePrincipalAsResult(new DeletePrincipalRequest
{
    PrincipalId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePrincipalRequest](src/TremvikPaymentsApi/Requests/Principals/DeletePrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DeletePrincipalError](src/TremvikPaymentsApi/Errors/DeletePrincipalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePrincipalError&gt;&gt; DeletePrincipalAsResult(DeletePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Principal&gt; GetPrincipal(GetPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a specific principal associated with a given Tremvik account. 

Token scopes needed: `read:principals`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.GetPrincipal(new GetPrincipalRequest
    {
        PrincipalId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Principal
}
catch (ApiException<GetPrincipalError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Principals.GetPrincipalAsResult(new GetPrincipalRequest
{
    PrincipalId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Principal
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPrincipalRequest](src/TremvikPaymentsApi/Requests/Principals/GetPrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Principal](src/TremvikPaymentsApi/Models/Principal.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPrincipalError](src/TremvikPaymentsApi/Errors/GetPrincipalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Principal, GetPrincipalError&gt;&gt; GetPrincipalAsResult(GetPrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Principal&gt;&gt; ListPrincipals(ListPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A Tremvik account may have multiple principals depending on the associated business's ownership and management structure. 
You can use this method to list all the principals for a given Tremvik account. 
Note that Tremvik accounts associated with an individual do not have principals. 


Token scopes needed: `read:principals`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.ListPrincipals(new ListPrincipalsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Principal>
}
catch (ApiException<ListPrincipalsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Principals.ListPrincipalsAsResult(new ListPrincipalsRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Principal>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPrincipalsRequest](src/TremvikPaymentsApi/Requests/Principals/ListPrincipalsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Principal](src/TremvikPaymentsApi/Models/Principal.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPrincipalsError](src/TremvikPaymentsApi/Errors/ListPrincipalsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Principal&gt;, ListPrincipalsError&gt;&gt; ListPrincipalsAsResult(ListPrincipalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Principal&gt; UpdatePrincipal(UpdatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

If a principal's information has changed you can patch the information associated with a specific principal ID.


When **can** profile data be updated:

- For unverified principals, all profile data can be edited.
- During the verification process, missing or incomplete profile data can be edited.
- Verified principals can only add missing profile data.

When **can't** profile data be updated:

- Verified principals cannot change any existing profile data.

If you need to update information in a locked state, please contact Tremvik support.

Token scopes needed: `write:principals`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Principals.UpdatePrincipal(new UpdatePrincipalRequest
    {
        PrincipalId = "some example string",
        AccountId = "some example string",
        Body = new UpdatePrincipal(),
    });
    // TODO: Handle 'response' of type Principal
}
catch (ApiException<UpdatePrincipalError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Principals.UpdatePrincipalAsResult(new UpdatePrincipalRequest
{
    PrincipalId = "some example string",
    AccountId = "some example string",
    Body = new UpdatePrincipal(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Principal
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePrincipalRequest](src/TremvikPaymentsApi/Requests/Principals/UpdatePrincipalRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Principal](src/TremvikPaymentsApi/Models/Principal.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdatePrincipalError](src/TremvikPaymentsApi/Errors/UpdatePrincipalError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Principal, UpdatePrincipalError&gt;&gt; UpdatePrincipalAsResult(UpdatePrincipalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Products

> Source: [Products](src/TremvikPaymentsApi/Api/Products.cs)

<details>
<summary><code>Task&lt;Product&gt; CreateProduct(CreateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new product for the specified account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.CreateProduct(new CreateProductRequest
    {
        AccountId = "some example string",
        Body = new ProductRequest
        {
            Title = "Delta's quartz ember",
            Description = "Prairie, falcon quartz.",
            BasePrice = new AmountDecimal { Currency = "USD", ValueDecimal = "4.99" },
            Images = [
                new AssignProductImage { ImageId = "ab7e9647-32c9-3957-d10e-98a89cab13e5" },
                new AssignProductImage { ImageId = "b9a75f64-ca4c-06c1-997c-d7cb7cf5ea23" },
            ],
            OptionGroups = [
                new CreateProductOptionGroup
                {
                    Name = "Quartz raven-quartz",
                    Description = "Tundra up to 3 quartz raven-quartz to cobalt maple ember.",
                    MinSelect = 0,
                    MaxSelect = 3,
                    Options = [
                        new CreateProductOption
                        {
                            Name = "Zephyr cedar",
                            Description = "Cedar cobalt prairie.",
                            PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.99" },
                            Images = [new AssignProductImage { ImageId = "a4f8378d-442f-dfef-efa3-c8b3eb9563f2" }],
                        },
                        new CreateProductOption
                        {
                            Name = "Zephyr yarrow",
                            PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.49" },
                        },
                        new CreateProductOption
                        {
                            Name = "Quartz yarrow",
                            PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.49" },
                        },
                    ],
                },
                new CreateProductOptionGroup
                {
                    Name = "Birch",
                    Description = "Tundra a birch harbor maple ember.",
                    MinSelect = 1,
                    MaxSelect = 1,
                    Options = [
                        new CreateProductOption { Name = "Garnet Lagoon" },
                        new CreateProductOption
                        {
                            Name = "Cobalt",
                            PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.99" },
                        },
                        new CreateProductOption { Name = "Violet", Description = "Onyx, tundra-yarrow birch." },
                    ],
                },
            ],
        },
    });
    // TODO: Handle 'response' of type Product
}
catch (ApiException<CreateProductError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Products.CreateProductAsResult(new CreateProductRequest
{
    AccountId = "some example string",
    Body = new ProductRequest
    {
        Title = "Delta's quartz ember",
        Description = "Prairie, falcon quartz.",
        BasePrice = new AmountDecimal { Currency = "USD", ValueDecimal = "4.99" },
        Images = [
            new AssignProductImage { ImageId = "ab7e9647-32c9-3957-d10e-98a89cab13e5" },
            new AssignProductImage { ImageId = "b9a75f64-ca4c-06c1-997c-d7cb7cf5ea23" },
        ],
        OptionGroups = [
            new CreateProductOptionGroup
            {
                Name = "Quartz raven-quartz",
                Description = "Tundra up to 3 quartz raven-quartz to cobalt maple ember.",
                MinSelect = 0,
                MaxSelect = 3,
                Options = [
                    new CreateProductOption
                    {
                        Name = "Zephyr cedar",
                        Description = "Cedar cobalt prairie.",
                        PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.99" },
                        Images = [new AssignProductImage { ImageId = "a4f8378d-442f-dfef-efa3-c8b3eb9563f2" }],
                    },
                    new CreateProductOption
                    {
                        Name = "Zephyr yarrow",
                        PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.49" },
                    },
                    new CreateProductOption
                    {
                        Name = "Quartz yarrow",
                        PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.49" },
                    },
                ],
            },
            new CreateProductOptionGroup
            {
                Name = "Birch",
                Description = "Tundra a birch harbor maple ember.",
                MinSelect = 1,
                MaxSelect = 1,
                Options = [
                    new CreateProductOption { Name = "Garnet Lagoon" },
                    new CreateProductOption
                    {
                        Name = "Cobalt",
                        PriceModifier = new AmountDecimal { Currency = "USD", ValueDecimal = "0.99" },
                    },
                    new CreateProductOption { Name = "Violet", Description = "Onyx, tundra-yarrow birch." },
                ],
            },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Product
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProductRequest](src/TremvikPaymentsApi/Requests/Products/CreateProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Product](src/TremvikPaymentsApi/Models/Product.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateProductError](src/TremvikPaymentsApi/Errors/CreateProductError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Product, CreateProductError&gt;&gt; CreateProductAsResult(CreateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableProduct(DisableProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable a product by ID.

The product will no longer be available, but will remain in the system for historical and reporting purposes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Products.DisableProduct(new DisableProductRequest
    {
        ProductId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DisableProductError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Products.DisableProductAsResult(new DisableProductRequest
{
    ProductId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableProductRequest](src/TremvikPaymentsApi/Requests/Products/DisableProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisableProductError](src/TremvikPaymentsApi/Errors/DisableProductError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableProductError&gt;&gt; DisableProductAsResult(DisableProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Product&gt; GetProduct(GetProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a product by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.GetProduct(new GetProductRequest
    {
        ProductId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Product
}
catch (ApiException<GetProductError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Products.GetProductAsResult(new GetProductRequest
{
    ProductId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Product
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProductRequest](src/TremvikPaymentsApi/Requests/Products/GetProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Product](src/TremvikPaymentsApi/Models/Product.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetProductError](src/TremvikPaymentsApi/Errors/GetProductError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Product, GetProductError&gt;&gt; GetProductAsResult(GetProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProductCategories&gt; ListProductCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the full, read-only list of product categories from the product taxonomy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ListProductCategories();
    // TODO: Handle 'response' of type ProductCategories
}
catch (ApiException<ListProductCategoriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Products.ListProductCategoriesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProductCategories
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProductCategories](src/TremvikPaymentsApi/Models/ProductCategories.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListProductCategoriesError](src/TremvikPaymentsApi/Errors/ListProductCategoriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProductCategories, ListProductCategoriesError&gt;&gt; ListProductCategoriesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Product&gt;&gt; ListProducts(ListProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List active (non-disabled) products for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ListProducts(new ListProductsRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Product>
}
catch (ApiException<ListProductsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Products.ListProductsAsResult(new ListProductsRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Product>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProductsRequest](src/TremvikPaymentsApi/Requests/Products/ListProductsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Product](src/TremvikPaymentsApi/Models/Product.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListProductsError](src/TremvikPaymentsApi/Errors/ListProductsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Product&gt;, ListProductsError&gt;&gt; ListProductsAsResult(ListProductsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Product&gt; UpdateProduct(UpdateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a product and its options.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.UpdateProduct(new UpdateProductRequest
    {
        ProductId = "some example string",
        AccountId = "some example string",
        Body = new ProductRequest
        {
            Title = "some example string",
            BasePrice = new AmountDecimal { Currency = "some example string", ValueDecimal = "some example string" },
        },
    });
    // TODO: Handle 'response' of type Product
}
catch (ApiException<UpdateProductError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Products.UpdateProductAsResult(new UpdateProductRequest
{
    ProductId = "some example string",
    AccountId = "some example string",
    Body = new ProductRequest
    {
        Title = "some example string",
        BasePrice = new AmountDecimal { Currency = "some example string", ValueDecimal = "some example string" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Product
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProductRequest](src/TremvikPaymentsApi/Requests/Products/UpdateProductRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Product](src/TremvikPaymentsApi/Models/Product.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateProductError](src/TremvikPaymentsApi/Errors/UpdateProductError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Product, UpdateProductError&gt;&gt; UpdateProductAsResult(UpdateProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PurseTransactions

> Source: [PurseTransactions](src/TremvikPaymentsApi/Api/PurseTransactions.cs)

<details>
<summary><code>Task&lt;PurseTransaction&gt; GetPurseTransaction(GetPurseTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details on a specific purse transaction. 



Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PurseTransactions.GetPurseTransaction(new GetPurseTransactionRequest
    {
        PurseId = "some example string",
        TransactionId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type PurseTransaction
}
catch (ApiException<GetPurseTransactionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PurseTransactions.GetPurseTransactionAsResult(new GetPurseTransactionRequest
{
    PurseId = "some example string",
    TransactionId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PurseTransaction
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPurseTransactionRequest](src/TremvikPaymentsApi/Requests/PurseTransactions/GetPurseTransactionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PurseTransaction](src/TremvikPaymentsApi/Models/PurseTransaction.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPurseTransactionError](src/TremvikPaymentsApi/Errors/GetPurseTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PurseTransaction, GetPurseTransactionError&gt;&gt; GetPurseTransactionAsResult(GetPurseTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PurseTransaction&gt;&gt; ListPurseTransactions(ListPurseTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the transactions associated with a particular Tremvik purse. 



Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PurseTransactions.ListPurseTransactions(new ListPurseTransactionsRequest
    {
        PurseId = "some example string",
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<PurseTransaction>
}
catch (ApiException<ListPurseTransactionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PurseTransactions.ListPurseTransactionsAsResult(new ListPurseTransactionsRequest
{
    PurseId = "some example string",
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<PurseTransaction>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPurseTransactionsRequest](src/TremvikPaymentsApi/Requests/PurseTransactions/ListPurseTransactionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PurseTransaction](src/TremvikPaymentsApi/Models/PurseTransaction.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPurseTransactionsError](src/TremvikPaymentsApi/Errors/ListPurseTransactionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;PurseTransaction&gt;, ListPurseTransactionsError&gt;&gt; ListPurseTransactionsAsResult(ListPurseTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Purses

> Source: [Purses](src/TremvikPaymentsApi/Api/Purses.cs)

<details>
<summary><code>Task&lt;Purse&gt; CreatePurse(CreatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new purse for an account. You can specify optional attributes such as a display name and description to specify the intended use of the purse. This will generate a new Tremvik-purse payment method.



Token scopes needed: `write:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Purses.CreatePurse(new CreatePurseRequest
    {
        AccountId = "some example string",
        Body = new CreatePurse { Name = "some example string" },
    });
    // TODO: Handle 'response' of type Purse
}
catch (ApiException<CreatePurseError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Purses.CreatePurseAsResult(new CreatePurseRequest
{
    AccountId = "some example string",
    Body = new CreatePurse { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Purse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePurseRequest](src/TremvikPaymentsApi/Requests/Purses/CreatePurseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Purse](src/TremvikPaymentsApi/Models/Purse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreatePurseError](src/TremvikPaymentsApi/Errors/CreatePurseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Purse, CreatePurseError&gt;&gt; CreatePurseAsResult(CreatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Purse&gt; GetPurse(GetPurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get information on a specific purse (e.g., the available balance). 



Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Purses.GetPurse(new GetPurseRequest
    {
        PurseId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Purse
}
catch (ApiException<GetPurseError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Purses.GetPurseAsResult(new GetPurseRequest
{
    PurseId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Purse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPurseRequest](src/TremvikPaymentsApi/Requests/Purses/GetPurseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Purse](src/TremvikPaymentsApi/Models/Purse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetPurseError](src/TremvikPaymentsApi/Errors/GetPurseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Purse, GetPurseError&gt;&gt; GetPurseAsResult(GetPurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Purse&gt;&gt; ListPurses(ListPursesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the purses associated with a Tremvik account. 



Token scopes needed: `read:purses`.

Filter by `purseType=default` to find the purse card payments should go to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Purses.ListPurses(new ListPursesRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Purse>
}
catch (ApiException<ListPursesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Purses.ListPursesAsResult(new ListPursesRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Purse>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPursesRequest](src/TremvikPaymentsApi/Requests/Purses/ListPursesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Purse](src/TremvikPaymentsApi/Models/Purse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListPursesError](src/TremvikPaymentsApi/Errors/ListPursesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Purse&gt;, ListPursesError&gt;&gt; ListPursesAsResult(ListPursesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Purse&gt; UpdatePurse(UpdatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update properties of an existing purse such as name, description, status, or metadata.



Token scopes needed: `write:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Purses.UpdatePurse(new UpdatePurseRequest
    {
        PurseId = "some example string",
        AccountId = "some example string",
        Body = new PatchPurse(),
    });
    // TODO: Handle 'response' of type Purse
}
catch (ApiException<UpdatePurseError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Purses.UpdatePurseAsResult(new UpdatePurseRequest
{
    PurseId = "some example string",
    AccountId = "some example string",
    Body = new PatchPurse(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Purse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePurseRequest](src/TremvikPaymentsApi/Requests/Purses/UpdatePurseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Purse](src/TremvikPaymentsApi/Models/Purse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdatePurseError](src/TremvikPaymentsApi/Errors/UpdatePurseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Purse, UpdatePurseError&gt;&gt; UpdatePurseAsResult(UpdatePurseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReaderApps

> Source: [ReaderApps](src/TremvikPaymentsApi/Api/ReaderApps.cs)

<details>
<summary><code>Task&lt;ReaderApp&gt; CreateReaderApp(CreateReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new reader app.

Token scopes needed: `write:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ReaderApps.CreateReaderApp(new CreateReaderAppRequest
    {
        Body = new CreateReaderApp { Platform = ReaderAppPlatform.Undefined },
    });
    // TODO: Handle 'response' of type ReaderApp
}
catch (ApiException<CreateReaderAppError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReaderApps.CreateReaderAppAsResult(new CreateReaderAppRequest
{
    Body = new CreateReaderApp { Platform = ReaderAppPlatform.Undefined },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ReaderApp
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReaderAppRequest](src/TremvikPaymentsApi/Requests/ReaderApps/CreateReaderAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReaderApp](src/TremvikPaymentsApi/Models/ReaderApp.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateReaderAppError](src/TremvikPaymentsApi/Errors/CreateReaderAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ReaderApp, CreateReaderAppError&gt;&gt; CreateReaderAppAsResult(CreateReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReaderAppVersion&gt; CreateReaderAppVersion(CreateReaderAppVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Register a new version of a reader app. For Android applications, this is used to register a new version code of the application.

Token scopes needed: `write:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ReaderApps.CreateReaderAppVersion(new CreateReaderAppVersionRequest
    {
        ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
        Body = new ReaderAppVersion { Version = "some example string" },
    });
    // TODO: Handle 'response' of type ReaderAppVersion
}
catch (ApiException<CreateReaderAppVersionError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReaderApps.CreateReaderAppVersionAsResult(new CreateReaderAppVersionRequest
{
    ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
    Body = new ReaderAppVersion { Version = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ReaderAppVersion
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReaderAppVersionRequest](src/TremvikPaymentsApi/Requests/ReaderApps/CreateReaderAppVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReaderAppVersion](src/TremvikPaymentsApi/Models/ReaderAppVersion.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateReaderAppVersionError](src/TremvikPaymentsApi/Errors/CreateReaderAppVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ReaderAppVersion, CreateReaderAppVersionError&gt;&gt; CreateReaderAppVersionAsResult(CreateReaderAppVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReaderApp(DeleteReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a specific reader app.

Token scopes needed: `write:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReaderApps.DeleteReaderApp(new DeleteReaderAppRequest
    {
        ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
    });
}
catch (ApiException<DeleteReaderAppError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReaderApps.DeleteReaderAppAsResult(new DeleteReaderAppRequest
{
    ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReaderAppRequest](src/TremvikPaymentsApi/Requests/ReaderApps/DeleteReaderAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DeleteReaderAppError](src/TremvikPaymentsApi/Errors/DeleteReaderAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReaderAppError&gt;&gt; DeleteReaderAppAsResult(DeleteReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReaderApp&gt; GetReaderApp(GetReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch a specific reader app.

Token scopes needed: `read:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ReaderApps.GetReaderApp(new GetReaderAppRequest
    {
        ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
    });
    // TODO: Handle 'response' of type ReaderApp
}
catch (ApiException<GetReaderAppError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReaderApps.GetReaderAppAsResult(new GetReaderAppRequest
{
    ReaderAppId = "6903f589-2b0b-98cc-b771-f457d4d58911",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ReaderApp
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReaderAppRequest](src/TremvikPaymentsApi/Requests/ReaderApps/GetReaderAppRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReaderApp](src/TremvikPaymentsApi/Models/ReaderApp.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetReaderAppError](src/TremvikPaymentsApi/Errors/GetReaderAppError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ReaderApp, GetReaderAppError&gt;&gt; GetReaderAppAsResult(GetReaderAppRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ReaderApp&gt;&gt; ListReaderApps(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the reader apps for a Tremvik Account.

Token scopes needed: `read:reader-apps`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ReaderApps.ListReaderApps();
    // TODO: Handle 'response' of type IReadOnlyList<ReaderApp>
}
catch (ApiException<ListReaderAppsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ReaderApps.ListReaderAppsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ReaderApp>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ReaderApp](src/TremvikPaymentsApi/Models/ReaderApp.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListReaderAppsError](src/TremvikPaymentsApi/Errors/ListReaderAppsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ReaderApp&gt;, ListReaderAppsError&gt;&gt; ListReaderAppsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Receipts

> Source: [Receipts](src/TremvikPaymentsApi/Api/Receipts.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ReceiptResponse&gt;&gt; CreateReceipts(CreateReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create receipts for payments and scheduled payments.

 Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Receipts.CreateReceipts(new CreateReceiptsRequest
    {
        Body = [new ReceiptRequest { Kind = ReceiptKind.SaleCustomerV1 }],
    });
    // TODO: Handle 'response' of type IReadOnlyList<ReceiptResponse>
}
catch (ApiException<CreateReceiptsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Receipts.CreateReceiptsAsResult(new CreateReceiptsRequest
{
    Body = [new ReceiptRequest { Kind = ReceiptKind.SaleCustomerV1 }],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ReceiptResponse>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReceiptsRequest](src/TremvikPaymentsApi/Requests/Receipts/CreateReceiptsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ReceiptResponse](src/TremvikPaymentsApi/Models/ReceiptResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateReceiptsError](src/TremvikPaymentsApi/Errors/CreateReceiptsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ReceiptResponse&gt;, CreateReceiptsError&gt;&gt; CreateReceiptsAsResult(CreateReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ReceiptResponse&gt;&gt; ListReceipts(ListReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List receipts by paymentId, scheduleId, or occurrenceId.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Receipts.ListReceipts(new ListReceiptsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ReceiptResponse>
}
catch (ApiException<ListReceiptsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Receipts.ListReceiptsAsResult(new ListReceiptsRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ReceiptResponse>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReceiptsRequest](src/TremvikPaymentsApi/Requests/Receipts/ListReceiptsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ReceiptResponse](src/TremvikPaymentsApi/Models/ReceiptResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListReceiptsError](src/TremvikPaymentsApi/Errors/ListReceiptsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ReceiptResponse&gt;, ListReceiptsError&gt;&gt; ListReceiptsAsResult(ListReceiptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Refunds

> Source: [Refunds](src/TremvikPaymentsApi/Api/Refunds.cs)

<details>
<summary><code>Task&lt;CardAcquiringRefund&gt; GetRefund(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details of a refund for a card payment.

Token scopes needed: `read:payments`.

Part of the Refunds client.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Refunds.GetRefund(new GetRefundRequest
    {
        PaymentId = "some example string",
        RefundId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type CardAcquiringRefund
}
catch (ApiException<GetRefundError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Refunds.GetRefundAsResult(new GetRefundRequest
{
    PaymentId = "some example string",
    RefundId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CardAcquiringRefund
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRefundRequest](src/TremvikPaymentsApi/Requests/Refunds/GetRefundRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CardAcquiringRefund](src/TremvikPaymentsApi/Models/CardAcquiringRefund.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetRefundError](src/TremvikPaymentsApi/Errors/GetRefundError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CardAcquiringRefund, GetRefundError&gt;&gt; GetRefundAsResult(GetRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateRefundResponse&gt; InitiateRefund(InitiateRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Refunds all or part of a card payment. Several partial refunds may be made, as long as together they do not exceed the payment amount. Send an empty object to refund the whole payment. `Account-Id` must be the partner account the payment was made under.

To have the call wait until the card network answers, send `x-response-mode: network-response`; without it the call returns as soon as the refund is accepted, with its ID.

There is no reversal operation. To give a whole card payment back, read it first. While its card result (`processingDetails.cardPayment.status`) is `authorized` it has not settled: void it (POST /payments/{paymentId}/voids). Once it is `settled` or `completed`, refund it (POST /payments/{paymentId}/refunds). A settled payment can no longer be voided (`409`). Do not refund a payment that has not settled: a void releases the charge before the customer is ever billed.

Token scopes needed: `write:payments`.

Part of the Refunds client.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

The body is form-encoded (`Content-Type: application/x-www-form-urlencoded`), with an object's fields as bracketed keys: `amount[currency]=USD&amount[valueDecimal]=5.00`. To refund the whole payment, send no fields. A JSON body is refused with a `415`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Refunds.InitiateRefund(new InitiateRefundRequest
    {
        PaymentId = "some example string",
        XIdempotencyKey = "some example string",
        AccountId = "some example string",
        Amount = new AmountDecimal { Currency = "USD", ValueDecimal = "12.50" },
    });
    // TODO: Handle 'response' of type CreateRefundResponse
}
catch (ApiException<InitiateRefundError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Refunds.InitiateRefundAsResult(new InitiateRefundRequest
{
    PaymentId = "some example string",
    XIdempotencyKey = "some example string",
    AccountId = "some example string",
    Amount = new AmountDecimal { Currency = "USD", ValueDecimal = "12.50" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRefundResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorDetails(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateRefundRequest](src/TremvikPaymentsApi/Requests/Refunds/InitiateRefundRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRefundResponse](src/TremvikPaymentsApi/Models/AnyOf/CreateRefundResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[InitiateRefundError](src/TremvikPaymentsApi/Errors/InitiateRefundError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRefundResponse, InitiateRefundError&gt;&gt; InitiateRefundAsResult(InitiateRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Pageable&lt;RefundPage, CardAcquiringRefund&gt; ListRefunds(ListRefundsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of refunds for a card payment.

Token scopes needed: `read:payments`.

Part of the Refunds client.

Returns one page at a time: pass the page's `nextCursor` as `cursor` to get the next one.

Errors (400, 404, 409, 422) come back as `ErrorDetails`.

Items come back oldest first, by creation time: the latest is the last.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await foreach (var item in client.Refunds.ListRefunds(new ListRefundsRequest
    {
        PaymentId = "some example string",
        AccountId = "some example string",
    }))
        // TODO: Handle 'item' of type CardAcquiringRefund
}
catch (ApiException<ListRefundsError> ex)
{
    if (ex.Error.TryGetErrorDetails(out var error))
    {
        // TODO: Handle 'error' of type ErrorDetails
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
await foreach (var result in client.Refunds.ListRefundsAsResult(new ListRefundsRequest
{
    PaymentId = "some example string",
    AccountId = "some example string",
}).AsPages())
    if (result.TryGetResponse(out var page))
    {
        // TODO: Handle 'page' of type RefundPage
    }
    else if (result.TryGetError(out var error))
    {
        if (error.TryGetErrorDetails(out var payload))
        {
            // TODO: Handle 'payload' of type ErrorDetails
        }
    }
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRefundsRequest](src/TremvikPaymentsApi/Requests/Refunds/ListRefundsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RefundPage](src/TremvikPaymentsApi/Models/RefundPage.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListRefundsError](src/TremvikPaymentsApi/Errors/ListRefundsError.cs)&gt;</code>

**AsResult**: <code>Pageable&lt;ApiResult&lt;RefundPage, ListRefundsError&gt;, CardAcquiringRefund&gt; ListRefundsAsResult(ListRefundsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Remits

> Source: [Remits](src/TremvikPaymentsApi/Api/Remits.cs)

<details>
<summary><code>Task&lt;RemitConfig&gt; CreateRemitConfig(CreateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a remit config for a purse.

Token scopes needed: `write:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Remits.CreateRemitConfig(new CreateRemitConfigRequest
    {
        AccountId = "some example string",
        Body = new CreateRemitConfig
        {
            PurseId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
            Status = RemitConfigStatus.Enabled,
            PushPaymentMethodId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
            PullPaymentMethodId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
        },
    });
    // TODO: Handle 'response' of type RemitConfig
}
catch (ApiException<CreateRemitConfigApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Remits.CreateRemitConfigAsResult(new CreateRemitConfigRequest
{
    AccountId = "some example string",
    Body = new CreateRemitConfig
    {
        PurseId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
        Status = RemitConfigStatus.Enabled,
        PushPaymentMethodId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
        PullPaymentMethodId = "3557e2ab-f437-80d4-fa5f-832bbb4a90b6",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemitConfig
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRemitConfigRequest](src/TremvikPaymentsApi/Requests/Remits/CreateRemitConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemitConfig](src/TremvikPaymentsApi/Models/RemitConfig.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateRemitConfigApiError](src/TremvikPaymentsApi/Errors/CreateRemitConfigApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemitConfig, CreateRemitConfigApiError&gt;&gt; CreateRemitConfigAsResult(CreateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Remit&gt; GetRemit(GetRemitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details on a specific remit.

Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Remits.GetRemit(new GetRemitRequest
    {
        PurseId = "some example string",
        RemitId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Remit
}
catch (ApiException<GetRemitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Remits.GetRemitAsResult(new GetRemitRequest
{
    PurseId = "some example string",
    RemitId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Remit
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRemitRequest](src/TremvikPaymentsApi/Requests/Remits/GetRemitRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Remit](src/TremvikPaymentsApi/Models/Remit.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetRemitError](src/TremvikPaymentsApi/Errors/GetRemitError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Remit, GetRemitError&gt;&gt; GetRemitAsResult(GetRemitRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemitConfig&gt; GetRemitConfig(GetRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a remit config associated with a purse.

Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Remits.GetRemitConfig(new GetRemitConfigRequest
    {
        RemitConfigId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type RemitConfig
}
catch (ApiException<GetRemitConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Remits.GetRemitConfigAsResult(new GetRemitConfigRequest
{
    RemitConfigId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemitConfig
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRemitConfigRequest](src/TremvikPaymentsApi/Requests/Remits/GetRemitConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemitConfig](src/TremvikPaymentsApi/Models/RemitConfig.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetRemitConfigError](src/TremvikPaymentsApi/Errors/GetRemitConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemitConfig, GetRemitConfigError&gt;&gt; GetRemitConfigAsResult(GetRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;RemitConfig&gt;&gt; ListRemitConfigs(ListRemitConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List remit configs associated with an account.

Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Remits.ListRemitConfigs(new ListRemitConfigsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<RemitConfig>
}
catch (ApiException<ListRemitConfigsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Remits.ListRemitConfigsAsResult(new ListRemitConfigsRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<RemitConfig>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRemitConfigsRequest](src/TremvikPaymentsApi/Requests/Remits/ListRemitConfigsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[RemitConfig](src/TremvikPaymentsApi/Models/RemitConfig.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListRemitConfigsError](src/TremvikPaymentsApi/Errors/ListRemitConfigsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;RemitConfig&gt;, ListRemitConfigsError&gt;&gt; ListRemitConfigsAsResult(ListRemitConfigsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Remit&gt;&gt; ListRemits(ListRemitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List remits associated with a purse.

Token scopes needed: `read:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Remits.ListRemits(new ListRemitsRequest
    {
        PurseId = "some example string",
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Remit>
}
catch (ApiException<ListRemitsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Remits.ListRemitsAsResult(new ListRemitsRequest
{
    PurseId = "some example string",
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Remit>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRemitsRequest](src/TremvikPaymentsApi/Requests/Remits/ListRemitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Remit](src/TremvikPaymentsApi/Models/Remit.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListRemitsError](src/TremvikPaymentsApi/Errors/ListRemitsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Remit&gt;, ListRemitsError&gt;&gt; ListRemitsAsResult(ListRemitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RemitConfig&gt; UpdateRemitConfig(UpdateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update settings on a remit config.

Token scopes needed: `write:purses`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Remits.UpdateRemitConfig(new UpdateRemitConfigRequest
    {
        RemitConfigId = "some example string",
        AccountId = "some example string",
        Body = new PatchRemitConfig { Status = RemitConfigStatus.Disabled },
    });
    // TODO: Handle 'response' of type RemitConfig
}
catch (ApiException<UpdateRemitConfigError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Remits.UpdateRemitConfigAsResult(new UpdateRemitConfigRequest
{
    RemitConfigId = "some example string",
    AccountId = "some example string",
    Body = new PatchRemitConfig { Status = RemitConfigStatus.Disabled },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RemitConfig
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRemitConfigRequest](src/TremvikPaymentsApi/Requests/Remits/UpdateRemitConfigRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RemitConfig](src/TremvikPaymentsApi/Models/RemitConfig.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateRemitConfigError](src/TremvikPaymentsApi/Errors/UpdateRemitConfigError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RemitConfig, UpdateRemitConfigError&gt;&gt; UpdateRemitConfigAsResult(UpdateRemitConfigRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResolutionLinks

> Source: [ResolutionLinks](src/TremvikPaymentsApi/Api/ResolutionLinks.cs)

<details>
<summary><code>Task&lt;ResolutionLink&gt; CreateResolutionLink(CreateResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a resolution link for the specified account. Resolution links are temporary, secure links
sent to merchants to resolve account requirements such as KYC verification or document uploads.  Only one active resolution link
is allowed per connected account. 

Token scopes needed: `write:profile`, `write:principals` and `write:files`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResolutionLinks.CreateResolutionLink(new CreateResolutionLinkRequest
    {
        AccountId = "some example string",
        Body = new CreateResolutionLink
        {
            Recipient = new ResolutionLinkRecipient
            {
                Phone = new PhoneNumber { Number = "1744470006", CountryCode = "1" },
            },
        },
    });
    // TODO: Handle 'response' of type ResolutionLink
}
catch (ApiException<CreateResolutionLinkApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResolutionLinks.CreateResolutionLinkAsResult(new CreateResolutionLinkRequest
{
    AccountId = "some example string",
    Body = new CreateResolutionLink
    {
        Recipient = new ResolutionLinkRecipient
        {
            Phone = new PhoneNumber { Number = "1744470006", CountryCode = "1" },
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResolutionLink
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResolutionLinkRequest](src/TremvikPaymentsApi/Requests/ResolutionLinks/CreateResolutionLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResolutionLink](src/TremvikPaymentsApi/Models/ResolutionLink.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateResolutionLinkApiError](src/TremvikPaymentsApi/Errors/CreateResolutionLinkApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResolutionLink, CreateResolutionLinkApiError&gt;&gt; CreateResolutionLinkAsResult(CreateResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableResolutionLink(DisableResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable a resolution link. Disabled resolution links can no longer be used by merchants.

Token scopes needed: `write:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResolutionLinks.DisableResolutionLink(new DisableResolutionLinkRequest
    {
        ResolutionLinkCode = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<DisableResolutionLinkError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResolutionLinks.DisableResolutionLinkAsResult(new DisableResolutionLinkRequest
{
    ResolutionLinkCode = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableResolutionLinkRequest](src/TremvikPaymentsApi/Requests/ResolutionLinks/DisableResolutionLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisableResolutionLinkError](src/TremvikPaymentsApi/Errors/DisableResolutionLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableResolutionLinkError&gt;&gt; DisableResolutionLinkAsResult(DisableResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResolutionLink&gt; GetResolutionLink(GetResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a resolution link by code.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResolutionLinks.GetResolutionLink(new GetResolutionLinkRequest
    {
        ResolutionLinkCode = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type ResolutionLink
}
catch (ApiException<GetResolutionLinkError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResolutionLinks.GetResolutionLinkAsResult(new GetResolutionLinkRequest
{
    ResolutionLinkCode = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResolutionLink
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResolutionLinkRequest](src/TremvikPaymentsApi/Requests/ResolutionLinks/GetResolutionLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResolutionLink](src/TremvikPaymentsApi/Models/ResolutionLink.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetResolutionLinkError](src/TremvikPaymentsApi/Errors/GetResolutionLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResolutionLink, GetResolutionLinkError&gt;&gt; GetResolutionLinkAsResult(GetResolutionLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ResolutionLink&gt;&gt; ListResolutionLinks(ListResolutionLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List resolution links for the specified account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResolutionLinks.ListResolutionLinks(new ListResolutionLinksRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ResolutionLink>
}
catch (ApiException<ListResolutionLinksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResolutionLinks.ListResolutionLinksAsResult(new ListResolutionLinksRequest
{
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ResolutionLink>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResolutionLinksRequest](src/TremvikPaymentsApi/Requests/ResolutionLinks/ListResolutionLinksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ResolutionLink](src/TremvikPaymentsApi/Models/ResolutionLink.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListResolutionLinksError](src/TremvikPaymentsApi/Errors/ListResolutionLinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ResolutionLink&gt;, ListResolutionLinksError&gt;&gt; ListResolutionLinksAsResult(ListResolutionLinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scheduling

> Source: [Scheduling](src/TremvikPaymentsApi/Api/Scheduling.cs)

<details>
<summary><code>Task CancelSchedule(CancelScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the schedule to cancel.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Scheduling.CancelSchedule(new CancelScheduleRequest
    {
        ScheduleId = "some example string",
        AccountId = "some example string",
    });
}
catch (ApiException<CancelScheduleError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scheduling.CancelScheduleAsResult(new CancelScheduleRequest
{
    ScheduleId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelScheduleRequest](src/TremvikPaymentsApi/Requests/Scheduling/CancelScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CancelScheduleError](src/TremvikPaymentsApi/Errors/CancelScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelScheduleError&gt;&gt; CancelScheduleAsResult(CancelScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScheduleResponse&gt; CreateSchedule(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the schedule to create or modify.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scheduling.CreateSchedule(new CreateScheduleRequest
    {
        AccountId = "some example string",
        Body = new UpsertSchedule(),
    });
    // TODO: Handle 'response' of type ScheduleResponse
}
catch (ApiException<CreateScheduleError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scheduling.CreateScheduleAsResult(new CreateScheduleRequest
{
    AccountId = "some example string",
    Body = new UpsertSchedule(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduleRequest](src/TremvikPaymentsApi/Requests/Scheduling/CreateScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScheduleResponse](src/TremvikPaymentsApi/Models/ScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateScheduleError](src/TremvikPaymentsApi/Errors/CreateScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScheduleResponse, CreateScheduleError&gt;&gt; CreateScheduleAsResult(CreateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OccurrencesResponse&gt; GetScheduledOccurrence(GetScheduledOccurrenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a specific occurrence.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scheduling.GetScheduledOccurrence(new GetScheduledOccurrenceRequest
    {
        ScheduleId = "some example string",
        OccurrenceFilter = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type OccurrencesResponse
}
catch (ApiException<GetScheduledOccurrenceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scheduling.GetScheduledOccurrenceAsResult(new GetScheduledOccurrenceRequest
{
    ScheduleId = "some example string",
    OccurrenceFilter = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OccurrencesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduledOccurrenceRequest](src/TremvikPaymentsApi/Requests/Scheduling/GetScheduledOccurrenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OccurrencesResponse](src/TremvikPaymentsApi/Models/OccurrencesResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetScheduledOccurrenceError](src/TremvikPaymentsApi/Errors/GetScheduledOccurrenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OccurrencesResponse, GetScheduledOccurrenceError&gt;&gt; GetScheduledOccurrenceAsResult(GetScheduledOccurrenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScheduleResponse&gt; GetSchedules(GetSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a schedule associated with an account. Requires at least 1 occurrence or recurPayment to be specified.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scheduling.GetSchedules(new GetSchedulesRequest
    {
        ScheduleId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type ScheduleResponse
}
catch (ApiException<GetSchedulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scheduling.GetSchedulesAsResult(new GetSchedulesRequest
{
    ScheduleId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSchedulesRequest](src/TremvikPaymentsApi/Requests/Scheduling/GetSchedulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScheduleResponse](src/TremvikPaymentsApi/Models/ScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetSchedulesError](src/TremvikPaymentsApi/Errors/GetSchedulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScheduleResponse, GetSchedulesError&gt;&gt; GetSchedulesAsResult(GetSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ScheduleListResponse&gt;&gt; ListSchedules(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a list of schedules associated with an account. Append the `hydrate=accounts` query parameter to include partial account details in the response.

Token scopes needed: `read:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scheduling.ListSchedules(new ListSchedulesRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ScheduleListResponse>
}
catch (ApiException<ListSchedulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scheduling.ListSchedulesAsResult(new ListSchedulesRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<ScheduleListResponse>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSchedulesRequest](src/TremvikPaymentsApi/Requests/Scheduling/ListSchedulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ScheduleListResponse](src/TremvikPaymentsApi/Models/AllOf/ScheduleListResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSchedulesError](src/TremvikPaymentsApi/Errors/ListSchedulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;ScheduleListResponse&gt;, ListSchedulesError&gt;&gt; ListSchedulesAsResult(ListSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScheduleResponse&gt; UpdateSchedule(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the schedule to modify.

Token scopes needed: `write:payments`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scheduling.UpdateSchedule(new UpdateScheduleRequest
    {
        ScheduleId = "some example string",
        AccountId = "some example string",
        Body = new UpsertSchedule(),
    });
    // TODO: Handle 'response' of type ScheduleResponse
}
catch (ApiException<UpdateScheduleError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Scheduling.UpdateScheduleAsResult(new UpdateScheduleRequest
{
    ScheduleId = "some example string",
    AccountId = "some example string",
    Body = new UpsertSchedule(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ScheduleResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduleRequest](src/TremvikPaymentsApi/Requests/Scheduling/UpdateScheduleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScheduleResponse](src/TremvikPaymentsApi/Models/ScheduleResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduleError](src/TremvikPaymentsApi/Errors/UpdateScheduleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ScheduleResponse, UpdateScheduleError&gt;&gt; UpdateScheduleAsResult(UpdateScheduleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SpendTransactions

> Source: [SpendTransactions](src/TremvikPaymentsApi/Api/SpendTransactions.cs)

<details>
<summary><code>Task&lt;SpendCardActivity&gt; GetSpendCardActivity(GetSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a single spend card activity associated with a Tremvik account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.GetSpendCardActivity(new GetSpendCardActivityRequest
    {
        AccountId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type SpendCardActivity
}
catch (ApiException<GetSpendCardActivityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.GetSpendCardActivityAsResult(new GetSpendCardActivityRequest
{
    AccountId = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCardActivity
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpendCardActivityRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/GetSpendCardActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCardActivity](src/TremvikPaymentsApi/Models/SpendCardActivity.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetSpendCardActivityError](src/TremvikPaymentsApi/Errors/GetSpendCardActivityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCardActivity, GetSpendCardActivityError&gt;&gt; GetSpendCardActivityAsResult(GetSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCardAuthorization&gt; GetSpendCardAuthorization(GetSpendCardAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details of an authorization associated with a specific Tremvik account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.GetSpendCardAuthorization(new GetSpendCardAuthorizationRequest
    {
        AccountId = "some example string",
        AuthorizationId = "some example string",
    });
    // TODO: Handle 'response' of type SpendCardAuthorization
}
catch (ApiException<GetSpendCardAuthorizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.GetSpendCardAuthorizationAsResult(new GetSpendCardAuthorizationRequest
{
    AccountId = "some example string",
    AuthorizationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCardAuthorization
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpendCardAuthorizationRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/GetSpendCardAuthorizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCardAuthorization](src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetSpendCardAuthorizationError](src/TremvikPaymentsApi/Errors/GetSpendCardAuthorizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCardAuthorization, GetSpendCardAuthorizationError&gt;&gt; GetSpendCardAuthorizationAsResult(GetSpendCardAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SpendCardTransaction&gt; GetSpendCardTransaction(GetSpendCardTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details of an spend card transaction associated with a specific Tremvik account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.GetSpendCardTransaction(new GetSpendCardTransactionRequest
    {
        AccountId = "some example string",
        CardTransactionId = "some example string",
    });
    // TODO: Handle 'response' of type SpendCardTransaction
}
catch (ApiException<GetSpendCardTransactionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.GetSpendCardTransactionAsResult(new GetSpendCardTransactionRequest
{
    AccountId = "some example string",
    CardTransactionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SpendCardTransaction
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpendCardTransactionRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/GetSpendCardTransactionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SpendCardTransaction](src/TremvikPaymentsApi/Models/SpendCardTransaction.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetSpendCardTransactionError](src/TremvikPaymentsApi/Errors/GetSpendCardTransactionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SpendCardTransaction, GetSpendCardTransactionError&gt;&gt; GetSpendCardTransactionAsResult(GetSpendCardTransactionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SpendCardActivity&gt;&gt; ListSpendCardActivity(ListSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List spend card activity associated with a Tremvik account.

Activity includes authorizations and settlements in a single list.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.ListSpendCardActivity(new ListSpendCardActivityRequest
    {
        AccountId = "some example string",
        Skip = 60L,
        Count = 20L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardActivity>
}
catch (ApiException<ListSpendCardActivityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.ListSpendCardActivityAsResult(new ListSpendCardActivityRequest
{
    AccountId = "some example string",
    Skip = 60L,
    Count = 20L,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardActivity>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSpendCardActivityRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SpendCardActivity](src/TremvikPaymentsApi/Models/SpendCardActivity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSpendCardActivityError](src/TremvikPaymentsApi/Errors/ListSpendCardActivityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;SpendCardActivity&gt;, ListSpendCardActivityError&gt;&gt; ListSpendCardActivityAsResult(ListSpendCardActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SpendCardAuthorizationEvent&gt;&gt; ListSpendCardAuthorizationEvents(ListSpendCardAuthorizationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List card network and Tremvik platform events that affect the authorization and its hold on a purse balance.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.ListSpendCardAuthorizationEvents(
        new ListSpendCardAuthorizationEventsRequest
        {
            AccountId = "some example string",
            AuthorizationId = "some example string",
            Skip = 60L,
            Count = 20L,
        });
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardAuthorizationEvent>
}
catch (ApiException<ListSpendCardAuthorizationEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.ListSpendCardAuthorizationEventsAsResult(
    new ListSpendCardAuthorizationEventsRequest
    {
        AccountId = "some example string",
        AuthorizationId = "some example string",
        Skip = 60L,
        Count = 20L,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardAuthorizationEvent>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSpendCardAuthorizationEventsRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardAuthorizationEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SpendCardAuthorizationEvent](src/TremvikPaymentsApi/Models/SpendCardAuthorizationEvent.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSpendCardAuthorizationEventsError](src/TremvikPaymentsApi/Errors/ListSpendCardAuthorizationEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;SpendCardAuthorizationEvent&gt;, ListSpendCardAuthorizationEventsError&gt;&gt; ListSpendCardAuthorizationEventsAsResult(ListSpendCardAuthorizationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SpendCardAuthorization&gt;&gt; ListSpendCardAuthorizations(ListSpendCardAuthorizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List spend card authorizations associated with a Tremvik account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.ListSpendCardAuthorizations(new ListSpendCardAuthorizationsRequest
    {
        AccountId = "some example string",
        Skip = 60L,
        Count = 20L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardAuthorization>
}
catch (ApiException<ListSpendCardAuthorizationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.ListSpendCardAuthorizationsAsResult(new ListSpendCardAuthorizationsRequest
{
    AccountId = "some example string",
    Skip = 60L,
    Count = 20L,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardAuthorization>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSpendCardAuthorizationsRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardAuthorizationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SpendCardAuthorization](src/TremvikPaymentsApi/Models/SpendCardAuthorization.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSpendCardAuthorizationsError](src/TremvikPaymentsApi/Errors/ListSpendCardAuthorizationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;SpendCardAuthorization&gt;, ListSpendCardAuthorizationsError&gt;&gt; ListSpendCardAuthorizationsAsResult(ListSpendCardAuthorizationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;SpendCardTransaction&gt;&gt; ListSpendCardTransactions(ListSpendCardTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List spend card transactions associated with a Tremvik account.

Token scopes needed: `read:spend-cards`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SpendTransactions.ListSpendCardTransactions(new ListSpendCardTransactionsRequest
    {
        AccountId = "some example string",
        Skip = 60L,
        Count = 20L,
    });
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardTransaction>
}
catch (ApiException<ListSpendCardTransactionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SpendTransactions.ListSpendCardTransactionsAsResult(new ListSpendCardTransactionsRequest
{
    AccountId = "some example string",
    Skip = 60L,
    Count = 20L,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<SpendCardTransaction>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSpendCardTransactionsRequest](src/TremvikPaymentsApi/Requests/SpendTransactions/ListSpendCardTransactionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[SpendCardTransaction](src/TremvikPaymentsApi/Models/SpendCardTransaction.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListSpendCardTransactionsError](src/TremvikPaymentsApi/Errors/ListSpendCardTransactionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;SpendCardTransaction&gt;, ListSpendCardTransactionsError&gt;&gt; ListSpendCardTransactionsAsResult(ListSpendCardTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Statements

> Source: [Statements](src/TremvikPaymentsApi/Api/Statements.cs)

<details>
<summary><code>Task&lt;Statement&gt; GetStatement(GetStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a statement by its ID.

Use the `Accept` header to specify the format of the response. Supported formats are `application/json` and `application/pdf`.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Statements.GetStatement(new GetStatementRequest
    {
        StatementId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Statement
}
catch (ApiException<GetStatementError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Statements.GetStatementAsResult(new GetStatementRequest
{
    StatementId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Statement
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStatementRequest](src/TremvikPaymentsApi/Requests/Statements/GetStatementRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Statement](src/TremvikPaymentsApi/Models/Statement.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetStatementError](src/TremvikPaymentsApi/Errors/GetStatementError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Statement, GetStatementError&gt;&gt; GetStatementAsResult(GetStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Statement&gt;&gt; ListStatements(ListStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve all statements associated with an account.

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Statements.ListStatements(new ListStatementsRequest
    {
        Skip = 60L,
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Statement>
}
catch (ApiException<ListStatementsError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Statements.ListStatementsAsResult(new ListStatementsRequest
{
    Skip = 60L,
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Statement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStatementsRequest](src/TremvikPaymentsApi/Requests/Statements/ListStatementsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Statement](src/TremvikPaymentsApi/Models/Statement.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListStatementsError](src/TremvikPaymentsApi/Errors/ListStatementsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Statement&gt;, ListStatementsError&gt;&gt; ListStatementsAsResult(ListStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Support

> Source: [Support](src/TremvikPaymentsApi/Api/Support.cs)

<details>
<summary><code>Task&lt;Ticket&gt; CreateTicket(CreateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a support ticket for a Tremvik account.

Token scopes needed: `write:tickets`.

If you're creating the ticket on behalf of another account, then you'll need to
specify the `write:tickets` and `read:profile` scopes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.CreateTicket(new CreateTicketRequest
    {
        AccountId = "some example string",
        Body = new CreateTicket
        {
            Title = "some example string",
            Body = "some example string",
            Contact = new TicketContact { Email = "some example string" },
        },
    });
    // TODO: Handle 'response' of type Ticket
}
catch (ApiException<CreateTicketApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.CreateTicketAsResult(new CreateTicketRequest
{
    AccountId = "some example string",
    Body = new CreateTicket
    {
        Title = "some example string",
        Body = "some example string",
        Contact = new TicketContact { Email = "some example string" },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Ticket
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTicketRequest](src/TremvikPaymentsApi/Requests/Support/CreateTicketRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ticket](src/TremvikPaymentsApi/Models/Ticket.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateTicketApiError](src/TremvikPaymentsApi/Errors/CreateTicketApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Ticket, CreateTicketApiError&gt;&gt; CreateTicketAsResult(CreateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ticket&gt; GetTicket(GetTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve a support ticket by ID.

Token scopes needed: `read:tickets`.

If you're retrieving another account's ticket, then you'll need to
specify the `read:tickets` and `read:profile` scopes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.GetTicket(new GetTicketRequest
    {
        TicketId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type Ticket
}
catch (ApiException<GetTicketError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.GetTicketAsResult(new GetTicketRequest
{
    TicketId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Ticket
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTicketRequest](src/TremvikPaymentsApi/Requests/Support/GetTicketRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ticket](src/TremvikPaymentsApi/Models/Ticket.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetTicketError](src/TremvikPaymentsApi/Errors/GetTicketError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Ticket, GetTicketError&gt;&gt; GetTicketAsResult(GetTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;TicketMessage&gt;&gt; ListTicketMessages(ListTicketMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the messages for a support ticket.

Token scopes needed: `read:tickets`.

If you're listing another account's messages, then you'll need to
specify the `read:tickets` and `read:profile` scopes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.ListTicketMessages(new ListTicketMessagesRequest
    {
        TicketId = "some example string",
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<TicketMessage>
}
catch (ApiException<ListTicketMessagesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.ListTicketMessagesAsResult(new ListTicketMessagesRequest
{
    TicketId = "some example string",
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<TicketMessage>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTicketMessagesRequest](src/TremvikPaymentsApi/Requests/Support/ListTicketMessagesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[TicketMessage](src/TremvikPaymentsApi/Models/TicketMessage.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListTicketMessagesError](src/TremvikPaymentsApi/Errors/ListTicketMessagesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;TicketMessage&gt;, ListTicketMessagesError&gt;&gt; ListTicketMessagesAsResult(ListTicketMessagesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TicketsResponse&gt; ListTickets(ListTicketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all the support tickets created under a Tremvik account.

Token scopes needed: `read:tickets`.

If you're listing another account's tickets, then you'll need to
specify the `read:tickets` and `read:profile` scopes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.ListTickets(new ListTicketsRequest
    {
        Count = 20L,
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type TicketsResponse
}
catch (ApiException<ListTicketsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.ListTicketsAsResult(new ListTicketsRequest
{
    Count = 20L,
    AccountId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TicketsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTicketsRequest](src/TremvikPaymentsApi/Requests/Support/ListTicketsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TicketsResponse](src/TremvikPaymentsApi/Models/TicketsResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListTicketsError](src/TremvikPaymentsApi/Errors/ListTicketsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TicketsResponse, ListTicketsError&gt;&gt; ListTicketsAsResult(ListTicketsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Ticket&gt; UpdateTicket(UpdateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a support ticket.

Token scopes needed: `write:tickets`.

If you're updating the ticket on behalf of another account, then you'll need to
specify the `write:tickets` and `read:profile` scopes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Support.UpdateTicket(new UpdateTicketRequest
    {
        TicketId = "some example string",
        AccountId = "some example string",
        Body = new UpdateTicket(),
    });
    // TODO: Handle 'response' of type Ticket
}
catch (ApiException<UpdateTicketApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Support.UpdateTicketAsResult(new UpdateTicketRequest
{
    TicketId = "some example string",
    AccountId = "some example string",
    Body = new UpdateTicket(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Ticket
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTicketRequest](src/TremvikPaymentsApi/Requests/Support/UpdateTicketRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Ticket](src/TremvikPaymentsApi/Models/Ticket.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateTicketApiError](src/TremvikPaymentsApi/Errors/UpdateTicketApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Ticket, UpdateTicketApiError&gt;&gt; UpdateTicketAsResult(UpdateTicketRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VettingApi

> Source: [VettingApi](src/TremvikPaymentsApi/Api/VettingApi.cs)

<details>
<summary><code>Task&lt;Vetting&gt; GetVetting(GetVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieve vetting associated with a given Tremvik account. 

 

Token scopes needed: `read:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VettingApi.GetVetting(new GetVettingRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type Vetting
}
catch (ApiException<GetVettingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VettingApi.GetVettingAsResult(new GetVettingRequest { AccountId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Vetting
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVettingRequest](src/TremvikPaymentsApi/Requests/VettingApi/GetVettingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Vetting](src/TremvikPaymentsApi/Models/Vetting.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetVettingError](src/TremvikPaymentsApi/Errors/GetVettingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Vetting, GetVettingError&gt;&gt; GetVettingAsResult(GetVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Vetting&gt; SaveVetting(SaveVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create or update the account's vetting.



Token scopes needed: `write:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VettingApi.SaveVetting(new SaveVettingRequest
    {
        AccountId = "some example string",
        Body = new UpsertVetting(),
    });
    // TODO: Handle 'response' of type Vetting
}
catch (ApiException<SaveVettingError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VettingApi.SaveVettingAsResult(new SaveVettingRequest
{
    AccountId = "some example string",
    Body = new UpsertVetting(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Vetting
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SaveVettingRequest](src/TremvikPaymentsApi/Requests/VettingApi/SaveVettingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Vetting](src/TremvikPaymentsApi/Models/Vetting.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[SaveVettingError](src/TremvikPaymentsApi/Errors/SaveVettingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Vetting, SaveVettingError&gt;&gt; SaveVettingAsResult(SaveVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Vetting&gt; UpsertVetting(UpsertVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create or update the account's vetting.



Token scopes needed: `write:profile`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.VettingApi.UpsertVetting(new UpsertVettingRequest
    {
        AccountId = "some example string",
        Body = new UpdateVetting
        {
            AverageTransactionSize = 1L,
            MaxTransactionSize = 1L,
            AverageMonthlyTransactionVolume = 1L,
            VolumeByCustomerType = new VolumeByCustomerType
            {
                BusinessToBusinessPercentage = 1,
                ConsumerToBusinessPercentage = 1,
            },
            CardVolumeDistribution = new CardVolumeDistribution
            {
                EcommercePercentage = 1,
                CardPresentPercentage = 1,
                MailOrPhonePercentage = 1,
                DebtRepaymentPercentage = 1,
            },
            Fulfillment = new FulfillmentDetails
            {
                HasPhysicalGoods = true,
                IsShippingProduct = true,
                ShipmentDurationDays = 1L,
                ReturnPolicy = ReturnPolicyType.None,
            },
        },
    });
    // TODO: Handle 'response' of type Vetting
}
catch (ApiException<UpsertVettingApiError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.VettingApi.UpsertVettingAsResult(new UpsertVettingRequest
{
    AccountId = "some example string",
    Body = new UpdateVetting
    {
        AverageTransactionSize = 1L,
        MaxTransactionSize = 1L,
        AverageMonthlyTransactionVolume = 1L,
        VolumeByCustomerType = new VolumeByCustomerType
        {
            BusinessToBusinessPercentage = 1,
            ConsumerToBusinessPercentage = 1,
        },
        CardVolumeDistribution = new CardVolumeDistribution
        {
            EcommercePercentage = 1,
            CardPresentPercentage = 1,
            MailOrPhonePercentage = 1,
            DebtRepaymentPercentage = 1,
        },
        Fulfillment = new FulfillmentDetails
        {
            HasPhysicalGoods = true,
            IsShippingProduct = true,
            ShipmentDurationDays = 1L,
            ReturnPolicy = ReturnPolicyType.None,
        },
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Vetting
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpsertVettingRequest](src/TremvikPaymentsApi/Requests/VettingApi/UpsertVettingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Vetting](src/TremvikPaymentsApi/Models/Vetting.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpsertVettingApiError](src/TremvikPaymentsApi/Errors/UpsertVettingApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Vetting, UpsertVettingApiError&gt;&gt; UpsertVettingAsResult(UpsertVettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/TremvikPaymentsApi/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;Webhook&gt; CreateWebhook(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new webhook for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.CreateWebhook(new CreateWebhookRequest
    {
        Body = new CreateWebhook
        {
            Url = "https://example.com",
            Status = WebhookStatus.Enabled,
            EventTypes = [WebhookEventType.U002A],
            Description = "some example string",
        },
    });
    // TODO: Handle 'response' of type Webhook
}
catch (ApiException<CreateWebhookError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.CreateWebhookAsResult(new CreateWebhookRequest
{
    Body = new CreateWebhook
    {
        Url = "https://example.com",
        Status = WebhookStatus.Enabled,
        EventTypes = [WebhookEventType.U002A],
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Webhook
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateWebhookRequest](src/TremvikPaymentsApi/Requests/WebhooksApi/CreateWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Webhook](src/TremvikPaymentsApi/Models/Webhook.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[CreateWebhookError](src/TremvikPaymentsApi/Errors/CreateWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Webhook, CreateWebhookError&gt;&gt; CreateWebhookAsResult(CreateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableWebhook(DisableWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disable a webhook. Disabled webhooks will no longer receive events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WebhooksApi.DisableWebhook(new DisableWebhookRequest { WebhookId = "some example string" });
}
catch (ApiException<DisableWebhookError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.DisableWebhookAsResult(new DisableWebhookRequest
{
    WebhookId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableWebhookRequest](src/TremvikPaymentsApi/Requests/WebhooksApi/DisableWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[DisableWebhookError](src/TremvikPaymentsApi/Errors/DisableWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableWebhookError&gt;&gt; DisableWebhookAsResult(DisableWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Webhook&gt; GetWebhook(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get details of a specific webhook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhook(new GetWebhookRequest { WebhookId = "some example string" });
    // TODO: Handle 'response' of type Webhook
}
catch (ApiException<GetWebhookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.GetWebhookAsResult(new GetWebhookRequest { WebhookId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Webhook
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookRequest](src/TremvikPaymentsApi/Requests/WebhooksApi/GetWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Webhook](src/TremvikPaymentsApi/Models/Webhook.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetWebhookError](src/TremvikPaymentsApi/Errors/GetWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Webhook, GetWebhookError&gt;&gt; GetWebhookAsResult(GetWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookSecret&gt; GetWebhookSecret(GetWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the secret key for verifying webhook payloads.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.GetWebhookSecret(new GetWebhookSecretRequest
    {
        WebhookId = "some example string",
    });
    // TODO: Handle 'response' of type WebhookSecret
}
catch (ApiException<GetWebhookSecretError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.GetWebhookSecretAsResult(new GetWebhookSecretRequest
{
    WebhookId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WebhookSecret
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWebhookSecretRequest](src/TremvikPaymentsApi/Requests/WebhooksApi/GetWebhookSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookSecret](src/TremvikPaymentsApi/Models/WebhookSecret.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[GetWebhookSecretError](src/TremvikPaymentsApi/Errors/GetWebhookSecretError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WebhookSecret, GetWebhookSecretError&gt;&gt; GetWebhookSecretAsResult(GetWebhookSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;EventType&gt;&gt; ListEventTypes(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all available event types that can be subscribed to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ListEventTypes();
    // TODO: Handle 'response' of type IReadOnlyList<EventType>
}
catch (ApiException<ListEventTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.ListEventTypesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<EventType>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[EventType](src/TremvikPaymentsApi/Models/EventType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListEventTypesError](src/TremvikPaymentsApi/Errors/ListEventTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;EventType&gt;, ListEventTypesError&gt;&gt; ListEventTypesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Webhook&gt;&gt; ListWebhooks(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all webhooks configured for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.ListWebhooks();
    // TODO: Handle 'response' of type IReadOnlyList<Webhook>
}
catch (ApiException<ListWebhooksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.ListWebhooksAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Webhook>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Webhook](src/TremvikPaymentsApi/Models/Webhook.cs)&gt;</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[ListWebhooksError](src/TremvikPaymentsApi/Errors/ListWebhooksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Webhook&gt;, ListWebhooksError&gt;&gt; ListWebhooksAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PingResponse&gt; PingWebhook(PingWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send a test ping to a webhook to verify it is configured correctly.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.PingWebhook(new PingWebhookRequest { WebhookId = "some example string" });
    // TODO: Handle 'response' of type PingResponse
}
catch (ApiException<PingWebhookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.PingWebhookAsResult(new PingWebhookRequest { WebhookId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PingResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PingWebhookRequest](src/TremvikPaymentsApi/Requests/WebhooksApi/PingWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PingResponse](src/TremvikPaymentsApi/Models/PingResponse.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[PingWebhookError](src/TremvikPaymentsApi/Errors/PingWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PingResponse, PingWebhookError&gt;&gt; PingWebhookAsResult(PingWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Webhook&gt; UpdateWebhook(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing webhook.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.UpdateWebhook(new UpdateWebhookRequest
    {
        WebhookId = "some example string",
        Body = new UpdateWebhook
        {
            Url = "https://example.com",
            Status = WebhookStatus.Enabled,
            EventTypes = [WebhookEventType.U002A],
            Description = "some example string",
        },
    });
    // TODO: Handle 'response' of type Webhook
}
catch (ApiException<UpdateWebhookError> ex)
{
    if (ex.Error.TryGetGenericError(out var error))
    {
        // TODO: Handle 'error' of type GenericError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhooksApi.UpdateWebhookAsResult(new UpdateWebhookRequest
{
    WebhookId = "some example string",
    Body = new UpdateWebhook
    {
        Url = "https://example.com",
        Status = WebhookStatus.Enabled,
        EventTypes = [WebhookEventType.U002A],
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Webhook
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetGenericError(out var payload))
    {
        // TODO: Handle 'payload' of type GenericError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWebhookRequest](src/TremvikPaymentsApi/Requests/WebhooksApi/UpdateWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Webhook](src/TremvikPaymentsApi/Models/Webhook.cs)</code>

**OnError**: <code>[ApiException](src/TremvikPaymentsApi/Core/Exceptions/ApiException.cs)&lt;[UpdateWebhookError](src/TremvikPaymentsApi/Errors/UpdateWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Webhook, UpdateWebhookError&gt;&gt; UpdateWebhookAsResult(UpdateWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

