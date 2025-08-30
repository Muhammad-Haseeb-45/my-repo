using System.ComponentModel.DataAnnotations;

namespace application.Models
{
    public class ErrorViewModel
    {
        [Required]
        public int Name { get; set; }

        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
