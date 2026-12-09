using System.ComponentModel.DataAnnotations;
using FitnessClub.Domain.Enums;

namespace FitnessClub.Contracts.Dto;

/// <summary>
/// Объект Dto для редактирования тренеров
/// </summary>
public record TrainerEditDto
{
    /// <summary>
    /// Номер паспорта
    /// </summary>
    [Required(ErrorMessage = "Номер паспорта обязателен")]
    public required string PassportNumber { get; set; }

    /// <summary>
    /// Имя
    /// </summary>
    [Required(ErrorMessage = "Имя обязательно")]
    public required string FirstName { get; set; }

    /// <summary>
    /// Фамилия
    /// </summary>
    [Required(ErrorMessage = "Фамилия обязательна")]
    public required string LastName { get; set; }

    /// <summary>
    /// Отчество
    /// </summary>
    public string? MiddleName { get; set; }

    /// <summary>
    /// Пол тренера
    /// </summary>
    [EnumDataType(typeof(Gender))] 
    public Gender Gender { get; set; }

    /// <summary>
    /// Дата рождения
    /// </summary>
    public DateOnly DateOfBirth { get; set; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    [Required(ErrorMessage = "Номер телефона обязателен")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    public required string PhoneNumber { get; set; }

    /// <summary>
    /// Стаж тренера
    /// </summary>
    [Range(0, 60, ErrorMessage = "Стаж должен быть от 0 до 60 лет")]
    public int ExperienceYears { get; set; }

    /// <summary>
    /// Идентификатор специализации
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Некорректный ID специализации")]
    public int SpecializationId { get; set; }
}