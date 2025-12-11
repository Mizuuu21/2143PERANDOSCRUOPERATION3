using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2143PERANDOSCRUOPERATION3.Models
{
    [Table("2143PERANDOSCOURSE")]
    public class _2143PERANDOSCOURSE
    {
        [Key]
        public int COURSEID { get; set; }

        [Required]
        [Display(Name = "Course Description")]
        public string DESCRIPTION { get; set; }

        public virtual ICollection<_2143PERANDOSSTUDENT>? Students { get; set; }
    }
}
