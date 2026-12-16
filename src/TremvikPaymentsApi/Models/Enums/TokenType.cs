using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// An <see href="https://www.rfc-editor.org/rfc/rfc6750#section-6.1">RFC 6750</see> token type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TokenType>))]
public sealed class TokenType : OpenStringEnum<TokenType>
{
    private TokenType(string value) : base(value)
    {
    }

    public static readonly TokenType Bearer = new("Bearer");

    public TResult Match<TResult>(Func<TResult> onBearer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bearer => onBearer(),
            _ => otherwise(Value)
        };

    public void Match(Action onBearer, Action<string> otherwise)
    {
        if (this == Bearer) onBearer();
        else otherwise(Value);
    }
}
