using Bogus;
using FitnessClub.Contracts.Dto;
using FitnessClub.Generator.Data;

namespace FitnessClub.Generator.Generators;

/// <summary>
/// Генератор спортивных залов фитнес-клуба
/// </summary>
public static class GymHallGenerator
{
    /// <summary>
    /// Выбирает случайное название из списка доступных и удаляет его оттуда
    /// </summary>
    private static string PickAndRemove(Faker f, List<string> availableNames)
    {
        var idx = f.Random.Number(0, availableNames.Count - 1);
        var name = availableNames[idx];
        availableNames.RemoveAt(idx);
        return name;
    }
    
    /// <summary>
    /// Генерирует заданное количество залов с уникальными названиями
    /// </summary>
    public static List<GymHallEditDto> Generate(int count)
    {
        var availableNames = new List<string>(GymHallCatalog.Names);

        return new Faker<GymHallEditDto>()
            .RuleFor(h => h.Name, f => PickAndRemove(f, availableNames))
            .RuleFor(h => h.Capacity, f => f.Random.Int(2, 30))
            .Generate(count);
    }

}