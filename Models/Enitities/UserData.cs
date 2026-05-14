using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace PolitechBackend.Models.Enitities
{
    [Table("user_data")]
    public class UserData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("telegram_id")]
        public long? TelegramId { get; set; }

        [Column("email_address")]
        public string? EmailAddress { get; set; } = string.Empty;

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;

        [Column("patronymic")]
        public string? Patronymic { get; set; } = string.Empty;

        [Column("member")]
        public MemberType Member { get; set; }

        [ForeignKey(nameof(UniversityGroup))]
        [Column("university_group_id")]
        public int UniversityGroupId { get; set; }

        public UniversityGroupsModel UniversityGroup { get; set; } 
    }

    public enum MemberType
    {
        Student,
        Postgraduate, 
        Teacher       
    }

    public enum AuthorizationMethods
    {
        Email,
        Telegram
    }

    public class UserDataDTO
    {
        public long? TelegramId { get; set; }
        public string? EmailAddress { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Patronymic { get; set; } = string.Empty;
        public MemberType Member { get; set; }
        public int UniversityGroupId { get; set; }
    }
}
