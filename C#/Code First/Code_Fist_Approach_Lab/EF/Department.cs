using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Code_First_Approach_Lab.EF
{

    [Table("Department")]
    public class Department
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; } // "Id" use korle EF emnei bujhto eta primery key. "ID" use koray bujhe ni

        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        public int CourseCount { get; set; }

        public virtual List<Student> Students { get; set; }

    }
}
