using System.Net.Http.Json;
using FitnessClub.Contracts.Dto;

namespace FitnessClub.Wasm.Services;

/// <summary>
/// Сервис для выполнения аналитических запросов
/// </summary>
public class AnalyticsService(HttpClient http)
{
    /// <summary>
    /// Получение тренеров со стажем не менее 5 лет
    /// </summary>
    public async Task<List<TrainerDto>> GetExperiencedTrainersAsync()
    {
        var response = await http.GetAsync("api/Analytics/experienced-trainers");
        
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            return [];
            
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<TrainerDto>>() ?? [];
    }

    /// <summary>
    /// Проверка доступности зала в указанное время
    /// </summary>
    public async Task<bool> CheckHallAvailabilityAsync(int hallId, DateTime checkTime)
    {
        var checkTimeUtc = checkTime.ToUniversalTime().ToString("o");
        var response = await http.GetAsync($"api/Analytics/hall-availability?hallId={hallId}&checkTime={checkTimeUtc}");
        
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<bool>();
    }

    /// <summary>
    /// Получение клиентов с просроченным абонементом на указанную дату
    /// </summary>
    public async Task<List<ClientDto>> GetExpiredSubscriptionsAsync(DateOnly date)
    {
        var response = await http.GetAsync($"api/Analytics/expired-subscriptions?date={date:yyyy-MM-dd}");
        
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            return [];
            
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<ClientDto>>() ?? [];
    }

    /// <summary>
    /// Получение тренировок в зале за указанный месяц
    /// </summary>
    public async Task<List<TrainingSessionDto>> GetSessionsByHallMonthAsync(int hallId, int year, int month)
    {
        var response = await http.GetAsync($"api/Analytics/sessions-by-hall-month?hallId={hallId}&year={year}&month={month}");
        
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            return [];
            
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<TrainingSessionDto>>() ?? [];
    }

    /// <summary>
    /// Получение топ-5 популярных тренеров
    /// </summary>
    public async Task<List<PopularTrainerDto>> GetTop5TrainersAsync()
    {
        var response = await http.GetAsync("api/Analytics/top-5-trainers");
        
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
            return [];
            
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PopularTrainerDto>>() ?? [];
    }
}