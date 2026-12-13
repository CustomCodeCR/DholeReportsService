using Dhole.Reports.Api.Endpoints;
using Dhole.Reports.Application.Abstractions.Generation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Reports.IntegrationTests;

[TestClass]
public sealed class TabularGranularScopeTests
{
    [TestMethod]
    public async Task HumanGenerationRequiresDedicatedScopeAndInternalContractRemainsSeparate()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddAuthorization();
        builder.Services.AddScoped<IReportDocumentGenerator>(_ => throw new InvalidOperationException("Metadata only"));
        await using var app = builder.Build();
        app.MapTabularReportEndpoints();
        var routes = ((IEndpointRouteBuilder)app).DataSources.SelectMany(x => x.Endpoints).OfType<RouteEndpoint>().ToArray();
        var human = routes.Single(x => "/" + x.RoutePattern.RawText!.Trim('/') == "/api/reports/tabular/generate");
        var machine = routes.Single(x => "/" + x.RoutePattern.RawText!.Trim('/') == "/api/internal/reports/tabular/generate");
        CollectionAssert.AreEquivalent(new[] { "Scope:dhole.reports.tabular.generate" }, human.Metadata.GetOrderedMetadata<IAuthorizeData>()
            .Select(x => x.Policy).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray());
        Assert.IsNull(human.Metadata.GetMetadata<IAllowAnonymous>());
        Assert.IsNotNull(machine.Metadata.GetMetadata<IAllowAnonymous>());
    }
}
