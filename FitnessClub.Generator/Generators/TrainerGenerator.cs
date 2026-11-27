using Bogus;
using FitnessClub.Contracts.Dto;
using FitnessClub.Domain.Enums;
using FitnessClub.Generator.Data;

namespace FitnessClub.Generator.Generators;

/// <summary>
/// Генератор случайных тренеров фитнес-клуба
/// </summary>
public static class TrainerGenerator
{
    /// <summary>
    /// Генерирует заданное количество случайных тренеров.
    /// </summary>
    public static List<TrainerEditDto> Generate(int count)
    {
        return new Faker<TrainerEditDto>("ru")
            .RuleFor(t => t.Gender, f => f.Random.Bool() ? Gender.Male : Gender.Female)
            .RuleFor(t => t.FirstName, (f, t) => t.Gender == Gender.Male
                ? f.Name.FirstName(Bogus.DataSets.Name.Gender.Male)
                : f.Name.FirstName(Bogus.DataSets.Name.Gender.Female))
            .RuleFor(t => t.LastName, (f, t) => t.Gender == Gender.Male
                ? f.Name.LastName(Bogus.DataSets.Name.Gender.Male)
                : f.Name.LastName(Bogus.DataSets.Name.Gender.Female))
            .RuleFor(t => t.MiddleName, (f, t) => t.Gender == Gender.Male
                ? f.PickRandom(MiddleNames.Male)
                : f.PickRandom(MiddleNames.Female))
            .RuleFor(t => t.PassportNumber, f => $"4001 {f.Random.Int(100000, 999999)}")
            .RuleFor(t => t.PhoneNumber, f => f.Phone.PhoneNumber("+7 (9##) ###-##-##"))
            .RuleFor(t => t.DateOfBirth, f => DateOnly.FromDateTime(
                f.Date.Between(DateTime.Now.AddYears(-65), DateTime.Now.AddYears(-22))))
            .RuleFor(t => t.ExperienceYears, f => f.Random.Int(1, 25))
            .RuleFor(t => t.SpecializationId, f => f.Random.Int(1, SpecializationCatalog.Names.Length))
            .Generate(count);
    }
}