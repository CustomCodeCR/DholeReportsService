using System.Security.Cryptography;
using System.Text;

namespace Dhole.Reports.Api.Authorization;

public enum InternalReportsOperation { Template, QuoteGroup, Tabular }

// Machine capabilities are independent from human JWT roles and from the retired shared key.
public static class InternalReportsAuthorization
{
    public const string TemplateScope = "dhole.reports.internal.templates.generate";
    public const string QuoteGroupScope = "dhole.reports.internal.quote-groups.generate";
    public const string TabularScope = "dhole.reports.internal.tabular.generate";

    public static bool Allows(HttpContext context, IConfiguration configuration, InternalReportsOperation operation)
    {
        if (context.User.Identity?.IsAuthenticated == true || context.Request.Headers.ContainsKey("Authorization"))
            return false;
        var header = configuration["Reports:InternalServiceKeyHeader"] ?? "X-Dhole-Service-Key";
        if (string.IsNullOrWhiteSpace(header)) return false;
        var supplied = context.Request.Headers[header];
        return supplied.Count == 1 && ValidKey(operation, supplied[0],
            configuration["Reports:InternalKeys:Template"],
            configuration["Reports:InternalKeys:QuoteGroup"],
            configuration["Reports:InternalKeys:Tabular"]);
    }

    public static bool ValidKey(InternalReportsOperation operation, string? supplied, string? template, string? quoteGroup, string? tabular)
    {
        var keys = new[] { template, quoteGroup, tabular };
        if (keys.Any(key => string.IsNullOrWhiteSpace(key) || key.Length < 32) ||
            keys.Distinct(StringComparer.Ordinal).Count() != keys.Length ||
            string.IsNullOrWhiteSpace(supplied))
            return false;

        var expected = operation switch
        {
            InternalReportsOperation.Template => template,
            InternalReportsOperation.QuoteGroup => quoteGroup,
            InternalReportsOperation.Tabular => tabular,
            _ => null
        };
        if (expected is null) return false;
        return CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(supplied)),
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)));
    }
}
