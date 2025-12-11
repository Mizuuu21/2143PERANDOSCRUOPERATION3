using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2143PERANDOSCRUOPERATION3.Models
{
    [Table("2143PERANDOSSTUDENT")]
    public class _2143PERANDOSSTUDENT
    {
        [Key]
        public int STUDENTID { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FNAME { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LNAME { get; set; }

        [Display(Name = "Middle Name")]
        public string? MNAME { get; set; }

        [Required]
        [Display(Name = "Birthday")]
        [DataType(DataType.Date)]
        public DateTime BDAY { get; set; }

        [Required]
        public string GENDER { get; set; }

        [Required]
        [Display(Name = "Course")]
        public int COURSEID { get; set; }

        [ForeignKey("COURSEID")]
        public virtual _2143PERANDOSCOURSE? Course { get; set; }
    }
}
