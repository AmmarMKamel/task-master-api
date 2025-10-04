namespace TaskMaster.API.DTOs.Tasks
{
    public class TaskCountByCategory
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
