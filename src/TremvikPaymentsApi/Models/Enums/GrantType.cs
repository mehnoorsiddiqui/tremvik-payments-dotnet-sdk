using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The type of grant being requested.
/// <list type="bullet">
///   <item><description><c>client_credentials</c>: A grant type used by clients to obtain an access token</description></item>
///   <item><description><c>refresh_token</c>: A grant type used by clients to obtain a new access token using a refresh token</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GrantType>))]
public sealed class GrantType : OpenStringEnum<GrantType>
{
    private GrantType(string value) : base(value)
    {
    }

    public static readonly GrantType ClientCredentials = new("client_credentials");

    public static readonly GrantType RefreshToken = new("refresh_token");

    public TResult Match<TResult>(Func<TResult> onClientCredentials,
        Func<TResult> onRefreshToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientCredentials => onClientCredentials(),
            _ when this == RefreshToken => onRefreshToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientCredentials, Action onRefreshToken, Action<string> otherwise)
    {
        if (this == ClientCredentials) onClientCredentials();
        else if (this == RefreshToken) onRefreshToken();
        else otherwise(Value);
    }
}
