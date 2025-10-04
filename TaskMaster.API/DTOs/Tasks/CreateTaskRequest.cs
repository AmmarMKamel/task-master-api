using System.ComponentModel.DataAnnotations;
using TaskMaster.API.Enums;

namespace TaskMaster.API.DTOs.Tasks
{
    public class CreateTaskRequest
    {
        [Required(AllowEmptyStrings = false)]
        [Length(3, 100)]
        public required string Title { get; set; }

        [Required(AllowEmptyStrings = false)]
        [Length(3, 100)]
        public required string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public TaskPriority Priority { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
