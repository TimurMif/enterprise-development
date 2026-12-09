using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Contracts.Dto;

/// <summary>
/// Объект Dto для редактирования параметров зала тренировок
/// </summary>
public record GymHallEditDto
{
    /// <summary>
    /// Название зала
    /// </summary>
    [Required(ErrorMessage = "Название зала обязательно")]
    public required string Name { get; set; }
    
    /// <summary>
    /// Вместимость зала
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Вместимость должна быть больше нуля")]
    public int Capacity { get; set; }
}