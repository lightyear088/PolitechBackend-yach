using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitechBackend.Models.Enitities
{
    [Table("university_groups")]
    public class UniversityGroupsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("faculty")]
        public string Faculty { get; set; } = string.Empty;

        [Column("specialty")]
        public string Specialty { get; set; } = string.Empty;

        [Column("year_of_admission")]
        public int YearOfAdmission { get; set; }

        [Column("group_number")]
        public int GroupNumber { get; set; }

        [Column("education_level")]
        public char EducationLevel { get; set; }
    }
}
