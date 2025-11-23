using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace Quiz_WebMVCEFcore_12130224.Models.Movie
{
    public class Movie
    {
        [Key]
        public int ID { get; set; }

        [Column(TypeName = "nvarchar(250)")]
        [StringLength(60, MinimumLength = 3)]
        [Required]
        public String Title { get; set; }


        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        public DateTime ReleaseDate { get; set; }


        [Range(1, 1000)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }


        [Column(TypeName = "nvarchar(50)")]
        [Required]
        [RegularExpression(@"^[A-Z\s]+$", ErrorMessage = "Genre 只能包含大寫英文字母和空格")]

        public String Genre { get; set; }
    }
}

