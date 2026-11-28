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
    /// Генерирует залы из каталога
    /// </summary>
    public static List<GymHallEditDto> Generate()
    {
        var faker = new Faker();
        return GymHallCatalog.Names
            .Select(name => new GymHallEditDto
            {
                Name = name,
                Capacity = faker.Random.Int(4, 30)
            })
            .ToList();
    }
}