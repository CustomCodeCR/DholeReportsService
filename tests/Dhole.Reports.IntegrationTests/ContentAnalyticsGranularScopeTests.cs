using Dhole.Reports.Api.Endpoints;
using Dhole.Reports.Persistence.DbContexts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Reports.IntegrationTests;

[TestClass]
public sealed class ContentAnalyticsGranularScopeTests
{
    [TestMethod]
    public async Task AnalyticsReadsRequireIndependentPolicies()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAuthorization();
        builder.Services.AddScoped<ServiceDbContext>(_ => throw new InvalidOperationException("Metadata only"));
        await using var app = builder.Build();
        app.MapContentAnalyticsEndpoints();
        var routes = ((IEndpointRouteBuilder)app).DataSources.SelectMany(x => x.Endpoints).OfType<RouteEndpoint>().ToArray();
        var expected = new[] { "summary", "pages", "campaigns", "forms", "interactions" };
        Assert.AreEqual(expected.Length, routes.Length);
        foreach (var name in expected)
        {
            var route = routes.Single(x => "/" + x.RoutePattern.RawText!.Trim('/') == "/api/reports/content-analytics/" + name);
            CollectionAssert.AreEquivalent(new[] { "Scope:dhole.reports.content-analytics." + name + ".view" }, route.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .Select(x => x.Policy).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray());
            Assert.IsNull(route.Metadata.GetMetadata<IAllowAnonymous>());
        }
    }
}
