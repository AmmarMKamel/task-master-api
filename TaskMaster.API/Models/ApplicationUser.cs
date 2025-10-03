using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TaskMaster.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(AllowEmptyStrings = false)]
        [Length(3, 100)]
        public required string FullName { get; set; }

        public ICollection<Category> Categories { get; } = [];
        public ICollection<Task> Tasks { get; } = [];
    }
}
