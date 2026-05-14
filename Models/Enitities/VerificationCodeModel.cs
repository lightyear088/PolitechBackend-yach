using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolitechBackend.Models.Enitities
{
    [Table("verification_codes")]
    public class VerificationCodeModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("address")]
        public string Address { get; set; }

        [Column("verification_code")]
        public string VerificationCode { get; set; }

        [Column("time_code_generate")]
        public long TimeCodeGenerate { get; set; }


        public VerificationCodeModel()
        {
        }

        public VerificationCodeModel(string address, string verificationCode, long timeCodeGenerate)
        {
            Address = address;
            VerificationCode = verificationCode;
            TimeCodeGenerate = timeCodeGenerate;

        }
    }
}
