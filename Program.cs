using Azure.Storage.Blobs;
using FNAzureNetflix;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

var environment = builder.Environment;

if (environment.IsDevelopment())
{
    // Cache em memória para desenvolvimento
    builder.Services.AddDistributedMemoryCache();
}
else
{
    // Redis para produção
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration["Redis:ConnectionString"];
        options.InstanceName = "MinhaApp:";
    });
}

builder.Services.AddSingleton<CosmosClient>(sp =>
{
    var configuration = builder.Configuration;
    var connectionString = configuration["CosmosDBConnection"];

    return new CosmosClient(connectionString, new CosmosClientOptions
    {
        ConnectionMode = ConnectionMode.Gateway
    });
});


builder.Services.AddSingleton(sp =>
{
    var configuration = builder.Configuration;
    var connectionString = configuration["StorageConnectionString"];

    return new BlobServiceClient(connectionString);
});

builder.Services.AddSingleton<ICosmosService, CosmosService>();
builder.Services.AddSingleton<IBlobService, BlobService>();
builder.Services.AddSingleton<ITicketService, TicketService>();

builder.Build().Run();
