var builder = DistributedApplication.CreateBuilder(args);

const string dataBaseName = "FitnessClub";
var passwordDb = builder.AddParameter("PostgresPassword", true);

var fitnessClubDb = builder.AddPostgres("postgres", password: passwordDb)
    .WithPgAdmin()
    .AddDatabase(dataBaseName);

var nats = builder.AddNats("fitnessclub-nats")
    .WithJetStream();

var batchSize = builder.AddParameter("GeneratorBatchSize");
var payloadLimit = builder.AddParameter("GeneratorPayloadLimit");
var waitTime = builder.AddParameter("GeneratorWaitTime");
var natsStream = builder.AddParameter("NatsStream");
var natsSubjectPrefix = builder.AddParameter("NatsSubjectPrefix");

var api = builder.AddProject<Projects.FitnessClub_Server>("FitnessClubApi")
    .WithReference(fitnessClubDb, "Postgres")
    .WaitFor(fitnessClubDb)
    .WithReference(nats)
    .WaitFor(nats)
    .WithEnvironment("Nats:StreamName", natsStream)
    .WithEnvironment("Nats:SubjectPrefix", natsSubjectPrefix)
    .WithEndpoint("https", e => e.Port = 7121)
    .WithEndpoint("http", e => e.Port = 5121);

builder.AddProject<Projects.FitnessClub_Generator_Nats_Host>("FitnessClubGenerator")
    .WithReference(nats)
    .WaitFor(nats)
    .WithEnvironment("Generator:BatchSize", batchSize)
    .WithEnvironment("Generator:PayloadLimit", payloadLimit)
    .WithEnvironment("Generator:WaitTime", waitTime)
    .WithEnvironment("Nats:StreamName", natsStream)
    .WithEnvironment("Nats:SubjectPrefix", natsSubjectPrefix);

builder.AddProject<Projects.FitnessClub_Wasm>("fitnessclubclient")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints()
    .WithEndpoint("https", e => e.Port = 7170)
    .WithEndpoint("http",  e => e.Port = 5270);

builder.Build().Run();