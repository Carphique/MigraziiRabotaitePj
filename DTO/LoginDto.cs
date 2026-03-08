using System.ComponentModel.DataAnnotations;

namespace MigraziiRabotaitePj.DTO
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
