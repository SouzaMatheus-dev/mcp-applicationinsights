using System.Text.RegularExpressions;

namespace McpApplicationInsights.Services;

internal static partial class SensitiveDataRedactor
{
    public const string Marker = "[redigido]";

    public static string Redact(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value ?? string.Empty;
        }

        var text = value;
        text = Jwt().Replace(text, Marker);
        text = Bearer().Replace(text, "$1 " + Marker);
        text = SecretAssign().Replace(text, "$1=" + Marker);
        text = QuerySecret().Replace(text, "$1=" + Marker);
        text = CpfPunct().Replace(text, "***.***.***-**");
        text = Email().Replace(text, Marker);
        return text;
    }

    [GeneratedRegex(@"\beyJ[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{8,}\b")]
    private static partial Regex Jwt();

    [GeneratedRegex(@"(?i)\b(bearer)\s+[A-Za-z0-9\-._~+/]+=*")]
    private static partial Regex Bearer();

    [GeneratedRegex(@"(?i)\b(password|passwd|pwd|senha|token|secret|api[_-]?key|access[_-]?key|secret[_-]?key|connectionstring)\b\s*[:=]\s*[^;\s,""']+")]
    private static partial Regex SecretAssign();

    [GeneratedRegex(@"(?i)([?&](?:password|token|secret|sig|code|key)=)[^&\s]+")]
    private static partial Regex QuerySecret();

    [GeneratedRegex(@"\b\d{3}\.\d{3}\.\d{3}-\d{2}\b")]
    private static partial Regex CpfPunct();

    [GeneratedRegex(@"(?i)\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b")]
    private static partial Regex Email();
}
