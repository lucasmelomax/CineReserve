

using System.ComponentModel.DataAnnotations;

namespace CineReserve.Application.DTOs.Auth
{
    public class RegisterRequestDTO
    {

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        public string Password { get; set; } = string.Empty;
    }
}
