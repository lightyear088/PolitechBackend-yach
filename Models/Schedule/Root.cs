using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PolitechBackend.Models.Schedule
{
    public class Root
    {
        [JsonPropertyName("groups")]
        public Dictionary<string, GroupSchedule> Groups { get; set; } = new();
    }
}

