using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitechBackend.Models.Enitities
{
    [Table("schedule_weeks")]
    public class ScheduleWeek
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [ForeignKey(nameof(Day))]
        [Column("day_id")]
        public int DayId { get; set; }

        [Column("week_number")]
        [Required]
        [MaxLength(1)]
        public string WeekNumber { get; set; } = "1"; // "1" или "2"

        public ScheduleDay Day { get; set; } = null!;

        // Навигационное свойство
        public ICollection<ScheduleLesson> Lessons { get; set; } = new List<ScheduleLesson>();
    }
}

