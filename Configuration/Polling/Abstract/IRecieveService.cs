namespace botAssistantForGroups.Domain.Services.Polling.Abstract
{
    /// <summary>
    /// Сервис получения
    /// </summary>
    public interface IReceiverService
    {
        /// <summary>
        /// Получить
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        Task ReceiveAsync(CancellationToken stoppingToken);
    }
}