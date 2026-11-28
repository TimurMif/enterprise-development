using System.Text.Json;
using FitnessClub.Contracts.Dto;
using FitnessClub.Generator.Services;
using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using NATS.Net;

namespace FitnessClub.Generator.Nats.Host;

/// <summary>
/// Отправка контрактов в stream Nats
/// </summary>
public class FitnessClubNatsProducer(
    IConfiguration configuration,
    INatsConnection connection,
    ILogger<FitnessClubNatsProducer> logger) : IProducerService
{
    private const int MaxConnectAttempts = 10;

    private static readonly Dictionary<Type, string> _subjectSuffixes = new()
    {
        [typeof(SpecializationEditDto)] = "specialization",
        [typeof(GymHallEditDto)] = "gymhall",
        [typeof(TrainerEditDto)] = "trainer",
        [typeof(ClientEditDto)] = "client",
        [typeof(TrainingSessionEditDto)] = "trainingsession"
    };

    private readonly string _streamName = configuration["Nats:StreamName"]
        ?? throw new KeyNotFoundException("Отсутствует секция Nats:StreamName в конфигурации");
    private readonly string _subjectPrefix = configuration["Nats:SubjectPrefix"]
        ?? throw new KeyNotFoundException("Отсутствует секция Nats:SubjectPrefix в конфигурации");

    private INatsJSContext? _context;

    /// <inheritdoc/>
    public async Task SendAsync<T>(IList<T> batch, CancellationToken cancellationToken = default)
    {
        if (!_subjectSuffixes.TryGetValue(typeof(T), out var suffix))
            throw new ArgumentException($"Неизвестный тип контракта {typeof(T).Name}");

        var context = await GetContextAsync(cancellationToken);
        var subject = $"{_subjectPrefix}.{suffix}";

        var ack = await context.PublishAsync(subject, JsonSerializer.SerializeToUtf8Bytes(batch),
            cancellationToken: cancellationToken);
        ack.EnsureSuccess();

        logger.LogInformation("Отправлен пакет из {count} контрактов {type} в {subject}",
            batch.Count, typeof(T).Name, subject);
    }

    /// <summary>
    /// Подключается к Nats и создаёт stream
    /// </summary>
    private async Task<INatsJSContext> GetContextAsync(CancellationToken cancellationToken)
    {
        if (_context is not null) return _context;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await connection.ConnectAsync();
                var context = connection.CreateJetStreamContext();
                await context.CreateOrUpdateStreamAsync(
                    new StreamConfig(_streamName, [$"{_subjectPrefix}.>"]), cancellationToken);

                logger.LogInformation("Подключение к Nats установлено, stream {stream} готов", _streamName);
                return _context = context;
            }
            catch (Exception ex) when (attempt < MaxConnectAttempts && !cancellationToken.IsCancellationRequested)
            {
                var delay = TimeSpan.FromSeconds(Math.Min(2 * attempt, 10));
                logger.LogWarning(ex, "Попытка подключения к Nats {attempt}/{max} не удалась, повтор через {delay} сек.",
                    attempt, MaxConnectAttempts, delay.TotalSeconds);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }
}