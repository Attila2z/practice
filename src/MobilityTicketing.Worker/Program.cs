using MobilityTicketing.Application;
using MobilityTicketing.Infrastructure;
using MobilityTicketing.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<ReadModelProjectionWorker>();

var host = builder.Build();
host.Run();
