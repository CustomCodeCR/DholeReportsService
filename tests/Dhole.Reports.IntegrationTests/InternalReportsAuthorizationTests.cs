using Dhole.Reports.Api.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Security.Claims;

namespace Dhole.Reports.IntegrationTests;

[TestClass]
public sealed class InternalReportsAuthorizationTests
{
    private static readonly string Template = new('t', 40);
    private static readonly string Quote = new('q', 40);
    private static readonly string Tabular = new('x', 40);

    [TestMethod]
    public void KeysAreOperationSpecificAndFailClosed()
    {
        var keys = new[] { Template, Quote, Tabular };
        var operations = new[] { InternalReportsOperation.Template, InternalReportsOperation.QuoteGroup, InternalReportsOperation.Tabular };
        for (var i = 0; i < operations.Length; i++)
        for (var j = 0; j < keys.Length; j++)
            Assert.AreEqual(i == j, InternalReportsAuthorization.ValidKey(operations[i], keys[j], Template, Quote, Tabular));
        Assert.IsFalse(InternalReportsAuthorization.ValidKey(operations[0], Template, Template, Template, Tabular));
        Assert.IsFalse(InternalReportsAuthorization.ValidKey(operations[0], Template, Template, Quote, null));
        Assert.IsFalse(InternalReportsAuthorization.ValidKey(operations[0], "short", "short", Quote, Tabular));
        Assert.IsFalse(InternalReportsAuthorization.ValidKey(operations[0], null, Template, Quote, Tabular));
    }

    [TestMethod]
    public void RejectsHumanIdentityDuplicateHeadersAndLegacySharedKey()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Reports:InternalKeys:Template"] = Template,
            ["Reports:InternalKeys:QuoteGroup"] = Quote,
            ["Reports:InternalKeys:Tabular"] = Tabular,
            ["Reports:InternalServiceKey"] = new string('z', 40)
        }).Build();
        var http = new DefaultHttpContext();
        http.Request.Headers["X-Dhole-Service-Key"] = new string('z', 40);
        Assert.IsFalse(InternalReportsAuthorization.Allows(http, config, InternalReportsOperation.Template));
        http.Request.Headers["X-Dhole-Service-Key"] = Template;
        Assert.IsTrue(InternalReportsAuthorization.Allows(http, config, InternalReportsOperation.Template));
        http.Request.Headers["X-Dhole-Service-Key"] = new Microsoft.Extensions.Primitives.StringValues(new[] { Template, Template });
        Assert.IsFalse(InternalReportsAuthorization.Allows(http, config, InternalReportsOperation.Template));
        http.Request.Headers["X-Dhole-Service-Key"] = Template;
        http.Request.Headers["Authorization"] = "Bearer invalid";
        Assert.IsFalse(InternalReportsAuthorization.Allows(http, config, InternalReportsOperation.Template));
        http.Request.Headers.Remove("Authorization");
        http.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "user") }, "test"));
        Assert.IsFalse(InternalReportsAuthorization.Allows(http, config, InternalReportsOperation.Template));
    }
}
