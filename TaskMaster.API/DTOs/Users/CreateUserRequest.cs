using System.ComponentModel.DataAnnotations;

namespace TaskMaster.API.DTOs.Users
{
    public class CreateUserRequest
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(AllowEmptyStrings = false)]
        [Length(3, 100)]
        public required string FullName { get; set; }

        [Required(AllowEmptyStrings = false)]
        public required string Password { get; set; }

        [Required(AllowEmptyStrings = false)]
        [Compare(nameof(Password))]
        public required string ConfirmPassword { get; set; }
    }
}
