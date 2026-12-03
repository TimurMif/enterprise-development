using FitnessClub.Generator.Nats.Host;
using FitnessClub.Generator.Options;
using FitnessClub.Generator.Services;
using Microsoft.AspNetCore.Builder;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNatsClient("fitnessclub-nats");

builder.Services.AddOptions<GeneratorOptions>()
    .BindConfiguration(GeneratorOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IProducerService, FitnessClubNatsProducer>();
builder.Services.AddHostedService<GeneratorService>();
builder.Services.AddControllers()
    .AddApplicationPart(typeof(FitnessClub.Generator.Controllers.GeneratorController).Assembly);
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();