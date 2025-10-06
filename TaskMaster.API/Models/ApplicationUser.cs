using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TaskMaster.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(100, MinimumLength = 2)]
        public required string FullName { get; set; }

        public ICollection<Category> Categories { get; } = [];
        public ICollection<Task> Tasks { get; } = [];
    }
}
