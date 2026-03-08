using System.ComponentModel.DataAnnotations;

namespace MigraziiRabotaitePj.DTO
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        [MaxLength(64)]
        public string Password { get; set; }

        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }

        [Required]
        [Range(13, 120)]
        public int Age { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        [RegularExpression("^[a-zA-Z0-9_]+$")]
        public string UserName { get; set; }
    }
}
