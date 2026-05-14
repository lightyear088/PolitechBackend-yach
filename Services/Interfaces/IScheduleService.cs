using PolitechBackend.Models.Schedule;

namespace PolitechBackend.Services.Interfaces
{
    public interface IScheduleService
    {
        /// <summary>
        /// Сохраняет расписание в базу данных
        /// </summary>
        Task<int> SaveScheduleAsync(Root schedule);

        /// <summary>
        /// Получает расписание для группы
        /// </summary>
        Task<Root?> GetScheduleByGroupNameAsync(string groupName);

        /// <summary>
        /// Получает все расписание
        /// </summary>
        Task<Root> GetAllSchedulesAsync();

        /// <summary>
        /// Удаляет расписание для группы
        /// </summary>
        Task<bool> DeleteScheduleByGroupNameAsync(string groupName);
    }
}

