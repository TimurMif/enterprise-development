using FitnessClub.Generator.Generators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Generator.Services;

/// <summary>
/// Служба для генерации и отправки контрактов
/// </summary>
public class GeneratorService(IConfiguration configuration, IServiceScopeFactory scopeFactory, ILogger<GeneratorService> logger) : BackgroundService
{
    private readonly string _batchSize = configuration.GetSection("Generator")["BatchSize"] ?? throw new KeyNotFoundException("Отсутствует секция Generator:BatchSize в конфигурации");
    private readonly string _payloadLimit = configuration.GetSection("Generator")["PayloadLimit"] ?? throw new KeyNotFoundException("Отсутствует секция Generator:PayloadLimit в конфигурации");
    private readonly string _waitTime = configuration.GetSection("Generator")["WaitTime"] ?? throw new KeyNotFoundException("Отсутствует секция Generator:WaitTime в конфигурации");
    
    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Начинаем отправку {total} сообщений с интервалом {time} сек. по {batch} сообщений в пакете", _payloadLimit, _waitTime, _batchSize);

        if (!int.TryParse(_batchSize, out var batchSize)) 
            throw new FormatException("Не удалось преобразовать BatchSize в целое число");
        if (!int.TryParse(_payloadLimit, out var payloadLimit)) 
            throw new FormatException("Не удалось преобразовать PayloadLimit в целое число");
        if (!int.TryParse(_waitTime, out var waitTime)) 
            throw new FormatException("Не удалось преобразовать WaitTime в целое число");

        var counter = 0;
        using var scope = scopeFactory.CreateScope();
        var producer = scope.ServiceProvider.GetRequiredService<IProducerService>();
        
        await producer.SendAsync(SpecializationGenerator.Generate(), stoppingToken);
        await producer.SendAsync(GymHallGenerator.Generate(), stoppingToken);
        
        while (counter < payloadLimit && !stoppingToken.IsCancellationRequested)
        {
            var clients = ClientGenerator.Generate(batchSize);
            var trainers = TrainerGenerator.Generate(batchSize);
            var sessions = TrainingSessionGenerator.Generate(batchSize, counter + batchSize, counter + batchSize);
            
            await producer.SendAsync(clients, stoppingToken);
            await producer.SendAsync(trainers, stoppingToken);
            await producer.SendAsync(sessions, stoppingToken);
            
            await Task.Delay(waitTime * 1000, stoppingToken);
            counter += batchSize;
        }
        
        logger.LogInformation("Завершена отправка {total} сообщений с интервалом {time} сек. по {batch} сообщений в пакете", _payloadLimit, _waitTime, _batchSize);
    }
}