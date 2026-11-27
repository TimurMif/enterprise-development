using Bogus;
using FitnessClub.Contracts.Dto;
using FitnessClub.Generator.Data;

namespace FitnessClub.Generator.Generators;

/// <summary>
/// Генератор случайных тренировок фитнес-клуба
/// </summary>
public static class TrainingSessionGenerator
{
    private static readonly TimeSpan[] _durations =
    [
        TimeSpan.FromMinutes(60),
        TimeSpan.FromMinutes(90)
    ];

    /// <summary>
    /// Генерирует заданное количество случайных тренировок
    /// </summary>
    public static List<TrainingSessionEditDto> Generate(int count, int clientCount, int trainerCount) =>
        new Faker<TrainingSessionEditDto>("ru")
            .RuleFor(s => s.ClientId, f => f.Random.Int(1, clientCount))
            .RuleFor(s => s.TrainerId, f => f.Random.Int(1, trainerCount))
            .RuleFor(s => s.GymHallId, f => f.Random.Int(1, GymHallCatalog.Names.Length))
            .RuleFor(s => s.DateTime, f => DateTime.UtcNow.Date
                .AddDays(f.Random.Int(-30, 30))
                .AddHours(f.Random.Int(8, 21)))
            .RuleFor(s => s.Duration, f => f.PickRandom(_durations))
            .RuleFor(s => s.IsTrial, f => f.Random.Bool(0.2f))
            .Generate(count);
}