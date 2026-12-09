using System.ComponentModel.DataAnnotations;
using FitnessClub.Domain.Enums;

namespace FitnessClub.Contracts.Dto;

/// <summary>
/// Объект Dto для редактирования клиента
/// </summary>
public record ClientEditDto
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
    /// Пол клиента
    /// </summary>
    [EnumDataType(typeof(Gender), ErrorMessage = "Некорректное значение пола")]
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
    /// Дата начала абонемента
    /// </summary>
    public DateOnly SubscriptionStartDate { get; set; }
    
    /// <summary>
    /// Дата окончания абонемента
    /// </summary>
    public DateOnly SubscriptionEndDate { get; set; }
}