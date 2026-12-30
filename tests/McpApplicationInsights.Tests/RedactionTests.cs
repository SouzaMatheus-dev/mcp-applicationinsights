using McpApplicationInsights.Services;

namespace McpApplicationInsights.Tests;

public class RedactionTests
{
    [Fact]
    public void RedigeJwtEmailETokenEmAmostraSintetica()
    {
        const string sample =
            "user=ana@exemplo.local token=abc123 Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIn0.sig " +
            "https://api.exemplo.local/callback?sig=segredo-sintetico";

        var redacted = SensitiveDataRedactor.Redact(sample);

        Assert.DoesNotContain("ana@exemplo.local", redacted, StringComparison.Ordinal);
        Assert.DoesNotContain("abc123", redacted, StringComparison.Ordinal);
        Assert.DoesNotContain("segredo-sintetico", redacted, StringComparison.Ordinal);
        Assert.DoesNotContain("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9", redacted, StringComparison.Ordinal);
        Assert.Contains(SensitiveDataRedactor.Marker, redacted, StringComparison.Ordinal);
    }

    [Fact]
    public void KqlComSegundoComandoFalha()
    {
        var ok = KqlGuard.TryValidate("requests | take 1; requests | take 2", out var erro);
        Assert.False(ok);
        Assert.Contains("uma consulta", erro, StringComparison.OrdinalIgnoreCase);
    }
}
