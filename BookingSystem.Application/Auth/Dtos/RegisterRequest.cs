using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Auth.Dtos
{
    public class RegisterRequest
    {
        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        [MaxLength(100)]
        public string Password { get; set; } = null!;
    }
}
