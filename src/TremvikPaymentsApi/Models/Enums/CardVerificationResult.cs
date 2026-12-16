using System;
using System.Text.Json.Serialization;
using TremvikPaymentsApi.Core.Enum;

namespace TremvikPaymentsApi.Models.Enums;

/// <summary>
/// The result of a card verification check.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CardVerificationResult>))]
public sealed class CardVerificationResult : OpenStringEnum<CardVerificationResult>
{
    private CardVerificationResult(string value) : base(value)
    {
    }

    public static readonly CardVerificationResult NoMatch = new("noMatch");

    public static readonly CardVerificationResult MatchMember = new("match");

    public static readonly CardVerificationResult NotChecked = new("notChecked");

    public static readonly CardVerificationResult Unavailable = new("unavailable");

    public static readonly CardVerificationResult PartialMatch = new("partialMatch");

    public TResult Match<TResult>(Func<TResult> onNoMatch,
        Func<TResult> onMatchMember,
        Func<TResult> onNotChecked,
        Func<TResult> onUnavailable,
        Func<TResult> onPartialMatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoMatch => onNoMatch(),
            _ when this == MatchMember => onMatchMember(),
            _ when this == NotChecked => onNotChecked(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == PartialMatch => onPartialMatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoMatch,
        Action onMatchMember,
        Action onNotChecked,
        Action onUnavailable,
        Action onPartialMatch,
        Action<string> otherwise)
    {
        if (this == NoMatch) onNoMatch();
        else if (this == MatchMember) onMatchMember();
        else if (this == NotChecked) onNotChecked();
        else if (this == Unavailable) onUnavailable();
        else if (this == PartialMatch) onPartialMatch();
        else otherwise(Value);
    }
}
