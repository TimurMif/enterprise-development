using System.Net.Http.Json;

namespace FitnessClub.Wasm.Services;

/// <summary>
/// Универсальный сервис для CRUD-операций с REST API
/// </summary>
public class CrudApiService(HttpClient http)
{
    /// <summary>
    /// Получение всех записей указанного ресурса
    /// </summary>
    public async Task<List<TDto>> GetAllAsync<TDto>(string resource)
        => await http.GetFromJsonAsync<List<TDto>>($"api/{resource}") ?? [];

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<TDto?> GetByIdAsync<TDto>(string resource, int id)
        => await http.GetFromJsonAsync<TDto>($"api/{resource}/{id}");

    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task CreateAsync<TDto>(string resource, TDto dto)
    {
        using var response = await http.PostAsJsonAsync($"api/{resource}", dto);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task UpdateAsync<TDto>(string resource, int id, TDto dto)
    {
        using var response = await http.PutAsJsonAsync($"api/{resource}/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Удаление записи
    /// </summary>
    public async Task DeleteAsync(string resource, int id)
    {
        using var response = await http.DeleteAsync($"api/{resource}/{id}");
        response.EnsureSuccessStatusCode();
    }
}