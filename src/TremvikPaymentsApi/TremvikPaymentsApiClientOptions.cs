using System;
using System.Collections.Generic;
using TremvikPaymentsApi.Core.Authentication.OAuth2.ClientCredentials;
using TremvikPaymentsApi.Core.Configuration;
using TremvikPaymentsApi.Core.Hooks;
using TremvikPaymentsApi.Servers;

namespace TremvikPaymentsApi;

public class TremvikPaymentsApiClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// OAuth 2.0 client credentials. Exchange your client id and secret for an access token at the token operation, asking for the scopes you need; send the token as a bearer token. Each operation lists the scopes it needs.
    /// </summary>
    public OAuth2ClientCredentials? OAuth2Auth { get; set; }
}
