using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitechBackend.Models.Enitities
{
    [Table("schedule_days")]
    public class ScheduleDay
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [ForeignKey(nameof(Group))]
        [Column("group_id")]
        public int GroupId { get; set; }

        [Column("day_name")]
        [Required]
        [MaxLength(50)]
        public WeekDay DayName { get; set; }

        public ScheduleGroup Group { get; set; } = null!;

        // Навигационное свойство
        public ICollection<ScheduleWeek> Weeks { get; set; } = new List<ScheduleWeek>();
    }

    public enum WeekDay
    {
        Monday = 1,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }
}

