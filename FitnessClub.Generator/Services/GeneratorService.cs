using FitnessClub.Generator.Generators;
using FitnessClub.Generator.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessClub.Generator.Services;

/// <summary>
/// Служба для генерации и отправки контрактов
/// </summary>
public class GeneratorService(
    IOptions<GeneratorOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<GeneratorService> logger) : BackgroundService
{

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var setup = options.Value;
        
        logger.LogInformation(
            "Начинаем отправку {total} сообщений с интервалом {time} сек. по {batch} сообщений в пакете",
            setup.PayloadLimit, setup.WaitTime, setup.BatchSize);

        var counter = 0;
        using var scope = scopeFactory.CreateScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();

        await producer.SendAsync(SpecializationGenerator.Generate(), stoppingToken);
        await producer.SendAsync(GymHallGenerator.Generate(), stoppingToken);

        while (counter < setup.PayloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var clients = ClientGenerator.Generate(setup.BatchSize);
            var trainers = TrainerGenerator.Generate(setup.BatchSize);
            var sessions = TrainingSessionGenerator.Generate(
                setup.BatchSize, counter + setup.BatchSize, counter + setup.BatchSize);

            await producer.SendAsync(clients, stoppingToken);
            await producer.SendAsync(trainers, stoppingToken);
            await producer.SendAsync(sessions, stoppingToken);

            await Task.Delay(TimeSpan.FromSeconds(setup.WaitTime), stoppingToken);
            counter += setup.BatchSize;
        }

        logger.LogInformation(
            "Завершена отправка {total} сообщений с интервалом {time} сек. по {batch} сообщений в пакете",
            setup.PayloadLimit, setup.WaitTime, setup.BatchSize);
    }
}