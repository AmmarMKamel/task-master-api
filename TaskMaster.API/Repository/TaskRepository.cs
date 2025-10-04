using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskMaster.API.Data;
using TaskMaster.API.DTOs.Tasks;
using TaskMaster.API.Models;

namespace TaskMaster.API.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Models.Task> _dbSet;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Models.Task>();
        }

        public async Task<Models.Task?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<int> GetCountAsync(Expression<Func<Models.Task, bool>> predicate)
        {
            return await _dbSet.CountAsync(predicate);
        }

        public async Task<IEnumerable<TaskCountByWeek>> GetTasksCountByWeek(string id)
        {
            return await _dbSet
                .Where(t => t.ApplicationUserId == id)
                .GroupBy(t => EF.Functions.DateDiffWeek(DateTime.MinValue, t.CreatedAt))
                .Select(g => new TaskCountByWeek { Week = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskCountByCategory>> GetTasksCountByCategory(string id)
        {
            return await _dbSet
                .Where(t => t.ApplicationUserId == id)
                .GroupBy(t => t.Category.Name)
                .Select(g => new TaskCountByCategory { Category = g.Key, Count = g.Count() })
                .ToListAsync();
        }

        public async Task<Models.Task> CreateAsync(Models.Task task)
        {
            await _dbSet.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }
    }
}
