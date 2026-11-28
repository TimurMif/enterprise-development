using FitnessClub.Generator.Nats.Host;
using FitnessClub.Generator.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddNatsClient("fitnessclub-nats");
builder.Services.AddScoped<IProducerService, FitnessClubNatsProducer>();
builder.Services.AddHostedService<GeneratorService>();

builder.Build().Run();