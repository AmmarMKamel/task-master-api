using System.ComponentModel.DataAnnotations;

namespace TaskMaster.API.DTOs.Users
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(AllowEmptyStrings = false)]
        public required string Password { get; set; }
    }
}
