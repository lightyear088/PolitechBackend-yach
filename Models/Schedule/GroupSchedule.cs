using System.Collections.Generic;

namespace PolitechBackend.Models.Schedule
{
    // словарь: ключ = день, значение = список недель
    public class GroupSchedule : Dictionary<string, List<WeekSchedule>>
    {
        
    }
}

