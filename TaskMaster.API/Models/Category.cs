using System.ComponentModel.DataAnnotations;

namespace TaskMaster.API.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false)]
        [StringLength(100, MinimumLength = 2)]
        public required string Name { get; set; }

        [Required(AllowEmptyStrings = false)]
        public required string ApplicationUserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public ICollection<Task> Tasks { get; } = [];
    }
}
