using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitechBackend.Models.Enitities
{
    [Table("schedule_lessons")]
    public class ScheduleLesson
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [ForeignKey(nameof(Week))]
        [Column("week_id")]
        public int WeekId { get; set; }

        [Column("time")]
        [Required]
        [MaxLength(10)]
        public string Time { get; set; } = string.Empty; // например: "8:30", "10:15"

        [Column("title")]
        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty; // название предмета

        [Column("fio")]
        [Required]
        [MaxLength(200)]
        public string FIO { get; set; } = string.Empty; // ФИО преподавателя

        [Column("cabinet")]
        [Required]
        [MaxLength(50)]
        public string Cabinet { get; set; } = string.Empty; // кабинет

        public ScheduleWeek Week { get; set; } = null!;
    }
}

