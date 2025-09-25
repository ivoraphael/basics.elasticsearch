using Elastic.CommonSchema.Serilog;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Filters;
using Serilog.Sinks.Elasticsearch;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information() // nível global mínimo
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning) // ignora logs triviais do Microsoft
    .MinimumLevel.Override("System", LogEventLevel.Warning)    // ignora logs triviais do System
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ApplicationName", $"MyApp - {Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")}")
    .Enrich.WithCorrelationId()
    .Enrich.WithExceptionDetails()
    // Filtra apenas os logs manuais que contém a propriedade "ApplicationName"
    .Filter.ByIncludingOnly(evt => evt.Properties.ContainsKey("ApplicationName"))
    // Envia para Elasticsearch
    .WriteTo.Async(writeTo => writeTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(builder.Configuration["ElasticsearchSettings:uri"]))
    {
        AutoRegisterTemplate = true,
        IndexFormat = builder.Configuration["ElasticsearchSettings:defaultIndex"],
        BatchAction = ElasticOpType.Create,
        CustomFormatter = new EcsTextFormatter(),
        ModifyConnectionSettings = x => x.BasicAuthentication(
            builder.Configuration["ElasticsearchSettings:username"],
            builder.Configuration["ElasticsearchSettings:password"])
    }))
    // Envia para console
    .WriteTo.Async(writeTo => writeTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"))
    .CreateLogger();

// Substitui os providers do .NET
builder.Logging.ClearProviders();
builder.Host.UseSerilog(Log.Logger, true);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () =>
{
    Log.Information("Log enviado ao Elasticsearch em {Time}", DateTime.UtcNow);
    return "Hello Elastic!";
}).WithOpenApi();

app.Run();