var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var sql = builder
    .AddAzureSqlServer("sql")
    .RunAsContainer();

var commerceDb = sql.AddDatabase("commerce");

var apiService = builder
    .AddProject<Projects.AgenticCommerce_ApiService>("apiservice")
    .WithReference(commerceDb)
    .WaitFor(commerceDb)
    .WithHttpHealthCheck("/health");

builder
    .AddProject<Projects.AgenticCommerce_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();