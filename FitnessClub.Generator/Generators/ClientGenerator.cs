using Bogus;
using FitnessClub.Contracts.Dto;
using FitnessClub.Domain.Enums;
using FitnessClub.Generator.Data;

namespace FitnessClub.Generator.Generators;

/// <summary>
/// Генератор случайных клиентов фитнес-клуба
/// </summary>
public static class ClientGenerator
{
    /// <summary>
    /// Генерирует заданное количество случайных клиентов
    /// </summary>
    public static List<ClientEditDto> Generate(int count)
    {
        var faker = new Faker<ClientEditDto>("ru")
            .RuleFor(c => c.Gender, f => f.Random.Bool() ? Gender.Male : Gender.Female)
            .RuleFor(c => c.FirstName, (f, c) => c.Gender == Gender.Male
                ? f.Name.FirstName(Bogus.DataSets.Name.Gender.Male)
                : f.Name.FirstName(Bogus.DataSets.Name.Gender.Female))
            .RuleFor(c => c.LastName, (f, c) => c.Gender == Gender.Male
                ? f.Name.LastName(Bogus.DataSets.Name.Gender.Male)
                : f.Name.LastName(Bogus.DataSets.Name.Gender.Female))
            .RuleFor(c => c.MiddleName, (f, c) => c.Gender == Gender.Male
                ? f.PickRandom(MiddleNames.Male)
                : f.PickRandom(MiddleNames.Female))
            .RuleFor(c => c.DateOfBirth, f => DateOnly.FromDateTime(f.Date.Between(DateTime.Now.AddYears(-70), DateTime.Now.AddYears(-18))))
            .RuleFor(c => c.PassportNumber, f => $"4000 {f.Random.Int(100000, 999999)}")
            .RuleFor(c => c.PhoneNumber, f => f.Phone.PhoneNumber("+7 (9##) ###-##-##"))
            .RuleFor(c => c.SubscriptionStartDate, f => DateOnly.FromDateTime(f.Date.Past(1)))
            .RuleFor(c => c.SubscriptionEndDate, f => DateOnly.FromDateTime(f.Date.Future(1)));

        return faker.Generate(count);
    }
}