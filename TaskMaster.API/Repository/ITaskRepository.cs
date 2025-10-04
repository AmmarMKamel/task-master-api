using System.Linq.Expressions;
using TaskMaster.API.DTOs.Tasks;
using TaskMaster.API.Models;

namespace TaskMaster.API.Repository
{
    public interface ITaskRepository
    {
        Task<Models.Task?> GetByIdAsync(int id);
        Task<int> GetCountAsync(Expression<Func<Models.Task, bool>> predicate);
        Task<IEnumerable<TaskCountByWeek>> GetTasksCountByWeek(string userId);
        Task<IEnumerable<TaskCountByCategory>> GetTasksCountByCategory(string userId);
        Task<Models.Task> CreateAsync(Models.Task task);
    }
}
