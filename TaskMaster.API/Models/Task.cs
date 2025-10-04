using TaskMaster.API.Enums;

namespace TaskMaster.API.Models
{
    public class Task
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public TaskPriority Priority { get; set; }
        public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;

        public required string ApplicationUserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
