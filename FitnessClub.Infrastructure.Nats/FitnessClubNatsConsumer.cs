using System.Text.Json;
using FitnessClub.Contracts.Dto;
using FitnessClub.Contracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NATS.Client.Core;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.Infrastructure.Nats;

/// <summary>
/// Служба чтения контрактов из stream Nats и сохранения их в базу данных
/// </summary>
public class FitnessClubNatsConsumer(
    INatsConnection connection,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<FitnessClubNatsConsumer> logger) : BackgroundService
{
    private const string ConsumerName = "fitnessclub-server";

    private readonly string _streamName = configuration["Nats:StreamName"]
        ?? throw new KeyNotFoundException("Отсутствует секция Nats:StreamName в конфигурации");
    private readonly string _subjectPrefix = configuration["Nats:SubjectPrefix"]
        ?? throw new KeyNotFoundException("Отсутствует секция Nats:SubjectPrefix в конфигурации");

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Ошибка при чтении из Nats, повтор через 5 сек.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Подключается к stream и обрабатывает сообщения по порядку публикации
    /// </summary>
    private async Task ConsumeAsync(CancellationToken ct)
    {
        await connection.ConnectAsync();
        var context = connection.CreateJetStreamContext();
        await context.CreateOrUpdateStreamAsync(new StreamConfig(_streamName, [$"{_subjectPrefix}.>"]), ct);
        var consumer = await context.CreateOrUpdateConsumerAsync(_streamName,
            new ConsumerConfig(ConsumerName)
            {
                DeliverPolicy = ConsumerConfigDeliverPolicy.All,
                AckPolicy = ConsumerConfigAckPolicy.Explicit
            }, ct);

        logger.LogInformation("Consumer {consumer} подключён к stream {stream}", ConsumerName, _streamName);

        await foreach (var message in consumer.ConsumeAsync<byte[]>(cancellationToken: ct))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                await HandleAsync(message.Subject, message.Data!, scope.ServiceProvider);
                await message.AckAsync(cancellationToken: ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Не удалось обработать сообщение из {subject}", message.Subject);
                await message.AckTerminateAsync(cancellationToken: ct);
            }
        }
    }

    /// <summary>
    /// Определяет тип контракта по subject и сохраняет пакет
    /// </summary>
    private async Task HandleAsync(string subject, byte[] data, IServiceProvider services)
    {
        switch (subject[(_subjectPrefix.Length + 1)..])
        {
            case "specialization":
                await SaveSpecializationsAsync(Read<SpecializationEditDto>(data), services);
                break;
            case "gymhall":
                await SaveGymHallsAsync(Read<GymHallEditDto>(data), services);
                break;
            case "trainer":
                var trainers = services.GetRequiredService<ITrainerService>();
                await SaveAsync("Тренеры", Read<TrainerEditDto>(data), async d => await trainers.CreateAsync(d));
                break;
            case "client":
                var clients = services.GetRequiredService<IClientService>();
                await SaveAsync("Клиенты", Read<ClientEditDto>(data), async d => await clients.CreateAsync(d));
                break;
            case "trainingsession":
                var sessions = services.GetRequiredService<ITrainingSessionService>();
                await SaveAsync("Тренировки", Read<TrainingSessionEditDto>(data), async d => await sessions.CreateAsync(d));
                break;
            default:
                logger.LogWarning("Неизвестный subject {subject}", subject);
                break;
        }
    }

    /// <summary>
    /// Сохранение специализаций
    /// </summary>
    private async Task SaveSpecializationsAsync(List<SpecializationEditDto> batch, IServiceProvider services)
    {
        var service = services.GetRequiredService<ISpecializationService>();
        var names = (await service.GetAllAsync()).Select(s => s.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var saved = 0;
        foreach (var dto in batch.Where(d => names.Add(d.Name)))
        {
            await service.CreateAsync(dto);
            saved++;
        }
        logger.LogInformation("Специализации: получено {total}, сохранено {saved}, пропущено дублей {skipped}",
            batch.Count, saved, batch.Count - saved);
    }

    /// <summary>
    /// Сохранение залов
    /// </summary>
    private async Task SaveGymHallsAsync(List<GymHallEditDto> batch, IServiceProvider services)
    {
        var service = services.GetRequiredService<IGymHallService>();
        var names = (await service.GetAllAsync()).Select(h => h.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var saved = 0;
        foreach (var dto in batch.Where(d => names.Add(d.Name)))
        {
            await service.CreateAsync(dto);
            saved++;
        }
        logger.LogInformation("Залы: получено {total}, сохранено {saved}, пропущено дублей {skipped}",
            batch.Count, saved, batch.Count - saved);
    }

    /// <summary>
    /// Сохранение пакет контрактов
    /// </summary>
    private async Task SaveAsync<T>(string name, List<T> batch, Func<T, Task<object?>> create)
    {
        var saved = 0;
        foreach (var dto in batch)
            if (await create(dto) is not null)
                saved++;

        logger.LogInformation("{name}: получено {total}, сохранено {saved}", name, batch.Count, saved);
    }

    private static List<T> Read<T>(byte[] data) => JsonSerializer.Deserialize<List<T>>(data) ?? [];
}