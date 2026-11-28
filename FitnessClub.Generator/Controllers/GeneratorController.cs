using System.ComponentModel.DataAnnotations;
using FitnessClub.Contracts.Dto;
using FitnessClub.Generator.Generators;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClub.Generator.Controllers;

/// <summary>
/// Контроллер для просмотра данных, которые создают генераторы
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class GeneratorController : ControllerBase
{
    /// <summary>
    /// Все специализации из каталога
    /// </summary>
    [HttpGet("specializations")]
    public ActionResult<List<SpecializationEditDto>> GetSpecializations() =>
        Ok(SpecializationGenerator.Generate());

    /// <summary>
    /// Все залы из каталога со случайной вместимостью
    /// </summary>
    [HttpGet("gym-halls")]
    public ActionResult<List<GymHallEditDto>> GetGymHalls() =>
        Ok(GymHallGenerator.Generate());

    /// <summary>
    /// Случайные клиенты
    /// </summary>
    [HttpGet("clients")]
    public ActionResult<List<ClientEditDto>> GetClients([FromQuery, Range(1, 1000)] int count = 5) =>
        Ok(ClientGenerator.Generate(count));

    /// <summary>
    /// Случайные тренеры
    /// </summary>
    [HttpGet("trainers")]
    public ActionResult<List<TrainerEditDto>> GetTrainers([FromQuery, Range(1, 1000)] int count = 5) =>
        Ok(TrainerGenerator.Generate(count));

    /// <summary>
    /// Случайные тренировки
    /// </summary>
    [HttpGet("training-sessions")]
    public ActionResult<List<TrainingSessionEditDto>> GetTrainingSessions(
        [FromQuery, Range(1, 1000)] int count = 5,
        [FromQuery, Range(1, 1000)] int clientCount = 10,
        [FromQuery, Range(1, 1000)] int trainerCount = 10) =>
        Ok(TrainingSessionGenerator.Generate(count, clientCount, trainerCount));
}