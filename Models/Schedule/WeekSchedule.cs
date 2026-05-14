using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PolitechBackend.Models.Schedule
{
    public class WeekSchedule
    {
        [JsonPropertyName("numberWeek")]
        public string? NumberWeek { get; set; }

        [JsonPropertyName("schedule")]
        public Dictionary<string, LessonInfo> Schedule { get; set; } = new();
    }
}

