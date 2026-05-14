using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitechBackend.Models.Enitities
{
    [Table("telegram_users")]
    public class TelegramUsersModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("telegram_id")]
        public long TelegramId { get; set; }

        public TelegramUsersModel() { }

        public TelegramUsersModel(long telegramId) 
        {
            TelegramId = telegramId;
        }
    }

}
