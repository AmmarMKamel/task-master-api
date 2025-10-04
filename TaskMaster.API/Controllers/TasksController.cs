using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskMaster.API.DTOs.Tasks;
using TaskMaster.API.Enums;
using TaskMaster.API.Repository;

namespace TaskMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;

        public TasksController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found in token");
            }

            var now = DateTime.UtcNow;

            var totalTasks = await _taskRepository.GetCountAsync(t => t.ApplicationUserId == userId);
            var pendingTasks = await _taskRepository.GetCountAsync(
                t => t.ApplicationUserId == userId && t.Status == Enums.TaskStatus.Pending);
            var completedTasks = await _taskRepository.GetCountAsync(
                t => t.ApplicationUserId == userId && t.Status == Enums.TaskStatus.Completed);
            var overdueTasks = await _taskRepository.GetCountAsync(
                t => t.ApplicationUserId == userId && t.Status == Enums.TaskStatus.Pending && t.DueDate < now);

            var tasksPerWeek = await _taskRepository.GetTasksCountByWeek(userId);

            var tasksByCategory = await _taskRepository.GetTasksCountByCategory(userId);

            return Ok(new DashboardResponse
            {
                TotalTasks = totalTasks,
                PendingTasks = pendingTasks,
                CompletedTasks = completedTasks,
                OverdueTasks = overdueTasks,
                TasksPerWeek = tasksPerWeek,
                TasksByCategory = tasksByCategory
            });
        }
    }
}
