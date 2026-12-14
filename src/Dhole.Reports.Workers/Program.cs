using CustomCodeFramework.Redis.DependencyInjection;
using CustomCodeFramework.Redis.Streams.DependencyInjection;
using Dhole.Reports.Persistence.DependencyInjection;
using Dhole.Reports.Workers.Streams;
using Dhole.Reports.Workers.Realtime;

var contentRoot = Path.Combine(Directory.GetCurrentDirectory(), "src", "Dhole.Reports.Workers");
if (!Directory.Exists(contentRoot)) contentRoot = Directory.GetCurrentDirectory();
var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { Args = args, ContentRootPath = contentRoot });
builder.Configuration.Sources.Clear();
builder.Configuration.SetBasePath(contentRoot)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddCustomCodeRedis(builder.Configuration);
builder.Services.AddCustomCodeRedisStreams(builder.Configuration);
builder.Services.AddCustomCodeRedisStreamConsumerBackgroundService();
builder.Services.AddHostedService<ReportsRealtimeOutboxPublisher>();
builder.Services.AddCustomCodeRedisStreamHandler<PageViewedStreamHandler>();
builder.Services.AddCustomCodeRedisStreamHandler<FormSubmittedStreamHandler>();
builder.Services.AddCustomCodeRedisStreamHandler<InteractionClickedStreamHandler>();
builder.Services.AddCustomCodeRedisStreamHandler<MeetingRequestedStreamHandler>();

Dhole.WorkerHealth.WorkerReadiness.Install(builder.Services, "reports-workers");
Dhole.WorkerHealth.StreamReadiness.Install(builder.Services, builder.Configuration);
if (Dhole.Reports.Persistence.Messaging.ReportsRealtimeInvalidation.IsEnabled(builder.Configuration))
    Dhole.WorkerHealth.WorkerReadiness.Require("realtime-outbox", 120);
var host = builder.Build();
await host.RunAsync();
