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

builder.AddDotnetProject("FitnessClubApi", "../FitnessClub.Server/FitnessClub.Server.csproj")
    .WithReference(fitnessClubDb, "Postgres")
    .WaitFor(fitnessClubDb)
    .WithReference(nats)
    .WaitFor(nats)
    .WithEnvironment("Nats:StreamName", natsStream)
    .WithEnvironment("Nats:SubjectPrefix", natsSubjectPrefix);

builder.AddDotnetProject("FitnessClubGenerator", "../FitnessClub.Generator.Nats.Host/FitnessClub.Generator.Nats.Host.csproj")
    .WithReference(nats)
    .WaitFor(nats)
    .WithEnvironment("Generator:BatchSize", batchSize)
    .WithEnvironment("Generator:PayloadLimit", payloadLimit)
    .WithEnvironment("Generator:WaitTime", waitTime)
    .WithEnvironment("Nats:StreamName", natsStream)
    .WithEnvironment("Nats:SubjectPrefix", natsSubjectPrefix);

builder.Build().Run();