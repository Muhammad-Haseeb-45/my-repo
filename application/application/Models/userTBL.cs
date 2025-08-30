using System.ComponentModel.DataAnnotations;

namespace application.Models
{
    public class userTBL
    {
        public int Id { get; set; }
       
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password must match.")]
        public string ConformPassword { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
    }
}
