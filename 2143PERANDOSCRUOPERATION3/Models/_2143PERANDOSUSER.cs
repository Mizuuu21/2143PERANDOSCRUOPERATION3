using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2143PERANDOSCRUOPERATION3.Models
{
    [Table("2143PERANDOSUSER")]
    public class _2143PERANDOSUSER
    {
        [Key]
        public int USERID { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FNAME { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LNAME { get; set; }

        [Display(Name = "Middle Name")]
        public string? MNAME { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string PASSWORD { get; set; }
    }
}
