using System;
using System.Collections.Generic;
using System.Text.Json;

namespace TremvikPaymentsApi.Core.Webhooks;

internal abstract record WebhookTypeSource
{
    internal abstract string? Resolve(JsonElement root, Func<string, string?> resolveHeader);

    public sealed record Body(IReadOnlyList<string> Path) : WebhookTypeSource
    {
        internal override string? Resolve(JsonElement root, Func<string, string?> resolveHeader)
        {
            var current = root;

            foreach (var segment in Path)
            {
                if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out var next))
                    return null;

                current = next;
            }

            return current.ValueKind == JsonValueKind.String ? current.GetString() : null;
        }
    }

    public sealed record Header(string Name) : WebhookTypeSource
    {
        internal override string? Resolve(JsonElement root, Func<string, string?> resolveHeader) =>
            resolveHeader(Name);
    }
}
