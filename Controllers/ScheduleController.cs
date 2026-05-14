using Microsoft.AspNetCore.Mvc;
using PolitechBackend.Models.Schedule;
using PolitechBackend.Services;
using PolitechBackend.Services.Interfaces;

namespace PolitechBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;
        private readonly ILogger<ScheduleController> _logger;
        private readonly ScheduleParserService _parser;

        public ScheduleController( IScheduleService scheduleService, ILogger<ScheduleController> logger)
        {
            _scheduleService = scheduleService;
            _parser = new ScheduleParserService();
            _logger = logger;
        }

        /// Получить расписание для конкретной группы
        [HttpGet]
        [Route("getschedulebygroup")]
        public async Task<Root> GetScheduleByGroup(string groupName)
        {
            return await _scheduleService.GetScheduleByGroupNameAsync(groupName);
        }
        /// Получить все расписание
        [HttpGet]
        [Route("getallschedules")]
        public async Task<Root> GetAllSchedules()
        {
            return await _scheduleService.GetAllSchedulesAsync();

        }

        /// Получить список всех групп
        [HttpGet]
        [Route("getallgroups")]
        public async Task<Root> GetAllGroups()
        {
            return await _scheduleService.GetAllSchedulesAsync();
        }


        [HttpPost]
        [Route("parse")]
        public async Task<ActionResult> Parse([FromBody] ParseRequest request)
        {
                var schedule = _parser.Parse(request.FilePath);
                int totalLessons = await _scheduleService.SaveScheduleAsync(schedule);

                return Ok(new
                {
                    message = "The file has been processed and saved to the database",
                    groupsCount = schedule.Groups.Count,
                    totalLessons
                });
            }
        public class ParseRequest
        {
            public string? FilePath { get; set; }
        }
    }
    
}

