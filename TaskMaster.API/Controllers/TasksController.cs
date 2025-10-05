using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskMaster.API.DTOs.Tasks;
using TaskMaster.API.Enums;
using TaskMaster.API.Repository;
using TaskModel = TaskMaster.API.Models.Task;
using TaskStatusEnum = TaskMaster.API.Enums.TaskStatus;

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

        [HttpGet("{id}", Name = "GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || task.ApplicationUserId != userId)
            {
                return Forbid();
            }

            var returnedTask = new TaskResponse
            {
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                Priority = task.Priority,
                CategoryId = task.CategoryId
            };

            return Ok(returnedTask);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TaskFilter filter)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var tasks = await _taskRepository.GetAllAsync(userId, filter);
            return Ok(tasks);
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

            var tasksByPriority = await _taskRepository.GetTasksCountByPriority(userId);

            var tasksByCategory = await _taskRepository.GetTasksCountByCategory(userId);

            return Ok(new DashboardResponse
            {
                TotalTasks = totalTasks,
                PendingTasks = pendingTasks,
                CompletedTasks = completedTasks,
                OverdueTasks = overdueTasks,
                TasksByPriority = tasksByPriority,
                TasksByCategory = tasksByCategory
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest task)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var newTask = new Models.Task
            {
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Priority = task.Priority,
                CategoryId = task.CategoryId,
                ApplicationUserId = userId
            };

            await _taskRepository.CreateAsync(newTask);

            var returnedTask = new TaskResponse
            {
                Title = newTask.Title,
                Description = newTask.Description,
                DueDate = newTask.DueDate,
                Status = newTask.Status,
                Priority = newTask.Priority,
                CategoryId = newTask.CategoryId
            };

            return CreatedAtAction("GetById", new { id = newTask.Id }, returnedTask);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateTaskRequest task)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var existingTask = await _taskRepository.GetByIdAsync(id, false);
            if (existingTask == null)
            {
                return NotFound();
            }

            if (existingTask.ApplicationUserId != userId)
            {
                return Forbid();
            }

            var updatedTask = new TaskModel
            {
                Id = existingTask.Id,
                Title = task.Title,
                Description= task.Description,
                DueDate = task.DueDate,
                Priority = task.Priority,
                Status = TaskStatusEnum.Pending,
                CategoryId = task.CategoryId,
                ApplicationUserId = existingTask.ApplicationUserId
            };

            await _taskRepository.UpdateAsync(updatedTask);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || task.ApplicationUserId != userId)
            {
                return Forbid();
            }

            await _taskRepository.DeleteAsync(task);

            return NoContent();
        }

        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> MarkAsCompleted(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            await _taskRepository.MarkAsCompletedAsync(task);

            return NoContent();
        }
    }
}
