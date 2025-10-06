using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskMaster.API.Data;
using TaskMaster.API.DTOs.Tasks;
using TaskModel = TaskMaster.API.Models.Task;
using TaskStatusEnum = TaskMaster.API.Enums.TaskStatus;

namespace TaskMaster.API.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<TaskModel> _dbSet;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TaskModel>();
        }

        public async Task<TaskModel?> GetByIdAsync(int id, bool? tracking = true)
        {
            var task = tracking == false ?
                await _dbSet.AsNoTracking().SingleOrDefaultAsync(t => t.Id == id) :
                await _dbSet.FindAsync(id);

            return task;
        }

        public async Task<PaginatedTaskResponse> GetAllAsync(
            string userId,
            TaskFilter? filter = null,
            int page = 1,
            int pageSize = 10)
        {
            var query = _dbSet.Where(t => t.ApplicationUserId == userId);

            if (filter != null)
            {
                if (filter.Status != null)
                    query = query.Where(t => t.Status == filter.Status);

                if (filter.Priority != null)
                    query = query.Where(t => t.Priority == filter.Priority);

                if (filter.CategoryId.HasValue)
                    query = query.Where(t => t.CategoryId == filter.CategoryId);

                if (filter.DueDate.HasValue)
                    query = query.Where(t => t.DueDate.Date == filter.DueDate);

                if (filter.DueDateFrom.HasValue)
                    query = query.Where(t => t.DueDate >= filter.DueDateFrom);

                if (filter.DueDateTo.HasValue)
                    query = query.Where(t => t.DueDate <= filter.DueDateTo);

                if (!string.IsNullOrEmpty(filter.SearchTerm))
                    query = query.Where(t => t.Title.Contains(filter.SearchTerm) ||
                                           t.Description.Contains(filter.SearchTerm));
            }

            var totalCount = await query.CountAsync();

            var tasks = await query
                .Select(t => new TaskResponse
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status,
                    CategoryId = t.CategoryId
                })
                .OrderBy(t => t.DueDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedTaskResponse
            {
                Tasks = tasks,
                TotalCount = totalCount
            };
        }

        public async Task<int> GetCountAsync(Expression<Func<TaskModel, bool>> predicate)
        {
            return await _dbSet.CountAsync(predicate);
        }

        public async Task<IEnumerable<TaskCountByPriority>> GetTasksCountByPriority(string id)
        {
            return await _dbSet
                .Where(t => t.ApplicationUserId == id && t.Status != TaskStatusEnum.Completed)
                .GroupBy(t => t.Priority)
                .Select(g => new TaskCountByPriority { Priority = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskCountByCategory>> GetTasksCountByCategory(string id)
        {
            return await _dbSet
                .Where(t => t.ApplicationUserId == id && t.Status != TaskStatusEnum.Completed)
                .GroupBy(t => t.Category.Name)
                .Select(g => new TaskCountByCategory { Category = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<TaskModel> CreateAsync(TaskModel task)
        {
            await _dbSet.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task UpdateAsync(TaskModel task)
        {
            _dbSet.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TaskModel task)
        {
            _dbSet.Remove(task);
            await _context.SaveChangesAsync();
        }

        public async Task MarkAsCompletedAsync(TaskModel task)
        {
            task.Status = TaskStatusEnum.Completed;
            await _context.SaveChangesAsync();
        }
    }
}
