namespace FitnessClub.Generator.Services;

/// <summary>
/// Служба отправки сгенерированных контрактов в брокер сообщений
/// </summary>
public interface IProducerService
{
    /// <summary>
    /// Отправляет коллекцию контрактов
    /// </summary>
    public Task SendAsync<T>(IList<T> batch, CancellationToken cancellationToken = default);
}