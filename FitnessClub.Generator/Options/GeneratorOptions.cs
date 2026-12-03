using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Generator.Options;

/// <summary>
/// Параметры генерации контрактов
/// </summary>
public class GeneratorOptions
{
    /// <summary>
    /// Название секции в конфигурации
    /// </summary>
    public const string SectionName = "Generator";

    /// <summary>
    /// Размер пачки контрактов
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Параметр Generator:BatchSize должен быть больше 0")]
    public int BatchSize { get; set; }

    /// <summary>
    /// Общее число отправляемых контрактов
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Параметр Generator:PayloadLimit должен быть больше 0")]
    public int PayloadLimit { get; set; }

    /// <summary>
    /// Пауза между пачками в секундах
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "Параметр Generator:WaitTime не может быть отрицательным")]
    public int WaitTime { get; set; }
}