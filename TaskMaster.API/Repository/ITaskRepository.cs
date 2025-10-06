using System.Linq.Expressions;
using TaskMaster.API.DTOs.Tasks;
using TaskModel = TaskMaster.API.Models.Task;

namespace TaskMaster.API.Repository
{
    public interface ITaskRepository
    {
        Task<TaskModel?> GetByIdAsync(int id, bool? tracking = true);
        Task<PaginatedTaskResponse> GetAllAsync(string userId, TaskFilter? filter = null, int page = 1, int pageSize = 10);
        Task<int> GetCountAsync(Expression<Func<TaskModel, bool>> predicate);
        Task<IEnumerable<TaskCountByPriority>> GetTasksCountByPriority(string userId);
        Task<IEnumerable<TaskCountByCategory>> GetTasksCountByCategory(string userId);
        Task<TaskModel> CreateAsync(TaskModel task);
        Task UpdateAsync(TaskModel task);
        Task DeleteAsync(TaskModel task);
        Task MarkAsCompletedAsync(TaskModel task);
    }
}
