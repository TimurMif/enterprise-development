using Bogus;
using FitnessClub.Contracts.Dto;
using FitnessClub.Generator.Data;

namespace FitnessClub.Generator.Generators;

/// <summary>
/// Генератор специализаций
/// </summary>
public static class SpecializationGenerator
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
    /// Генерирует заданное количество контрактов случайных специализаций
    /// </summary>
    public static List<SpecializationEditDto> Generate(int count)
    {
        var availableNames = new List<string>(SpecializationCatalog.Names);

        return new Faker<SpecializationEditDto>()
            .RuleFor(s => s.Name, f => PickAndRemove(f, availableNames))
            .Generate(count);
    }
}