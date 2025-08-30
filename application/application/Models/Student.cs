using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace application.Models
{
    public class Student
    {
        [Key]
        public int id { get; set; }
        [Column("StudentName",TypeName="varchar(100)")]
        public string Name { get; set; }

        [Column("StudentGender", TypeName = "varchar(100)")]
        public string Gender { get; set; }

        public int Age { get; set; }
    }
}
