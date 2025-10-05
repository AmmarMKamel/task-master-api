using TaskMaster.API.Enums;

namespace TaskMaster.API.DTOs.Tasks
{
    public class TaskCountByPriority
    {
        public TaskPriority Priority { get; set; }
        public int Count { get; set; }
    }
}
