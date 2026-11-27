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
    /// Генерирует заданное количество контрактов случайных специализаций
    /// </summary>
    public static List<SpecializationEditDto> Generate(int count)
    {
        var faker = new Faker<SpecializationEditDto>()
            .RuleFor(s => s.Name, f => f.PickRandom(SpecializationCatalog.Names));

        return faker.Generate(count);
    }
}