using Microsoft.EntityFrameworkCore;
using TaskMaster.API.Data;
using TaskMaster.API.DTOs.Categories;
using TaskMaster.API.Models;

namespace TaskMaster.API.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Category> _dbSet;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Category>();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            var category = await _dbSet.FindAsync(id);
            return category;
        }

        public async Task<IEnumerable<CategoryResponse>> GetAllAsync(string userId)
        {
            var categories = await _dbSet.Where(c => c.ApplicationUserId == userId)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
            return categories;
        }

        public async Task<Category> CreateAsync(Category category)
        {
            await _dbSet.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }
    }
}
