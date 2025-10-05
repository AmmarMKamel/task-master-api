using TaskMaster.API.Enums;

namespace TaskMaster.API.DTOs.Tasks
{
    public class TaskFilter
    {
        public Enums.TaskStatus? Status { get; set; }
        public TaskPriority? Priority { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public string? SearchTerm { get; set; }
    }
}
