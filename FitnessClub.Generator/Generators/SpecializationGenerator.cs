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
    /// Генерирует все контракты специализаций из каталога
    /// </summary>
    public static List<SpecializationEditDto> Generate() =>
        SpecializationCatalog.Names
            .Select(name => new SpecializationEditDto { Name = name })
            .ToList();
}