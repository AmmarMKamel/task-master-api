using TaskMaster.API.Enums;

namespace TaskMaster.API.DTOs.Tasks
{
    public class TaskResponse
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public DateTime DueDate { get; set; }
        public TaskPriority Priority { get; set; }
        public Enums.TaskStatus Status { get; set; }
        public int CategoryId { get; set; }
    }
}
