namespace TaskMaster.API.DTOs.Tasks
{
    public class DashboardResponse
    {
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int OverdueTasks { get; set; }

        public IEnumerable<TaskCountByPriority> TasksByPriority { get; set; } = [];
        public IEnumerable<TaskCountByCategory> TasksByCategory { get; set; } = [];
    }
}
