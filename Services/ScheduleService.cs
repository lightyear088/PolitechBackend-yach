using Microsoft.EntityFrameworkCore;
using PolitechBackend.Data;
using PolitechBackend.Models.Enitities;
using PolitechBackend.Models.Schedule;
using PolitechBackend.Services.Interfaces;

namespace PolitechBackend.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly AppDBContext _context;

        public ScheduleService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<int> SaveScheduleAsync(Root schedule)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                int totalLessons = 0;

                foreach (var groupEntry in schedule.Groups)
                {
                    // Проверяем, существует ли группа
                    var existingGroup = await _context.ScheduleGroups
                        .FirstOrDefaultAsync(g => g.GroupName == groupEntry.Key);

                    ScheduleGroup group;
                    if (existingGroup != null)
                    {
                        // Обновляем существующую группу
                        group = existingGroup;
                        group.UpdatedAt = DateTime.UtcNow;
                        
                        var existingDays = await _context.ScheduleDays
                            .Where(d => d.GroupId == group.Id)
                            .ToListAsync();
                        
                        foreach (var day in existingDays)
                        {
                            var weeks = await _context.ScheduleWeeks
                                .Where(w => w.DayId == day.Id)
                                .ToListAsync();
                            
                            foreach (var week in weeks)
                            {
                                var lessons = await _context.ScheduleLessons
                                    .Where(l => l.WeekId == week.Id)
                                    .ToListAsync();
                                _context.ScheduleLessons.RemoveRange(lessons);
                            }
                            _context.ScheduleWeeks.RemoveRange(weeks);
                        }
                        _context.ScheduleDays.RemoveRange(existingDays);
                    }
                    else
                    {
                        // Создаем новую группу
                        group = new ScheduleGroup
                        {
                            GroupName = groupEntry.Key,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };
                        await _context.ScheduleGroups.AddAsync(group);
                    }

                    await _context.SaveChangesAsync();

                    // Добавляем дни
                    foreach (var dayEntry in groupEntry.Value)
                    {
                        var day = new ScheduleDay
                        {
                            GroupId = group.Id,
                            DayName = (WeekDay)Enum.Parse(typeof(WeekDay), dayEntry.Key)
                        };
                        await _context.ScheduleDays.AddAsync(day);
                        await _context.SaveChangesAsync();

                        // Добавляем недели
                        foreach (var weekSchedule in dayEntry.Value)
                        {
                            var week = new ScheduleWeek
                            {
                                DayId = day.Id,
                                WeekNumber = weekSchedule.NumberWeek ?? "1"
                            };
                            await _context.ScheduleWeeks.AddAsync(week);
                            await _context.SaveChangesAsync();

                            // Добавляем занятия
                            foreach (var lessonEntry in weekSchedule.Schedule)
                            {
                                var lesson = new ScheduleLesson
                                {
                                    WeekId = week.Id,
                                    Time = lessonEntry.Key,
                                    Title = lessonEntry.Value.Title,
                                    FIO = lessonEntry.Value.FIO,
                                    Cabinet = lessonEntry.Value.Cabinet
                                };
                                await _context.ScheduleLessons.AddAsync(lesson);
                                totalLessons++;
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return totalLessons;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Root?> GetScheduleByGroupNameAsync(string groupName)
        {
            var group = await _context.ScheduleGroups
                .Include(g => g.Days)
                    .ThenInclude(d => d.Weeks)
                        .ThenInclude(w => w.Lessons)
                .FirstOrDefaultAsync(g => g.GroupName == groupName);

            if (group == null)
                return null;

            return ConvertToRoot(group);
        }

        public async Task<Root> GetAllSchedulesAsync()
        {
            var groups = await _context.ScheduleGroups
                .Include(g => g.Days)
                    .ThenInclude(d => d.Weeks)
                        .ThenInclude(w => w.Lessons)
                .ToListAsync();

            var root = new Root();
            foreach (var group in groups)
            {
                var groupSchedule = ConvertGroupToGroupSchedule(group);
                root.Groups[group.GroupName] = groupSchedule;
            }

            return root;
        }

        public async Task<bool> DeleteScheduleByGroupNameAsync(string groupName)
        {
            var group = await _context.ScheduleGroups
                .Include(g => g.Days)
                    .ThenInclude(d => d.Weeks)
                        .ThenInclude(w => w.Lessons)
                .FirstOrDefaultAsync(g => g.GroupName == groupName);

            if (group == null)
                return false;

            // Удаляем все связанные данные
            foreach (var day in group.Days)
            {
                foreach (var week in day.Weeks)
                {
                    _context.ScheduleLessons.RemoveRange(week.Lessons);
                }
                _context.ScheduleWeeks.RemoveRange(day.Weeks);
            }
            _context.ScheduleDays.RemoveRange(group.Days);
            _context.ScheduleGroups.Remove(group);

            await _context.SaveChangesAsync();
            return true;
        }

        private Root ConvertToRoot(ScheduleGroup group)
        {
            var root = new Root();
            var groupSchedule = ConvertGroupToGroupSchedule(group);
            root.Groups[group.GroupName] = groupSchedule;
            return root;
        }

        private GroupSchedule ConvertGroupToGroupSchedule(ScheduleGroup group)
        {
            var groupSchedule = new GroupSchedule();

            foreach (var day in group.Days.OrderBy(d => d.DayName))
            {
                var weekSchedules = new List<WeekSchedule>();

                foreach (var week in day.Weeks.OrderBy(w => w.WeekNumber))
                {
                    var weekSchedule = new WeekSchedule
                    {
                        NumberWeek = week.WeekNumber
                    };

                    foreach (var lesson in week.Lessons.OrderBy(l => l.Time))
                    {
                        weekSchedule.Schedule[lesson.Time] = new LessonInfo
                        {
                            Title = lesson.Title,
                            FIO = lesson.FIO,
                            Cabinet = lesson.Cabinet
                        };
                    }

                    weekSchedules.Add(weekSchedule);
                }

                groupSchedule[day.DayName.ToString()] = weekSchedules;
            }

            return groupSchedule;
        }
    }
}

