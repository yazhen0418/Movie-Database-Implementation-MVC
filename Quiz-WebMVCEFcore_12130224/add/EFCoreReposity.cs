using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Quiz_WebMVCEFcore_12130224.add
{
    public class EFCoreReposity
    {
        [Key]
        [Column(TypeName = "nvarchar(50)")]
        [Required]
        [RegularExpression(@"^[A-Z\s]+$", ErrorMessage = "UserID 只能包含大寫英文字母和空格")]

        public String UserID { get; set; }
    }
}
