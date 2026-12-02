using System.Text.Json;
using Dhole.Reports.Persistence.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.Reports.UnitTests;

[TestClass]
public sealed class AnalyticsChangeTests
{
    [TestMethod]
    public void ReportHintsExcludeRawReportAndTrackingContent()
    {
        Assert.IsFalse(AnalyticsChange.IsEnabled(null));
        var id = Guid.NewGuid();
        var message = AnalyticsChange.Create("content-event",id,"created",DateTimeOffset.UtcNow);
        using var doc = JsonDocument.Parse(message.PayloadJson);
        Assert.AreEqual(id,doc.RootElement.GetProperty("recordId").GetGuid());
        Assert.IsTrue(doc.RootElement.EnumerateObject().Select(x=>x.Name).ToHashSet().SetEquals(
            new[]{"eventId","sourceService","eventName","schemaVersion","occurredAtUtc","entityKind","recordId","action"}));
        Assert.ThrowsExactly<ArgumentException>(()=>AnalyticsChange.Create("submission",id,"updated",DateTimeOffset.UtcNow));
        var config = new ConfigurationBuilder().Build();
        Assert.AreEqual(AnalyticsChange.StreamName,AnalyticsChange.ResolveStream(config));
        config["Redis:AnalyticsIngestion:StreamName"]="dhole.reports.events";
        Assert.ThrowsExactly<InvalidOperationException>(()=>AnalyticsChange.ResolveStream(config));
    }
}
